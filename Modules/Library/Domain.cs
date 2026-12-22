namespace api_rest.Modules.Library.Domain;

public enum VersionStatus { Draft, InReview, ChangesRequested, Rejected, Published }

public enum Availability { Active, Archived, EmergencyBlocked }

public enum ContentOrigin { Original, External }

public enum TestCasePriority { P0, P1, P2, P3 }

public enum ReviewDecision { ChangesRequested, Approved, Rejected }

public enum AppealTarget { Rejection, Archival }

public enum AppealStatus { Pending, Accepted, Denied }

public sealed class Category
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string ModuleKey { get; init; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public bool IsPublishable { get; set; }
}

public sealed class CatalogResource
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string ModuleKey { get; init; }
    public required Guid CategoryId { get; init; }
    public Category? Category { get; init; }
    public Availability Availability { get; set; }
    public Availability? AvailabilityBeforeBlock { get; set; }
    public int? PublishedVersionNumber { get; set; }
    public required DateTimeOffset CreatedAt { get; init; }
    public Guid Revision { get; set; } = Guid.NewGuid();
}

public sealed class ResourceVersion
{
    public required Guid ResourceId { get; init; }
    public CatalogResource? Resource { get; init; }
    public required int Number { get; init; }
    public VersionStatus Status { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string Language { get; set; } = string.Empty;
    public ContentOrigin Origin { get; set; }
    public bool AiAssisted { get; set; }
    public string? ChangeSummary { get; set; }
    public TestCasePriority Priority { get; set; }
    public List<string> Preconditions { get; set; } = [];
    public List<TestStep> Steps { get; set; } = [];
    public List<VersionSource> Sources { get; set; } = [];
    public required DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public Guid Revision { get; set; } = Guid.NewGuid();
    public List<VersionContributor> Contributors { get; init; } = [];
}

public sealed class TestStep
{
    public int Order { get; set; }
    public string Action { get; set; } = string.Empty;
    public string ExpectedResult { get; set; } = string.Empty;
}

public sealed class VersionSource
{
    public string Url { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Publisher { get; set; }
    public string? Author { get; set; }
    public DateTimeOffset AccessedAt { get; set; }
    public string? SourceVersion { get; set; }
    public string? License { get; set; }
}

public sealed class VersionContributor
{
    public Guid ResourceId { get; init; }
    public int VersionNumber { get; init; }
    public required Guid UserId { get; init; }
    public bool IsPrimary { get; init; }
}

public sealed class Submission
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid ResourceId { get; init; }
    public required int VersionNumber { get; init; }
    public ResourceVersion? Version { get; init; }
    public required Guid SubmitterUserId { get; init; }
    public required DateTimeOffset SubmittedAt { get; init; }
}

public sealed class ReviewEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid SubmissionId { get; init; }
    public required Guid ReviewerUserId { get; init; }
    public required ReviewDecision Decision { get; init; }
    public string? Comment { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}

public sealed class AvailabilityEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid ResourceId { get; init; }
    public required Guid ActorUserId { get; init; }
    public required Availability From { get; init; }
    public required Availability To { get; init; }
    public required string Justification { get; init; }
    public string? IncidentReference { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}

public sealed class Appeal
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required Guid ResourceId { get; init; }
    public CatalogResource? Resource { get; init; }
    public Guid? SubmissionId { get; init; }
    public required AppealTarget Target { get; init; }
    /// <summary>Decisão contestada; cada uma admite uma única apelação.</summary>
    public required Guid ContestedEventId { get; init; }
    public required Guid RequesterUserId { get; init; }
    public required string Justification { get; init; }
    public AppealStatus Status { get; set; }
    public required DateTimeOffset CreatedAt { get; init; }
    public Guid? DecidedByUserId { get; set; }
    public DateTimeOffset? DecidedAt { get; set; }
    public string? Reason { get; set; }
    public Guid Revision { get; set; } = Guid.NewGuid();
}
