using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using api_rest.Modules.Authorization;
using api_rest.Modules.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Testalume.IntegrationTests;

internal sealed record TestUser(string Email, string Password, HttpClient Client, string RefreshToken);

internal static class TestAccounts
{
    public const string Password = "integration-test-passphrase";

    public static async Task<JsonElement> ReadJsonAsync(this HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>();

    public static async Task<HttpResponseMessage> EnsureStatusAsync(this Task<HttpResponseMessage> pending, HttpStatusCode expected)
    {
        var response = await pending;
        if (response.StatusCode != expected)
        {
            throw new Xunit.Sdk.XunitException(
                $"Expected {(int)expected}, got {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        }

        return response;
    }

    public static string NewEmail() => $"{Guid.NewGuid():N}@example.test";

    public static async Task RegisterAsync(this ApiFactory factory, string email, string password = Password)
    {
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/v1/identity/registrations", new { email })
            .EnsureStatusAsync(HttpStatusCode.Accepted);
        await client.PostAsJsonAsync(
                "/api/v1/identity/email-verifications/confirmations",
                new { token = factory.Emails.LastToken(email), password })
            .EnsureStatusAsync(HttpStatusCode.NoContent);
    }

    public static async Task<JsonElement> LoginAsync(this ApiFactory factory, string email, string password = Password)
    {
        var response = await factory.CreateClient()
            .PostAsJsonAsync("/api/v1/identity/sessions", new { email, password })
            .EnsureStatusAsync(HttpStatusCode.OK);
        return await response.ReadJsonAsync();
    }

    public static HttpClient ClientFor(this ApiFactory factory, string accessToken)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }

    /// <summary>Cria uma conta verificada, aplica concessões e devolve um cliente autenticado.</summary>
    public static async Task<TestUser> CreateUserAsync(this ApiFactory factory, params (string Role, string? Module)[] roles)
    {
        var email = NewEmail();
        await factory.RegisterAsync(email);
        foreach (var (role, module) in roles)
        {
            await factory.GrantAsync(grants => grants.GrantRoleAsync(email, role, module, "integration test"));
        }

        var session = await factory.LoginAsync(email);
        return new TestUser(
            email,
            Password,
            factory.ClientFor(session.GetProperty("accessToken").GetString()!),
            session.GetProperty("refreshToken").GetString()!);
    }

    public static async Task GrantAsync(this ApiFactory factory, Func<GrantService, Task> action)
    {
        using var scope = factory.Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<GrantService>());
    }

    /// <summary>Calcula o código TOTP (RFC 6238) a partir da chave em base32.</summary>
    public static string Totp(string base32Key, int stepOffset = 0)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var bits = string.Concat(base32Key.Select(c => Convert.ToString(alphabet.IndexOf(c), 2).PadLeft(5, '0')));
        var key = Enumerable.Range(0, bits.Length / 8).Select(i => Convert.ToByte(bits.Substring(i * 8, 8), 2)).ToArray();
        var counter = BitConverter.GetBytes(DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30 + stepOffset);
        Array.Reverse(counter);
        var hash = HMACSHA1.HashData(key, counter);
        var offset = hash[^1] & 0x0F;
        var value = (hash[offset] & 0x7F) << 24 | hash[offset + 1] << 16 | hash[offset + 2] << 8 | hash[offset + 3];
        return (value % 1_000_000).ToString("D6");
    }
}

public sealed class RecordingEmailSender : IAccountEmailSender
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> _tokens = new();

    public Task SendEmailConfirmationAsync(string email, string token, CancellationToken cancellationToken) => Record(email, token);

    public Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken) => Record(email, token);

    public string LastToken(string email) => _tokens[email];

    public bool HasMessage(string email) => _tokens.ContainsKey(email);

    public void Forget(string email) => _tokens.TryRemove(email, out _);

    private Task Record(string email, string token)
    {
        _tokens[email] = token;
        return Task.CompletedTask;
    }
}
