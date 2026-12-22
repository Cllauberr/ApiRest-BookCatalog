using System.Globalization;
using System.Text;
using api_rest.Modules.Library.Domain;

namespace api_rest.Modules.Library;

internal static class ContentMapper
{
    public static void Apply(ResourceVersion version, VersionContentDto content, DateTimeOffset now)
    {
        version.Title = content.Title.Trim();
        version.Slug = Slugify(version.Title);
        version.Summary = content.Summary;
        version.Language = content.Language;
        version.Origin = content.Origin;
        version.AiAssisted = content.AiAssisted;
        version.ChangeSummary = content.ChangeSummary;
        version.Priority = content.Details.Priority;
        version.Preconditions = content.Details.Preconditions.ToList();
        version.Steps = content.Details.Steps
            .Select(s => new TestStep { Order = s.Order, Action = s.Action, ExpectedResult = s.ExpectedResult })
            .ToList();
        version.Sources = content.Sources
            .Select(s => new VersionSource
            {
                Url = s.Url,
                Title = s.Title,
                Publisher = s.Publisher,
                Author = s.Author,
                AccessedAt = s.AccessedAt.ToUniversalTime(),
                SourceVersion = s.SourceVersion,
                License = s.License
            })
            .ToList();
        version.UpdatedAt = now;
        version.Revision = Guid.NewGuid();
    }

    public static VersionContentDto Content(ResourceVersion version) => new()
    {
        Title = version.Title,
        Summary = version.Summary,
        Language = version.Language,
        ChangeSummary = version.ChangeSummary,
        Origin = version.Origin,
        AiAssisted = version.AiAssisted,
        Details = Details(version),
        Sources = Sources(version)
    };

    public static TestCaseDetailsDto Details(ResourceVersion version) => new()
    {
        Kind = "test-case",
        Priority = version.Priority,
        Preconditions = version.Preconditions,
        Steps = version.Steps.OrderBy(s => s.Order)
            .Select(s => new TestCaseStepDto { Order = s.Order, Action = s.Action, ExpectedResult = s.ExpectedResult })
            .ToList()
    };

    public static List<SourceDto> Sources(ResourceVersion version) => version.Sources
        .Select(s => new SourceDto
        {
            Url = s.Url,
            Title = s.Title,
            Publisher = s.Publisher,
            Author = s.Author,
            AccessedAt = s.AccessedAt,
            SourceVersion = s.SourceVersion,
            License = s.License
        })
        .ToList();

    public static string Slugify(string title)
    {
        var builder = new StringBuilder();
        foreach (var character in title.Normalize(NormalizationForm.FormD).ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(character))
            {
                builder.Append(character);
            }
            else if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark
                     && builder.Length > 0 && builder[^1] != '-')
            {
                builder.Append('-');
            }
        }

        var slug = builder.ToString().Trim('-');
        return slug.Length == 0 ? "item" : slug;
    }
}
