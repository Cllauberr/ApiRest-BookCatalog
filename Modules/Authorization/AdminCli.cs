using api_rest.Modules.Identity.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Authorization;

/// <summary>
/// Comandos administrativos, executados por quem tem acesso ao servidor:
/// <c>dotnet run -- admin grant-role|revoke-role|grant-permission|reset-mfa ...</c>
/// </summary>
public static class AdminCli
{
    private const string Usage = """
        admin grant-role <email> <role> <module|global> <justification>
        admin revoke-role <email> <role> <module|global> <justification>
        admin grant-permission <email> <permission> <module> <justification>
        admin reset-mfa <email> <justification>
        """;

    public static async Task<bool> TryRunAsync(IServiceProvider services, string[] args)
    {
        if (args is not ["admin", .. var command])
        {
            return false;
        }

        await using var scope = services.CreateAsyncScope();
        var grants = scope.ServiceProvider.GetRequiredService<GrantService>();
        try
        {
            switch (command)
            {
                case ["grant-role", var email, var role, var module, var reason]:
                    await grants.GrantRoleAsync(email, role, Module(module), reason);
                    break;
                case ["revoke-role", var email, var role, var module, var reason]:
                    await grants.RevokeRoleAsync(email, role, Module(module), reason);
                    break;
                case ["grant-permission", var email, var permission, var module, var reason]:
                    await grants.GrantPermissionAsync(email, permission, module, reason);
                    break;
                case ["reset-mfa", var email, var reason]:
                    await ResetMfaAsync(scope.ServiceProvider, email, reason);
                    break;
                default:
                    Console.Error.WriteLine(Usage);
                    Environment.ExitCode = 2;
                    return true;
            }

            Console.WriteLine("Done.");
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            Console.Error.WriteLine(exception.Message);
            Environment.ExitCode = 1;
        }

        return true;
    }

    private static string? Module(string value) => value == "global" ? null : value;

    private static async Task ResetMfaAsync(IServiceProvider services, string email, string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        var users = services.GetRequiredService<UserManager<AppUser>>();
        var context = services.GetRequiredService<TestalumeDbContext>();
        var user = await users.FindByEmailAsync(email)
            ?? throw new ArgumentException("No account uses this e-mail.");

        await users.SetTwoFactorEnabledAsync(user, false);
        await users.ResetAuthenticatorKeyAsync(user);
        context.AdministrativeAuditEvents.Add(new Domain.AdministrativeAuditEvent
        {
            Actor = $"cli:{Environment.UserName}",
            Action = "mfa.reset",
            TargetUserId = user.Id,
            Details = reason,
            CreatedAt = DateTimeOffset.UtcNow
        });
        await context.SaveChangesAsync();
        await context.AuthSessions
            .Where(s => s.UserId == user.Id && s.RevokedAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.RevokedAt, DateTimeOffset.UtcNow));
    }
}
