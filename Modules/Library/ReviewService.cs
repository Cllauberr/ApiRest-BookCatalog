using api_rest.Infrastructure.Api;
using api_rest.Modules.Authorization;
using api_rest.Modules.Authorization.Domain;
using api_rest.Modules.Library.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Library;

/// <summary>Fila editorial e decisões sobre submissões.</summary>
public sealed class ReviewService(TestalumeDbContext context, IAccessService access, TimeProvider time)
{
    public async Task<PageResponse<QueueItemResponse>> QueueAsync(
        QueueQuery query, Actor actor, CancellationToken cancellationToken)
    {
        var scope = await access.ScopeAsync(actor, Permissions.ReviewQueueRead, cancellationToken);
        if (!scope.Any)
        {
            throw ApiException.Forbidden();
        }

        var modules = scope.Modules.ToList();
        return await context.Submissions.AsNoTracking()
            .Where(s => s.Version!.Status == VersionStatus.InReview)
            .Where(s => scope.Global || modules.Contains(s.Version!.Resource!.ModuleKey))
            .Where(s => query.ModuleKey == null || s.Version!.Resource!.ModuleKey == query.ModuleKey)
            .OrderBy(s => s.SubmittedAt).ThenBy(s => s.Id)
            .Select(s => new QueueItemResponse(
                s.Id, s.ResourceId, s.Version!.Resource!.ModuleKey, s.VersionNumber, s.Version.Title, s.SubmittedAt))
            .ToPageAsync(query, cancellationToken);
    }

    public async Task<ModerationSubmissionResponse> GetAsync(
        Guid submissionId, Actor actor, CancellationToken cancellationToken)
    {
        var submission = await FindVisibleAsync(submissionId, actor, cancellationToken);
        var version = submission.Version!;
        var module = version.Resource!.ModuleKey;

        var canDecide = version.Status == VersionStatus.InReview
            && !await HasConflictAsync(submission, actor.Id, cancellationToken);
        if (canDecide)
        {
            canDecide = false;
            foreach (var permission in new[] { Permissions.ReviewApprove, Permissions.ReviewReject, Permissions.ReviewRequestChanges })
            {
                canDecide |= (await access.ScopeAsync(actor, permission, cancellationToken)).Allows(module);
            }
        }

        return new ModerationSubmissionResponse(
            submission.Id, submission.ResourceId, submission.VersionNumber, version.Status, submission.SubmittedAt,
            ContentMapper.Content(version), canDecide);
    }

    public async Task<ReviewDecisionResponse> DecideAsync(
        Guid submissionId, ReviewDecision decision, string? comment, Actor actor, CancellationToken cancellationToken)
    {
        var submission = await FindVisibleAsync(submissionId, actor, cancellationToken);
        var version = submission.Version!;
        var resource = version.Resource!;
        var permission = decision switch
        {
            ReviewDecision.Approved => Permissions.ReviewApprove,
            ReviewDecision.Rejected => Permissions.ReviewReject,
            _ => Permissions.ReviewRequestChanges
        };

        if (!(await access.ScopeAsync(actor, permission, cancellationToken)).Allows(resource.ModuleKey)
            || await HasConflictAsync(submission, actor.Id, cancellationToken))
        {
            throw ApiException.Forbidden();
        }

        if (version.Status != VersionStatus.InReview)
        {
            throw ApiException.Conflict("The submission is not in review.");
        }

        if (decision == ReviewDecision.Approved && resource.Availability != Availability.Active)
        {
            throw ApiException.Conflict("The resource is not active.");
        }

        var now = time.GetUtcNow();
        version.Status = decision switch
        {
            ReviewDecision.Approved => VersionStatus.Published,
            ReviewDecision.Rejected => VersionStatus.Rejected,
            _ => VersionStatus.ChangesRequested
        };
        version.UpdatedAt = now;
        version.Revision = Guid.NewGuid();
        if (decision == ReviewDecision.Approved)
        {
            // A versão anterior continua no histórico; só o ponteiro público muda.
            version.PublishedAt = now;
            resource.PublishedVersionNumber = version.Number;
            resource.Revision = Guid.NewGuid();
        }

        context.ReviewEvents.Add(new ReviewEvent
        {
            SubmissionId = submission.Id,
            ReviewerUserId = actor.Id,
            Decision = decision,
            Comment = comment,
            CreatedAt = now
        });
        await context.SaveChangesAsync(cancellationToken);
        return new ReviewDecisionResponse(submission.Id, decision, version.Status, now);
    }

    private async Task<Submission> FindVisibleAsync(Guid submissionId, Actor actor, CancellationToken cancellationToken)
    {
        var submission = await context.Submissions
            .Include(s => s.Version!).ThenInclude(v => v.Resource)
            .Include(s => s.Version!).ThenInclude(v => v.Contributors)
            .SingleOrDefaultAsync(s => s.Id == submissionId, cancellationToken)
            ?? throw ApiException.NotFound();
        var scope = await access.ScopeAsync(actor, Permissions.ReviewQueueRead, cancellationToken);
        return scope.Allows(submission.Version!.Resource!.ModuleKey) ? submission : throw ApiException.NotFound();
    }

    // Autores, quem submeteu e quem já rejeitou (antes de uma apelação aceita) não decidem.
    private async Task<bool> HasConflictAsync(Submission submission, Guid userId, CancellationToken cancellationToken) =>
        submission.SubmitterUserId == userId
        || submission.Version!.Contributors.Any(c => c.UserId == userId)
        || await context.ReviewEvents.AnyAsync(
            e => e.SubmissionId == submission.Id && e.ReviewerUserId == userId && e.Decision == ReviewDecision.Rejected,
            cancellationToken);
}
