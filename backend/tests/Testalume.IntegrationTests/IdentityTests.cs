using System.Net;
using System.Net.Http.Json;
using api_rest.Modules.Authorization.Domain;
using api_rest.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Testalume.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class IdentityTests(ApiFactory factory)
{
    private const string Sessions = "/api/v1/identity/sessions";
    private const string Me = "/api/v1/identity/me";

    [Fact]
    public async Task Verified_account_becomes_member_and_can_end_its_session()
    {
        var user = await factory.CreateUserAsync();

        var me = await (await user.Client.GetAsync(Me).EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync();
        Assert.Equal(user.Email, me.GetProperty("email").GetString());
        Assert.Equal("Member", Assert.Single(me.GetProperty("roles").EnumerateArray()).GetProperty("role").GetString());

        await user.Client.DeleteAsync($"{Sessions}/current").EnsureStatusAsync(HttpStatusCode.NoContent);
        await user.Client.GetAsync(Me).EnsureStatusAsync(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Registration_and_reset_do_not_reveal_whether_an_account_exists()
    {
        var existing = await factory.CreateUserAsync();
        var client = factory.CreateClient();
        factory.Emails.Forget(existing.Email);

        await client.PostAsJsonAsync("/api/v1/identity/registrations", new { email = existing.Email })
            .EnsureStatusAsync(HttpStatusCode.Accepted);
        Assert.False(factory.Emails.HasMessage(existing.Email));

        var unknown = TestAccounts.NewEmail();
        await client.PostAsJsonAsync("/api/v1/identity/password-resets", new { email = unknown })
            .EnsureStatusAsync(HttpStatusCode.Accepted);
        Assert.False(factory.Emails.HasMessage(unknown));
    }

    [Fact]
    public async Task Login_failures_look_the_same_and_five_attempts_lock_the_account()
    {
        var user = await factory.CreateUserAsync();
        var client = factory.CreateClient();

        var unknown = await client.PostAsJsonAsync(Sessions, new { email = TestAccounts.NewEmail(), password = "wrong-password-value" });
        var wrong = await client.PostAsJsonAsync(Sessions, new { email = user.Email, password = "wrong-password-value" });
        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        var unknownProblem = await unknown.ReadJsonAsync();
        var wrongProblem = await wrong.ReadJsonAsync();
        Assert.Equal(unknownProblem.GetProperty("title").GetString(), wrongProblem.GetProperty("title").GetString());

        for (var attempt = 0; attempt < 4; attempt++)
        {
            await client.PostAsJsonAsync(Sessions, new { email = user.Email, password = "wrong-password-value" })
                .EnsureStatusAsync(HttpStatusCode.Unauthorized);
        }

        await client.PostAsJsonAsync(Sessions, new { email = user.Email, password = user.Password })
            .EnsureStatusAsync(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Refresh_rotates_and_reuse_revokes_the_whole_session()
    {
        var user = await factory.CreateUserAsync();
        var client = factory.CreateClient();
        const string refresh = $"{Sessions}/current/refresh";

        var rotated = await (await client.PostAsJsonAsync(refresh, new { refreshToken = user.RefreshToken })
            .EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync();
        var newClient = factory.ClientFor(rotated.GetProperty("accessToken").GetString()!);
        await newClient.GetAsync(Me).EnsureStatusAsync(HttpStatusCode.OK);

        await client.PostAsJsonAsync(refresh, new { refreshToken = user.RefreshToken })
            .EnsureStatusAsync(HttpStatusCode.Unauthorized);

        await newClient.GetAsync(Me).EnsureStatusAsync(HttpStatusCode.Unauthorized);
        await client.PostAsJsonAsync(refresh, new { refreshToken = rotated.GetProperty("refreshToken").GetString() })
            .EnsureStatusAsync(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Password_reset_token_works_once_and_ends_open_sessions()
    {
        var user = await factory.CreateUserAsync();
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/v1/identity/password-resets", new { email = user.Email })
            .EnsureStatusAsync(HttpStatusCode.Accepted);
        var reset = new { token = factory.Emails.LastToken(user.Email), newPassword = "a-brand-new-passphrase" };
        const string confirmations = "/api/v1/identity/password-resets/confirmations";

        await client.PostAsJsonAsync(confirmations, reset).EnsureStatusAsync(HttpStatusCode.NoContent);
        await client.PostAsJsonAsync(confirmations, reset).EnsureStatusAsync(HttpStatusCode.BadRequest);

        await user.Client.GetAsync(Me).EnsureStatusAsync(HttpStatusCode.Unauthorized);
        await factory.LoginAsync(user.Email, "a-brand-new-passphrase");
    }

    [Fact]
    public async Task Confirmation_token_cannot_be_replayed_to_change_the_password()
    {
        var email = TestAccounts.NewEmail();
        await factory.RegisterAsync(email);

        await factory.CreateClient().PostAsJsonAsync(
                "/api/v1/identity/email-verifications/confirmations",
                new { token = factory.Emails.LastToken(email), password = "attacker-chosen-passphrase" })
            .EnsureStatusAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Invalid_payloads_are_rejected_with_json_field_names()
    {
        var client = factory.CreateClient();

        var missing = await client.PostAsJsonAsync("/api/v1/identity/registrations", new { email = "not-an-email" })
            .EnsureStatusAsync(HttpStatusCode.BadRequest);
        Assert.True((await missing.ReadJsonAsync()).GetProperty("errors").TryGetProperty("email", out _));

        await client.PostAsJsonAsync("/api/v1/identity/registrations", new { email = TestAccounts.NewEmail(), role = "PlatformAdmin" })
            .EnsureStatusAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Administrator_needs_totp_and_codes_cannot_be_reused()
    {
        var admin = await factory.CreateUserAsync((Roles.PlatformAdmin, null));

        var enrollment = await (await admin.Client.PostAsync("/api/v1/identity/me/mfa/totp", null)
            .EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync();
        var key = enrollment.GetProperty("sharedKey").GetString()!;
        var code = TestAccounts.Totp(key);
        var recovery = (await (await admin.Client.PostAsJsonAsync("/api/v1/identity/me/mfa/totp/confirmations", new { code })
                .EnsureStatusAsync(HttpStatusCode.OK)).ReadJsonAsync())
            .GetProperty("recoveryCodes")[0].GetString()!;

        async Task<string> ChallengeAsync()
        {
            var challenge = await factory.LoginAsync(admin.Email);
            Assert.Equal("mfaRequired", challenge.GetProperty("status").GetString());
            return challenge.GetProperty("challengeToken").GetString()!;
        }

        var client = factory.CreateClient();
        // O código usado na ativação não vale de novo.
        await client.PostAsJsonAsync($"{Sessions}/mfa", new { challengeToken = await ChallengeAsync(), code, method = "totp" })
            .EnsureStatusAsync(HttpStatusCode.Unauthorized);

        var token = await ChallengeAsync();
        var login = new { challengeToken = token, code = recovery, method = "recoveryCode" };
        await client.PostAsJsonAsync($"{Sessions}/mfa", login).EnsureStatusAsync(HttpStatusCode.OK);
        await client.PostAsJsonAsync($"{Sessions}/mfa", login).EnsureStatusAsync(HttpStatusCode.Unauthorized);
        await client.PostAsJsonAsync($"{Sessions}/mfa", new { challengeToken = await ChallengeAsync(), code = recovery, method = "recoveryCode" })
            .EnsureStatusAsync(HttpStatusCode.Unauthorized);

        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var stored = await context.UserTokens.Select(t => t.Value!).ToListAsync();
        Assert.DoesNotContain(stored, value => value.Contains(key) || value.Contains(recovery));
    }

    [Fact]
    public async Task Audit_records_cannot_be_changed()
    {
        await factory.CreateUserAsync((Roles.PlatformAdmin, null));
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await Assert.ThrowsAnyAsync<Exception>(() => context.AdministrativeAuditEvents.ExecuteDeleteAsync());
    }
}

public sealed class RateLimitedApiFactory : ApiFactory
{
    protected override int IdentityRequestsPerMinute => 2;

    public override Task InitializeAsync() => Task.CompletedTask;
}

[Collection(ApiCollection.Name)]
public sealed class RateLimitTests
{
    [Fact]
    public async Task Identity_endpoints_answer_429_with_retry_after()
    {
        await using var factory = new RateLimitedApiFactory();
        var client = factory.CreateClient();
        var request = new { email = "nobody@example.test", password = "wrong-password-value" };

        HttpResponseMessage response = null!;
        for (var attempt = 0; attempt < 3; attempt++)
        {
            response = await client.PostAsJsonAsync("/api/v1/identity/sessions", request);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.NotNull(response.Headers.RetryAfter);
        Assert.Equal("rate_limited", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }
}
