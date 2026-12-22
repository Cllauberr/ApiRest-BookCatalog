using System.ComponentModel.DataAnnotations;
using api_rest.Infrastructure.Api;
using api_rest.Modules.Library.Domain;

namespace api_rest.Modules.Library;

/// <summary>Passo ordenado de um caso de teste.</summary>
public sealed record TestCaseStepDto
{
    [Range(1, 100)]
    public required int Order { get; init; }

    [Required, MaxLength(2000)]
    public required string Action { get; init; }

    [Required, MaxLength(2000)]
    public required string ExpectedResult { get; init; }
}

/// <summary>Detalhes tipados da TestCase Library.</summary>
public sealed record TestCaseDetailsDto : IValidatableObject
{
    [Required, AllowedValues("test-case")]
    public required string Kind { get; init; }

    [MaxLength(25)]
    public IReadOnlyList<string> Preconditions { get; init; } = [];

    [Required, MinLength(1), MaxLength(100)]
    public required IReadOnlyList<TestCaseStepDto> Steps { get; init; }

    public required TestCasePriority Priority { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Preconditions is null || Preconditions.Any(p => string.IsNullOrWhiteSpace(p) || p.Length > 1000))
        {
            yield return new ValidationResult("Each precondition must have 1 to 1000 characters.", ["preconditions"]);
        }

        if (Steps is not null && !Steps.Select((step, index) => step?.Order == index + 1).All(ok => ok))
        {
            yield return new ValidationResult("Steps must be ordered sequentially starting at 1.", ["steps"]);
        }
    }
}

/// <summary>Registro de procedência. A API nunca acessa a URL.</summary>
public sealed record SourceDto : IValidatableObject
{
    [Required, MaxLength(2048)]
    public required string Url { get; init; }

    [Required, MaxLength(200)]
    public required string Title { get; init; }

    [MaxLength(200)]
    public string? Publisher { get; init; }

    [MaxLength(200)]
    public string? Author { get; init; }

    public required DateTimeOffset AccessedAt { get; init; }

    [MaxLength(200)]
    public string? SourceVersion { get; init; }

    [MaxLength(200)]
    public string? License { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Uri.TryCreate(Url, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            yield return new ValidationResult("The source URL must use http or https.", ["url"]);
        }
    }
}

/// <summary>Conteúdo editável de uma versão.</summary>
public sealed record VersionContentDto
{
    [Required, MaxLength(200)]
    public required string Title { get; init; }

    [MaxLength(2000)]
    public string? Summary { get; init; }

    [Required, AllowedValues("pt-BR", "en-US")]
    public required string Language { get; init; }

    [MaxLength(500)]
    public string? ChangeSummary { get; init; }

    [Required]
    public required TestCaseDetailsDto Details { get; init; }

    [MaxLength(20)]
    public IReadOnlyList<SourceDto> Sources { get; init; } = [];

    public required ContentOrigin Origin { get; init; }

    public required bool AiAssisted { get; init; }
}

/// <summary>Novo recurso com o primeiro rascunho.</summary>
public sealed record CreateResourceRequest
{
    [Required, AllowedValues(ModuleKeys.TestCaseLibrary)]
    public required string ModuleKey { get; init; }

    public required Guid CategoryId { get; init; }

    [Required]
    public required VersionContentDto InitialVersion { get; init; }
}

/// <summary>Categoria de um módulo.</summary>
public sealed record CategoryRequest
{
    [Required, MaxLength(100)]
    public required string Name { get; init; }

    [Required, MaxLength(100), RegularExpression("^[a-z0-9]+(-[a-z0-9]+)*$")]
    public required string Slug { get; init; }

    public Guid? ParentCategoryId { get; init; }

    public required bool IsPublishable { get; init; }
}

public record CategoryResponse(Guid CategoryId, string Name, string Slug, Guid? ParentCategoryId);

public sealed record CategoryAdminResponse(Guid CategoryId, string Name, string Slug, Guid? ParentCategoryId, bool IsPublishable)
    : CategoryResponse(CategoryId, Name, Slug, ParentCategoryId);

public sealed record PublicVersionResponse(
    int Number, string Title, string Slug, string? Summary, string Language, DateTimeOffset UpdatedAt);

