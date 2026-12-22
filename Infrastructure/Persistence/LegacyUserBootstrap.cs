using api_rest.Domain.Models;
using api_rest.Persistence.Context;
using api_rest.Util;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Infrastructure.Persistence;

public sealed class LegacyUserBootstrap(
    AppDbContext context,
    IConfiguration configuration,
    IHostEnvironment environment,
    ILogger<LegacyUserBootstrap> logger)
{
    public void ValidateConfiguration() => _ = GetConfiguredUser();

    public async Task CreateIfConfiguredAsync(CancellationToken cancellationToken = default)
    {
        var credentials = GetConfiguredUser();
        if (credentials is null)
            return;

        if (await context.Users.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Legacy bootstrap skipped because users already exist.");
            return;
        }

        var (login, password) = credentials.Value;
        context.Users.Add(new User { Login = login, Password = PasswordHasher.HashPassword(password) });
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Created the configured development user in an empty legacy database.");
    }

    private (string Login, string Password)? GetConfiguredUser()
    {
        if (!configuration.GetValue<bool>("LegacyBootstrap:Enabled"))
            return null;

        if (!environment.IsDevelopment())
            throw new InvalidOperationException("Legacy user bootstrap is available only in Development.");

        var login = configuration["LegacyBootstrap:Login"];
        var password = configuration["LegacyBootstrap:Password"];
        if (string.IsNullOrWhiteSpace(login) || login.Length > 20 ||
            string.IsNullOrWhiteSpace(password) || password.Length < 12 || password.Length > 100)
            throw new InvalidOperationException("LegacyBootstrap requires a login of up to 20 characters and a password of 12 to 100 characters.");
        return (login, password);
    }
}
