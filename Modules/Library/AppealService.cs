using api_rest.Infrastructure.Api;
using api_rest.Modules.Authorization;
using api_rest.Modules.Authorization.Domain;
using api_rest.Modules.Library.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Library;

/// <summary>Uma apelação por rejeição ou arquivamento, decidida por outra pessoa; nunca publica.</summary>
public sealed class AppealService(TestalumeDbContext context, IAccessService access, TimeProvider time)
{
    public static readonly TimeSpan Window = TimeSpan.FromDays(30);

    public async Task<AppealResponse> AppealRejectionAsync(
        Guid submissionId, string justification, Actor actor, CancellationToken cancellationToken)
    {
        var submission = await context.Submissions.AsNoTracking()
            .Include(s => s.Version!).ThenInclude(v => v.Contributors)
            .SingleOrDefaultAsync(s => s.Id == submissionId, cancellationToken)
            ?? throw ApiException.NotFound();
        if (submission.SubmitterUserId != actor.Id && submission.Version!.Contributors.All(c => c.UserId != actor.Id))
        {
            throw ApiException.NotFound();
        }

        if (submission.Version!.Status != VersionStatus.Rejected)
        {
            throw ApiException.Conflict("Only a rejection can be appealed here.");
        }

        var rejection = await context.ReviewEvents.AsNoTracking()
            .Where(e => e.SubmissionId == submissionId && e.Decision == ReviewDecision.Rejected)
            .OrderByDescending(e => e.CreatedAt)
            .FirstAsync(cancellationToken);
        return await OpenAsync(
            submission.ResourceId, submissionId, AppealTarget.Rejection, rejection.Id, rejection.CreatedAt,
            justification, actor, cancellationToken);
    }

    public async Task<AppealResponse> AppealArchivalAsync(
        Guid resourceId, string justification, Actor actor, CancellationToken cancellationToken)
    {
        var resource = await context.Resources.AsNoTracking()
            .SingleOrDefaultAsync(r => r.Id == resourceId, cancellationToken)
            ?? throw ApiException.NotFound();
        if (!await ContributedAsync(resource, null, actor.Id, cancellationToken))
        {
            throw resource.IsPublic() ? ApiException.Forbidden() : ApiException.NotFound();
        }

        if (resource.Availability != Availability.Archived)
        {
            throw ApiException.Conflict("The resource is not archived.");
        }

        var archival = await context.AvailabilityEvents.AsNoTracking()
            .Where(e => e.ResourceId == resourceId && e.To == Availability.Archived && e.From == Availability.Active)
            .OrderByDescending(e => e.CreatedAt)
            .FirstAsync(cancellationToken);
        return await OpenAsync(
            resourceId, null, AppealTarget.Archival, archival.Id, archival.CreatedAt, justification, actor, cancellationToken);
    }

    public async Task<PageResponse<AppealResponse>> ListPendingAsync(
        PageQuery query, Actor actor, CancellationToken cancellationToken)
    {
        var scope = await access.ScopeAsync(actor, Permissions.AppealDecide, cancellationToken);
        if (!scope.Any)
        {
            throw ApiException.Forbidden();
        }

        var modules = scope.Modules.ToList();
        return await context.Appeals.AsNoTracking()
            .Where(a => a.Status == AppealStatus.Pending)
            .Where(a => scope.Global || modules.Contains(a.Resource!.ModuleKey))
            .OrderBy(a => a.CreatedAt).ThenBy(a => a.Id)
            .Select(a => new AppealResponse(
                a.Id, a.ResourceId, a.SubmissionId, a.Target, a.Status, a.Justification, a.CreatedAt))
            .ToPageAsync(query, cancellationToken);
    }

