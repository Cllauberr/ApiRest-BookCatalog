using System.ComponentModel.DataAnnotations;
using api_rest.Infrastructure.Api;
using api_rest.Modules.Identity;
using api_rest.Modules.Library.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace api_rest.Modules.Library;

[ApiController]
[Authorize(AuthenticationSchemes = IdentityModule.AuthenticationScheme)]
[Route("api/v1/resources")]
public sealed class ResourcesController(
    PublicCatalogService catalog,
    AuthoringService authoring,
    AvailabilityService availability,
    AppealService appeals) : ControllerBase
{
    private const int MaxContentBytes = 128 * 1024;

    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResponse<ResourceListItemResponse>> Search([FromQuery] SearchQuery query, CancellationToken cancellationToken) =>
        await catalog.SearchAsync(query, cancellationToken);

    [HttpGet("{resourceId:guid}")]
    [AllowAnonymous]
    public async Task<ResourceResponse> Get(Guid resourceId, CancellationToken cancellationToken) =>
        await catalog.GetAsync(resourceId, cancellationToken);

    [HttpPost]
    [MaxBody(MaxContentBytes)]
    public async Task<IActionResult> Create(CreateResourceRequest request, CancellationToken cancellationToken) =>
        DraftCreated(await authoring.CreateResourceAsync(request, User.Actor(), cancellationToken));

    [HttpPost("{resourceId:guid}/versions")]
    [MaxBody(MaxContentBytes)]
    public async Task<IActionResult> CreateVersion(Guid resourceId, VersionContentDto content, CancellationToken cancellationToken) =>
        DraftCreated(await authoring.CreateVersionAsync(resourceId, content, User.Actor(), cancellationToken));

    [HttpGet("{resourceId:guid}/versions/{versionNumber:int:min(1)}")]
    public async Task<VersionResponse> GetVersion(Guid resourceId, int versionNumber, CancellationToken cancellationToken) =>
        WithETag(await authoring.GetVersionAsync(resourceId, versionNumber, User.Actor(), cancellationToken));

    [HttpPut("{resourceId:guid}/versions/{versionNumber:int:min(1)}")]
    [MaxBody(MaxContentBytes)]
    public async Task<VersionResponse> UpdateDraft(
        Guid resourceId, int versionNumber, VersionContentDto content,
        [FromHeader(Name = "If-Match")] string? ifMatch, CancellationToken cancellationToken) =>
        WithETag(await authoring.UpdateDraftAsync(resourceId, versionNumber, content, ifMatch, User.Actor(), cancellationToken));

    [HttpPost("{resourceId:guid}/versions/{versionNumber:int:min(1)}/submissions")]
    public async Task<IActionResult> Submit(
        Guid resourceId, int versionNumber, [FromHeader(Name = "If-Match")] string? ifMatch,
        CancellationToken cancellationToken)
    {
        var submission = await authoring.SubmitAsync(resourceId, versionNumber, ifMatch, User.Actor(), cancellationToken);
        return Created($"/api/v1/moderation/submissions/{submission.SubmissionId}", submission);
    }

    [HttpPost("{resourceId:guid}/appeals")]
    public async Task<IActionResult> AppealArchival(Guid resourceId, JustificationRequest request, CancellationToken cancellationToken)
    {
        var appeal = await appeals.AppealArchivalAsync(resourceId, request.Justification, User.Actor(), cancellationToken);
        return Created($"/api/v1/moderation/appeals/{appeal.AppealId}", appeal);
    }

    [HttpPost("{resourceId:guid}/archive")]
    public async Task<AvailabilityResponse> Archive(Guid resourceId, JustificationRequest request, CancellationToken cancellationToken) =>
        await availability.ArchiveAsync(resourceId, request.Justification, User.Actor(), cancellationToken);

    [HttpPost("{resourceId:guid}/restore")]
    public async Task<AvailabilityResponse> Restore(Guid resourceId, JustificationRequest request, CancellationToken cancellationToken) =>
        await availability.RestoreAsync(resourceId, request.Justification, User.Actor(), cancellationToken);

    [HttpPut("{resourceId:guid}/emergency-block")]
    public async Task<AvailabilityResponse> Block(Guid resourceId, EmergencyRequest request, CancellationToken cancellationToken) =>
        await availability.BlockAsync(resourceId, request, User.Actor(), cancellationToken);

    [HttpDelete("{resourceId:guid}/emergency-block")]
    public async Task<AvailabilityResponse> Unblock(
        Guid resourceId, [FromQuery, Required, MaxLength(100)] string incidentReference,
        CancellationToken cancellationToken) =>
        await availability.UnblockAsync(resourceId, incidentReference, User.Actor(), cancellationToken);

    private IActionResult DraftCreated(VersionResult result)
    {
        Response.Headers.ETag = result.ETag;
        return Created($"/api/v1/resources/{result.Body.ResourceId}/versions/{result.Body.VersionNumber}", result.Body);
    }

    private VersionResponse WithETag(VersionResult result)
    {
        Response.Headers.ETag = result.ETag;
        return result.Body;
    }
}