public record ResourceListItemResponse(Guid ResourceId, string ModuleKey, CategoryResponse Category, PublicVersionResponse Version);

public sealed record ResourceResponse(
    Guid ResourceId,
    string ModuleKey,
    CategoryResponse Category,
    PublicVersionResponse Version,
    TestCaseDetailsDto Details,
    IReadOnlyList<SourceDto> Sources)
    : ResourceListItemResponse(ResourceId, ModuleKey, Category, Version);

/// <summary>Retorno editorial sem identificar o revisor.</summary>
public sealed record ReviewFeedbackResponse(ReviewDecision Decision, string? Comment, DateTimeOffset DecidedAt);

public sealed record VersionResponse(
    Guid ResourceId,
    int VersionNumber,
    VersionStatus VersionStatus,
    VersionContentDto Content,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<ReviewFeedbackResponse> ReviewFeedback);

public sealed record ContributionItemResponse(
    Guid ResourceId,
    int VersionNumber,
    string Title,
    VersionStatus VersionStatus,
    Availability Availability,
    Guid? SubmissionId,
    AppealStatus? AppealStatus);

public sealed record SubmissionResponse(
    Guid SubmissionId, Guid ResourceId, int VersionNumber, VersionStatus VersionStatus, DateTimeOffset SubmittedAt);

public sealed record QueueItemResponse(
    Guid SubmissionId, Guid ResourceId, string ModuleKey, int VersionNumber, string Title, DateTimeOffset SubmittedAt);

public sealed record ModerationSubmissionResponse(
    Guid SubmissionId,
    Guid ResourceId,
    int VersionNumber,
    VersionStatus VersionStatus,
    DateTimeOffset SubmittedAt,
    VersionContentDto Content,
    bool CanDecide);

/// <summary>Comentário acionável.</summary>
public sealed record RequiredCommentRequest
{
    [Required, MaxLength(2000)]
    public required string Comment { get; init; }
}

/// <summary>Comentário opcional.</summary>
public sealed record OptionalCommentRequest
{
    [MaxLength(2000)]
    public string? Comment { get; init; }
}

/// <summary>Justificativa obrigatória.</summary>
public sealed record JustificationRequest
{
    [Required, MaxLength(2000)]
    public required string Justification { get; init; }
}

/// <summary>Bloqueio emergencial ligado a um incidente.</summary>
public sealed record EmergencyRequest
{
    [Required, MaxLength(2000)]
    public required string Justification { get; init; }

    [Required, MaxLength(100)]
    public required string IncidentReference { get; init; }
}

/// <summary>Resultado de uma apelação.</summary>
public sealed record AppealDecisionRequest
{
    [Required, AllowedValues("Accepted", "Denied")]
    public required string Decision { get; init; }

    [Required, MaxLength(2000)]
    public required string Reason { get; init; }
}

public sealed record ReviewDecisionResponse(
    Guid SubmissionId, ReviewDecision Decision, VersionStatus ResultingVersionStatus, DateTimeOffset DecidedAt);

public sealed record AppealResponse(
    Guid AppealId,
    Guid ResourceId,
    Guid? SubmissionId,
    AppealTarget Target,
    AppealStatus Status,
    string Justification,
    DateTimeOffset CreatedAt);

public sealed record AvailabilityResponse(Guid ResourceId, Availability Availability, DateTimeOffset ChangedAt);

public sealed class SearchQuery : PageQuery
{
    [MaxLength(100)]
    public string? Q { get; init; }

    [AllowedValues(null, ModuleKeys.TestCaseLibrary)]
    public string? ModuleKey { get; init; }

    public Guid? CategoryId { get; init; }

    [AllowedValues(null, "pt-BR", "en-US")]
    public string? Language { get; init; }

    [AllowedValues("updatedAtDesc", "titleAsc")]
    public string Sort { get; init; } = "updatedAtDesc";
}

public sealed class ContributionQuery : PageQuery
{
    [EnumDataType(typeof(VersionStatus))]
    public VersionStatus? VersionStatus { get; init; }
}

public sealed class QueueQuery : PageQuery
{
    [AllowedValues(null, ModuleKeys.TestCaseLibrary)]
    public string? ModuleKey { get; init; }
}

public sealed class CategoryQuery : PageQuery
{
    public bool IncludeUnpublished { get; init; }
}