    public async Task<AppealResponse> DecideAsync(
        Guid appealId, AppealDecisionRequest request, Actor actor, CancellationToken cancellationToken)
    {
        var appeal = await context.Appeals.Include(a => a.Resource)
            .SingleOrDefaultAsync(a => a.Id == appealId, cancellationToken)
            ?? throw ApiException.NotFound();
        var resource = appeal.Resource!;
        if (!(await access.ScopeAsync(actor, Permissions.AppealDecide, cancellationToken)).Allows(resource.ModuleKey))
        {
            var queue = await access.ScopeAsync(actor, Permissions.ReviewQueueRead, cancellationToken);
            throw queue.Allows(resource.ModuleKey) ? ApiException.Forbidden() : ApiException.NotFound();
        }

        var originalDecider = appeal.Target == AppealTarget.Rejection
            ? await context.ReviewEvents.Where(e => e.Id == appeal.ContestedEventId)
                .Select(e => e.ReviewerUserId).SingleAsync(cancellationToken)
            : await context.AvailabilityEvents.Where(e => e.Id == appeal.ContestedEventId)
                .Select(e => e.ActorUserId).SingleAsync(cancellationToken);
        if (actor.Id == originalDecider
            || actor.Id == appeal.RequesterUserId
            || await ContributedAsync(resource, appeal.SubmissionId, actor.Id, cancellationToken))
        {
            throw ApiException.Forbidden();
        }

        if (appeal.Status != AppealStatus.Pending)
        {
            throw ApiException.Conflict("The appeal was already decided.");
        }

        var now = time.GetUtcNow();
        appeal.Status = request.Decision == "Accepted" ? AppealStatus.Accepted : AppealStatus.Denied;
        appeal.DecidedByUserId = actor.Id;
        appeal.DecidedAt = now;
        appeal.Reason = request.Reason;
        appeal.Revision = Guid.NewGuid();

        if (appeal.Status == AppealStatus.Accepted)
        {
            if (appeal.Target == AppealTarget.Rejection)
            {
                await ReopenReviewAsync(appeal.SubmissionId!.Value, now, cancellationToken);
            }
            else
            {
                Restore(resource, actor, request.Reason, now);
            }
        }

        await context.SaveChangesAsync(cancellationToken);
        return ToResponse(appeal);
    }

    private async Task<AppealResponse> OpenAsync(
        Guid resourceId, Guid? submissionId, AppealTarget target, Guid contestedEventId, DateTimeOffset decidedAt,
        string justification, Actor actor, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow();
        if (now - decidedAt > Window)
        {
            throw ApiException.Conflict("The appeal period has ended.", "appeal_window_closed");
        }

        if (await context.Appeals.AnyAsync(a => a.ContestedEventId == contestedEventId, cancellationToken))
        {
            throw ApiException.Conflict("This decision was already appealed.");
        }

        var appeal = new Appeal
        {
            ResourceId = resourceId,
            SubmissionId = submissionId,
            Target = target,
            ContestedEventId = contestedEventId,
            RequesterUserId = actor.Id,
            Justification = justification,
            CreatedAt = now
        };
        context.Appeals.Add(appeal);
        await context.SaveChangesAsync(cancellationToken);
        return ToResponse(appeal);
    }

    // Autoria da versão contestada: a submetida ou, em arquivamento, a publicada (ou a mais recente).
    private async Task<bool> ContributedAsync(
        CatalogResource resource, Guid? submissionId, Guid userId, CancellationToken cancellationToken)
    {
        var number = submissionId is { } id
            ? await context.Submissions.Where(s => s.Id == id).Select(s => s.VersionNumber).SingleAsync(cancellationToken)
            : resource.PublishedVersionNumber
              ?? await context.ResourceVersions.Where(v => v.ResourceId == resource.Id)
                  .MaxAsync(v => v.Number, cancellationToken);
        return await context.VersionContributors.AnyAsync(
            c => c.ResourceId == resource.Id && c.VersionNumber == number && c.UserId == userId, cancellationToken);
    }

    private async Task ReopenReviewAsync(Guid submissionId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var version = await context.Submissions.Where(s => s.Id == submissionId)
            .Select(s => s.Version!).SingleAsync(cancellationToken);
        if (await context.ResourceVersions.AnyAsync(
            v => v.ResourceId == version.ResourceId && v.Number != version.Number
                 && (v.Status == VersionStatus.Draft || v.Status == VersionStatus.InReview),
            cancellationToken))
        {
            throw ApiException.Conflict("This resource already has an open version.", "open_version_exists");
        }

        version.Status = VersionStatus.InReview;
        version.UpdatedAt = now;
        version.Revision = Guid.NewGuid();
    }

    private void Restore(CatalogResource resource, Actor actor, string reason, DateTimeOffset now)
    {
        if (resource.Availability == Availability.EmergencyBlocked)
        {
            // O bloqueio é independente; ao ser removido o recurso volta a ficar ativo.
            resource.AvailabilityBeforeBlock = Availability.Active;
        }
        else if (resource.Availability == Availability.Archived)
        {
            context.AvailabilityEvents.Add(new AvailabilityEvent
            {
                ResourceId = resource.Id,
                ActorUserId = actor.Id,
                From = Availability.Archived,
                To = Availability.Active,
                Justification = reason,
                CreatedAt = now
            });
            resource.Availability = Availability.Active;
        }

        resource.Revision = Guid.NewGuid();
    }

    private static AppealResponse ToResponse(Appeal a) =>
        new(a.Id, a.ResourceId, a.SubmissionId, a.Target, a.Status, a.Justification, a.CreatedAt);
}