[ApiController]
[Authorize(AuthenticationSchemes = IdentityModule.AuthenticationScheme)]
[Route("api/v1/me")]
public sealed class MyContentController(AuthoringService authoring) : ControllerBase
{
    [HttpGet("contributions")]
    public async Task<PageResponse<ContributionItemResponse>> Contributions(
        [FromQuery] ContributionQuery query, CancellationToken cancellationToken) =>
        await authoring.ListContributionsAsync(query, User.Actor(), cancellationToken);
}

[ApiController]
[Authorize(AuthenticationSchemes = IdentityModule.AuthenticationScheme)]
[Route("api/v1/moderation")]
public sealed class ModerationController(ReviewService reviews, AppealService appeals) : ControllerBase
{
    [HttpGet("queue")]
    public async Task<PageResponse<QueueItemResponse>> Queue([FromQuery] QueueQuery query, CancellationToken cancellationToken) =>
        await reviews.QueueAsync(query, User.Actor(), cancellationToken);

    [HttpGet("submissions/{submissionId:guid}")]
    public async Task<ModerationSubmissionResponse> Submission(Guid submissionId, CancellationToken cancellationToken) =>
        await reviews.GetAsync(submissionId, User.Actor(), cancellationToken);

    [HttpPost("submissions/{submissionId:guid}/request-changes")]
    public async Task<ReviewDecisionResponse> RequestChanges(
        Guid submissionId, RequiredCommentRequest request, CancellationToken cancellationToken) =>
        await reviews.DecideAsync(submissionId, ReviewDecision.ChangesRequested, request.Comment, User.Actor(), cancellationToken);

    [HttpPost("submissions/{submissionId:guid}/approve")]
    public async Task<ReviewDecisionResponse> Approve(
        Guid submissionId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OptionalCommentRequest? request,
        CancellationToken cancellationToken) =>
        await reviews.DecideAsync(submissionId, ReviewDecision.Approved, request?.Comment, User.Actor(), cancellationToken);

    [HttpPost("submissions/{submissionId:guid}/reject")]
    public async Task<ReviewDecisionResponse> Reject(
        Guid submissionId, JustificationRequest request, CancellationToken cancellationToken) =>
        await reviews.DecideAsync(submissionId, ReviewDecision.Rejected, request.Justification, User.Actor(), cancellationToken);

    [HttpPost("submissions/{submissionId:guid}/appeals")]
    public async Task<IActionResult> AppealRejection(
        Guid submissionId, JustificationRequest request, CancellationToken cancellationToken)
    {
        var appeal = await appeals.AppealRejectionAsync(submissionId, request.Justification, User.Actor(), cancellationToken);
        return Created($"/api/v1/moderation/appeals/{appeal.AppealId}", appeal);
    }

    [HttpGet("appeals")]
    public async Task<PageResponse<AppealResponse>> Appeals([FromQuery] PageQuery query, CancellationToken cancellationToken) =>
        await appeals.ListPendingAsync(query, User.Actor(), cancellationToken);

    [HttpPost("appeals/{appealId:guid}/decision")]
    public async Task<AppealResponse> DecideAppeal(
        Guid appealId, AppealDecisionRequest request, CancellationToken cancellationToken) =>
        await appeals.DecideAsync(appealId, request, User.Actor(), cancellationToken);
}

[ApiController]
[Authorize(AuthenticationSchemes = IdentityModule.AuthenticationScheme)]
[Route("api/v1/taxonomies/{moduleKey}/categories")]
public sealed class CategoriesController(CategoryService categories) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResponse<object>> List(
        string moduleKey, [FromQuery] CategoryQuery query, CancellationToken cancellationToken) =>
        await categories.ListAsync(
            moduleKey, query, User.Identity?.IsAuthenticated == true ? User.Actor() : null, cancellationToken);

    [HttpPost]
    public async Task<IActionResult> Create(string moduleKey, CategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await categories.CreateAsync(moduleKey, request, User.Actor(), cancellationToken);
        return Created($"/api/v1/taxonomies/{moduleKey}/categories/{category.CategoryId}", category);
    }

    [HttpPut("{categoryId:guid}")]
    public async Task<CategoryAdminResponse> Update(
        string moduleKey, Guid categoryId, CategoryRequest request, CancellationToken cancellationToken) =>
        await categories.UpdateAsync(moduleKey, categoryId, request, User.Actor(), cancellationToken);
}
