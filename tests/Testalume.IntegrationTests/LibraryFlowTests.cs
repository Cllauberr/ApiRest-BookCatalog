using System.Net;
using System.Net.Http.Json;
using api_rest.Modules.Authorization.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Testalume.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class LibraryFlowTests(ApiFactory factory)
{
    private const string Module = "test-case-library";
    private const string Categories = $"/api/v1/taxonomies/{Module}/categories";

    private sealed record Team(TestUser Admin, TestUser Author, TestUser Reviewer, string CategoryId);

    private sealed record Draft(string ResourceId, int Number, string ETag)
    {
        public string Url => $"/api/v1/resources/{ResourceId}/versions/{Number}";
    }

    // EditorialAdmin exige MFA; o teste ativa o TOTP antes de administrar categorias.
    private async Task<TestUser> EnableMfaAsync(TestUser user)
    {
        var enrollment = await (await user.Client.PostAsync("/api/v1/identity/me/mfa/totp", null)
            .EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync();
        await user.Client.PostAsJsonAsync(
                "/api/v1/identity/me/mfa/totp/confirmations",
                new { code = TestAccounts.Totp(enrollment.GetProperty("sharedKey").GetString()!) })
            .EnsureStatusAsync(HttpStatusCode.OK);
        return user;
    }

    private async Task<Team> CreateTeamAsync()
    {
        var admin = await EnableMfaAsync(await factory.CreateUserAsync((Roles.EditorialAdmin, Module)));
        var author = await factory.CreateUserAsync((Roles.Contributor, Module));
        var reviewer = await factory.CreateUserAsync((Roles.Reviewer, Module));
        var slug = $"c-{Guid.NewGuid():N}";
        var category = await (await admin.Client.PostAsJsonAsync(Categories, new { name = slug, slug, isPublishable = true })
            .EnsureStatusAsync(HttpStatusCode.Created)).ReadJsonAsync();
        return new Team(admin, author, reviewer, category.GetProperty("categoryId").GetString()!);
    }

    private static object Content(string title, string origin = "Original") => new
    {
        title,
        language = "pt-BR",
        origin,
        aiAssisted = false,
        details = new
        {
            kind = "test-case",
            priority = "P2",
            steps = new[] { new { order = 1, action = "Abrir a página", expectedResult = "A página é exibida" } }
        }
    };

    private static async Task<Draft> ReadDraftAsync(HttpResponseMessage response)
    {
        var body = await response.ReadJsonAsync();
        return new Draft(
            body.GetProperty("resourceId").GetString()!,
            body.GetProperty("versionNumber").GetInt32(),
            response.Headers.ETag!.Tag);
    }

    private static async Task<Draft> CreateDraftAsync(Team team, string title = "Caso de teste", string origin = "Original")
    {
        var response = await team.Author.Client.PostAsJsonAsync("/api/v1/resources", new
        {
            moduleKey = Module,
            categoryId = team.CategoryId,
            initialVersion = Content(title, origin)
        }).EnsureStatusAsync(HttpStatusCode.Created);
        Assert.NotNull(response.Headers.Location);
        return await ReadDraftAsync(response);
    }

    private static Task<HttpResponseMessage> SendAsync(
        HttpClient client, HttpMethod method, string url, object? body, string? ifMatch)
    {
        var request = new HttpRequestMessage(method, url);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        if (ifMatch is not null)
        {
            request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        }

        return client.SendAsync(request);
    }

    private static async Task<string> SubmitAsync(Team team, Draft draft)
    {
        var response = await SendAsync(team.Author.Client, HttpMethod.Post, $"{draft.Url}/submissions", null, draft.ETag)
            .EnsureStatusAsync(HttpStatusCode.Created);
        return (await response.ReadJsonAsync()).GetProperty("submissionId").GetString()!;
    }

    private static Task<HttpResponseMessage> DecideAsync(TestUser user, string submissionId, string action, object? body = null) =>
        SendAsync(user.Client, HttpMethod.Post, $"/api/v1/moderation/submissions/{submissionId}/{action}", body, null);

    private async Task<(Draft Draft, string SubmissionId)> PublishAsync(Team team, string title = "Caso publicado")
    {
        var draft = await CreateDraftAsync(team, title);
        var submission = await SubmitAsync(team, draft);
        await DecideAsync(team.Reviewer, submission, "approve").EnsureStatusAsync(HttpStatusCode.OK);
        return (draft, submission);
    }

    [Fact]
    public async Task Only_the_current_published_version_is_public()
    {
        var team = await CreateTeamAsync();
        var anonymous = factory.CreateClient();
        var draft = await CreateDraftAsync(team, "Validação de acesso");
        var publicUrl = $"/api/v1/resources/{draft.ResourceId}";

        await anonymous.GetAsync(publicUrl).EnsureStatusAsync(HttpStatusCode.NotFound);
        var submission = await SubmitAsync(team, draft);
        await anonymous.GetAsync(publicUrl).EnsureStatusAsync(HttpStatusCode.NotFound);
        var approved = await (await DecideAsync(team.Reviewer, submission, "approve")
            .EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync();
        Assert.Equal("Published", approved.GetProperty("resultingVersionStatus").GetString());

        var published = await (await anonymous.GetAsync(publicUrl).EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync();
        Assert.Equal("validacao-de-acesso", published.GetProperty("version").GetProperty("slug").GetString());
        Assert.False(published.GetRawText().Contains(team.Author.Email, StringComparison.OrdinalIgnoreCase));

        var search = await (await anonymous.GetAsync($"/api/v1/resources?q=acesso&categoryId={team.CategoryId}")
            .EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync();
        Assert.Single(search.GetProperty("items").EnumerateArray());

        // Uma nova versão em rascunho não substitui a publicada.
        var second = await team.Author.Client.PostAsJsonAsync($"{publicUrl}/versions", Content("Título novo"))
            .EnsureStatusAsync(HttpStatusCode.Created);
        Assert.Equal(2, (await ReadDraftAsync(second)).Number);
        await team.Author.Client.PostAsJsonAsync($"{publicUrl}/versions", Content("Outro"))
            .EnsureStatusAsync(HttpStatusCode.Conflict);
        var current = await (await anonymous.GetAsync(publicUrl)).ReadJsonAsync();
        Assert.Equal(1, current.GetProperty("version").GetProperty("number").GetInt32());
    }

    [Fact]
    public async Task Draft_updates_require_the_current_etag()
    {
        var team = await CreateTeamAsync();
        var draft = await CreateDraftAsync(team);
        var client = team.Author.Client;

        await SendAsync(client, HttpMethod.Put, draft.Url, Content("A"), null)
            .EnsureStatusAsync(HttpStatusCode.PreconditionRequired);
        await SendAsync(client, HttpMethod.Put, draft.Url, Content("A"), "*")
            .EnsureStatusAsync(HttpStatusCode.PreconditionFailed);
        var updated = await SendAsync(client, HttpMethod.Put, draft.Url, Content("A"), draft.ETag)
            .EnsureStatusAsync(HttpStatusCode.OK);
        Assert.NotEqual(draft.ETag, updated.Headers.ETag!.Tag);
        await SendAsync(client, HttpMethod.Put, draft.Url, Content("B"), draft.ETag)
            .EnsureStatusAsync(HttpStatusCode.PreconditionFailed);

        await SubmitAsync(team, draft with { ETag = updated.Headers.ETag.Tag });
        await SendAsync(client, HttpMethod.Put, draft.Url, Content("C"), updated.Headers.ETag.Tag)
            .EnsureStatusAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Access_is_denied_by_default_and_authors_cannot_review_themselves()
    {
        var team = await CreateTeamAsync();
        var member = await factory.CreateUserAsync();
        var draft = await CreateDraftAsync(team);

        await member.Client.PostAsJsonAsync("/api/v1/resources", new
        {
            moduleKey = Module,
            categoryId = team.CategoryId,
            initialVersion = Content("Sem permissão")
        }).EnsureStatusAsync(HttpStatusCode.Forbidden);
        await member.Client.GetAsync(draft.Url).EnsureStatusAsync(HttpStatusCode.NotFound);
        await team.Reviewer.Client.GetAsync(draft.Url).EnsureStatusAsync(HttpStatusCode.NotFound);
        await member.Client.GetAsync("/api/v1/moderation/queue").EnsureStatusAsync(HttpStatusCode.Forbidden);
        await factory.CreateClient().GetAsync(draft.Url).EnsureStatusAsync(HttpStatusCode.Unauthorized);

        await factory.GrantAsync(g => g.GrantRoleAsync(team.Author.Email, Roles.Reviewer, Module, "conflict test"));
        var submission = await SubmitAsync(team, draft);
        await DecideAsync(team.Author, submission, "approve").EnsureStatusAsync(HttpStatusCode.Forbidden);
        await DecideAsync(member, submission, "approve").EnsureStatusAsync(HttpStatusCode.NotFound);
        // EditorialAdmin vê a fila, mas só decide com concessão individual.
        await DecideAsync(team.Admin, submission, "approve").EnsureStatusAsync(HttpStatusCode.Forbidden);
        await factory.GrantAsync(g => g.GrantPermissionAsync(team.Admin.Email, Permissions.ReviewApprove, Module, "exception"));
        await DecideAsync(team.Admin, submission, "approve").EnsureStatusAsync(HttpStatusCode.OK);
        await DecideAsync(team.Reviewer, submission, "approve").EnsureStatusAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task External_content_needs_a_source_and_feedback_reaches_the_author()
    {
        var team = await CreateTeamAsync();
        var external = await CreateDraftAsync(team, origin: "External");
        await SendAsync(team.Author.Client, HttpMethod.Post, $"{external.Url}/submissions", null, external.ETag)
            .EnsureStatusAsync(HttpStatusCode.BadRequest);

        var draft = await CreateDraftAsync(team);
        var submission = await SubmitAsync(team, draft);
        await DecideAsync(team.Reviewer, submission, "request-changes", new { comment = " " })
            .EnsureStatusAsync(HttpStatusCode.BadRequest);
        await DecideAsync(team.Reviewer, submission, "request-changes", new { comment = "Detalhe o resultado." })
            .EnsureStatusAsync(HttpStatusCode.OK);

        var version = await (await team.Author.Client.GetAsync(draft.Url)).ReadJsonAsync();
        var feedback = Assert.Single(version.GetProperty("reviewFeedback").EnumerateArray());
        Assert.Equal("Detalhe o resultado.", feedback.GetProperty("comment").GetString());
        var mine = await (await team.Author.Client.GetAsync("/api/v1/me/contributions?versionStatus=ChangesRequested")
            .EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync();
        Assert.Single(mine.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task Accepted_appeal_reopens_review_for_a_different_reviewer()
    {
        var team = await CreateTeamAsync();
        var other = await factory.CreateUserAsync((Roles.Reviewer, Module));
        var draft = await CreateDraftAsync(team);
        var submission = await SubmitAsync(team, draft);
        await DecideAsync(team.Reviewer, submission, "reject", new { justification = "Fora do escopo." })
            .EnsureStatusAsync(HttpStatusCode.OK);

        var appeal = await (await DecideAsync(team.Author, submission, "appeals", new { justification = "Está no escopo." })
            .EnsureStatusAsync(HttpStatusCode.Created)).ReadJsonAsync();
        await DecideAsync(team.Author, submission, "appeals", new { justification = "Outra vez." })
            .EnsureStatusAsync(HttpStatusCode.Conflict);

        var decision = $"/api/v1/moderation/appeals/{appeal.GetProperty("appealId").GetString()}/decision";
        var accept = new { decision = "Accepted", reason = "Procede." };
        await team.Reviewer.Client.PostAsJsonAsync(decision, accept).EnsureStatusAsync(HttpStatusCode.Forbidden);
        await other.Client.PostAsJsonAsync(decision, accept).EnsureStatusAsync(HttpStatusCode.OK);

        await factory.CreateClient().GetAsync($"/api/v1/resources/{draft.ResourceId}")
            .EnsureStatusAsync(HttpStatusCode.NotFound);
        await DecideAsync(team.Reviewer, submission, "approve").EnsureStatusAsync(HttpStatusCode.Forbidden);
        await DecideAsync(other, submission, "approve").EnsureStatusAsync(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Archive_and_emergency_block_hide_without_erasing_history()
    {
        var team = await CreateTeamAsync();
        var platform = await EnableMfaAsync(await factory.CreateUserAsync((Roles.PlatformAdmin, null)));
        var (draft, _) = await PublishAsync(team);
        var url = $"/api/v1/resources/{draft.ResourceId}";
        var anonymous = factory.CreateClient();
        var reason = new { justification = "Conteúdo desatualizado." };

        await team.Author.Client.PostAsJsonAsync($"{url}/archive", reason).EnsureStatusAsync(HttpStatusCode.Forbidden);
        await team.Admin.Client.PostAsJsonAsync($"{url}/archive", reason).EnsureStatusAsync(HttpStatusCode.OK);
        await anonymous.GetAsync(url).EnsureStatusAsync(HttpStatusCode.NotFound);
        await team.Admin.Client.PostAsJsonAsync($"{url}/archive", reason).EnsureStatusAsync(HttpStatusCode.Conflict);

        var incident = new { justification = "Incidente.", incidentReference = "INC-1" };
        await team.Admin.Client.PutAsJsonAsync($"{url}/emergency-block", incident).EnsureStatusAsync(HttpStatusCode.NotFound);
        await platform.Client.PutAsJsonAsync($"{url}/emergency-block", incident).EnsureStatusAsync(HttpStatusCode.OK);
        await team.Admin.Client.PostAsJsonAsync($"{url}/restore", reason).EnsureStatusAsync(HttpStatusCode.Conflict);
        var unblocked = await (await platform.Client.DeleteAsync($"{url}/emergency-block?incidentReference=INC-1")
            .EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync();
        Assert.Equal("Archived", unblocked.GetProperty("availability").GetString());

        var appeal = await (await team.Author.Client.PostAsJsonAsync($"{url}/appeals", new { justification = "Ainda vale." })
            .EnsureStatusAsync(HttpStatusCode.Created)).ReadJsonAsync();
        var pending = await (await team.Reviewer.Client.GetAsync("/api/v1/moderation/appeals")
            .EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync();
        Assert.NotEmpty(pending.GetProperty("items").EnumerateArray());
        await team.Reviewer.Client.PostAsJsonAsync(
                $"/api/v1/moderation/appeals/{appeal.GetProperty("appealId").GetString()}/decision",
                new { decision = "Accepted", reason = "Procede." })
            .EnsureStatusAsync(HttpStatusCode.OK);
        await anonymous.GetAsync(url).EnsureStatusAsync(HttpStatusCode.OK);

        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TestalumeDbContext>();
        var id = Guid.Parse(draft.ResourceId);
        Assert.Equal(1, await context.ResourceVersions.CountAsync(v => v.ResourceId == id));
        await Assert.ThrowsAnyAsync<Exception>(() => context.ReviewEvents.ExecuteDeleteAsync());
        await Assert.ThrowsAnyAsync<Exception>(() => context.AvailabilityEvents.ExecuteDeleteAsync());
    }

    [Fact]
    public async Task Categories_hide_unpublishable_entries_and_reject_cycles()
    {
        var team = await CreateTeamAsync();
        var slug = $"h-{Guid.NewGuid():N}";
        var hidden = await (await team.Admin.Client.PostAsJsonAsync(
                Categories, new { name = slug, slug, parentCategoryId = team.CategoryId, isPublishable = false })
            .EnsureStatusAsync(HttpStatusCode.Created)).ReadJsonAsync();
        var hiddenId = hidden.GetProperty("categoryId").GetString()!;

        var publicList = await factory.CreateClient().GetStringAsync($"{Categories}?pageSize=100");
        Assert.DoesNotContain(hiddenId, publicList);
        Assert.DoesNotContain("isPublishable", publicList);
        await factory.CreateClient().GetAsync($"{Categories}?includeUnpublished=true")
            .EnsureStatusAsync(HttpStatusCode.Unauthorized);
        await team.Author.Client.GetAsync($"{Categories}?includeUnpublished=true")
            .EnsureStatusAsync(HttpStatusCode.Forbidden);

        await team.Admin.Client.PutAsJsonAsync(
                $"{Categories}/{team.CategoryId}",
                new { name = "x", slug = $"x-{Guid.NewGuid():N}", parentCategoryId = hiddenId, isPublishable = true })
            .EnsureStatusAsync(HttpStatusCode.BadRequest);
        await team.Admin.Client.PostAsJsonAsync(Categories, new { name = slug, slug, isPublishable = true })
            .EnsureStatusAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Invalid_or_oversized_content_is_rejected()
    {
        var team = await CreateTeamAsync();

        Task<HttpResponseMessage> CreateAsync(object content) => team.Author.Client.PostAsJsonAsync(
            "/api/v1/resources", new { moduleKey = Module, categoryId = team.CategoryId, initialVersion = content });

        var outOfOrder = System.Text.Json.JsonSerializer.SerializeToNode(Content("x"))!;
        outOfOrder["details"]!["steps"]![0]!["order"] = 2;
        await CreateAsync(outOfOrder).EnsureStatusAsync(HttpStatusCode.BadRequest);

        var clientControlledState = System.Text.Json.JsonSerializer.SerializeToNode(Content("x"))!;
        clientControlledState["status"] = "Published";
        await CreateAsync(clientControlledState).EnsureStatusAsync(HttpStatusCode.BadRequest);

        await CreateAsync(Content(new string('a', 200_000))).EnsureStatusAsync(HttpStatusCode.RequestEntityTooLarge);
    }
}
