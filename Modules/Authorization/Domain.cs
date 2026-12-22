namespace api_rest.Modules.Authorization.Domain;

public static class Roles
{
    public const string Member = "Member";
    public const string Contributor = "Contributor";
    public const string Reviewer = "Reviewer";
    public const string EditorialAdmin = "EditorialAdmin";
    public const string PlatformAdmin = "PlatformAdmin";

    public static readonly string[] All = [Member, Contributor, Reviewer, EditorialAdmin, PlatformAdmin];
    public static readonly string[] Administrative = [EditorialAdmin, PlatformAdmin];
}

public static class Permissions
{
    public const string ResourceReadDraft = "resource.read.draft";
    public const string ResourceCreate = "resource.create";
    public const string ResourceEditOwn = "resource.edit.own";
    public const string ResourceSubmit = "resource.submit";
    public const string ResourceArchive = "resource.archive";
    public const string ResourceEmergencyBlock = "resource.emergency-block";
    public const string ReviewQueueRead = "review.queue.read";
    public const string ReviewRequestChanges = "review.request-changes";
    public const string ReviewApprove = "review.approve";
    public const string ReviewReject = "review.reject";
    public const string AppealDecide = "appeal.decide";
    public const string TaxonomyManage = "taxonomy.manage";

    /// <summary>Permissões que um EditorialAdmin só recebe por concessão individual.</summary>
    public static readonly string[] IndividuallyGrantable = [ReviewRequestChanges, ReviewApprove, ReviewReject, AppealDecide];

    public static readonly IReadOnlyList<(string Role, string Permission)> RoleDefaults =
    [
        (Roles.Contributor, ResourceReadDraft),
        (Roles.Contributor, ResourceCreate),
        (Roles.Contributor, ResourceEditOwn),
        (Roles.Contributor, ResourceSubmit),
        (Roles.Reviewer, ResourceReadDraft),
        (Roles.Reviewer, ReviewQueueRead),
        (Roles.Reviewer, ReviewRequestChanges),
        (Roles.Reviewer, ReviewApprove),
        (Roles.Reviewer, ReviewReject),
        (Roles.Reviewer, AppealDecide),
        (Roles.EditorialAdmin, ResourceReadDraft),
        (Roles.EditorialAdmin, ReviewQueueRead),
        (Roles.EditorialAdmin, TaxonomyManage),
        (Roles.EditorialAdmin, ResourceArchive),
        (Roles.PlatformAdmin, ResourceEmergencyBlock)
    ];
}

public sealed class RolePermission
{
    public required string Role { get; init; }
    public required string Permission { get; init; }
}

public sealed class ScopedRoleAssignment
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid UserId { get; init; }
    public required string Role { get; init; }
    public string? ModuleKey { get; init; }
    public required DateTimeOffset GrantedAt { get; init; }
    public DateTimeOffset? RevokedAt { get; set; }
    public required string Justification { get; init; }
}

public sealed class ScopedPermissionAssignment
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid UserId { get; init; }
    public required string Permission { get; init; }
    public required string ModuleKey { get; init; }
    public required DateTimeOffset GrantedAt { get; init; }
    public DateTimeOffset? RevokedAt { get; set; }
    public required string Justification { get; init; }
}

public sealed class AdministrativeAuditEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Actor { get; init; }
    public required string Action { get; init; }
    public Guid? TargetUserId { get; init; }
    public required string Details { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}
