namespace api_rest.Modules.Identity;

public interface IAccountEmailSender
{
    Task SendEmailConfirmationAsync(string email, string token, CancellationToken cancellationToken);

    Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken);
}

/// <summary>Entrega simulada para desenvolvimento: grava a mensagem em um arquivo local ignorado pelo Git.</summary>
public sealed class FileAccountEmailSender(IHostEnvironment environment, IConfiguration configuration) : IAccountEmailSender
{
    public Task SendEmailConfirmationAsync(string email, string token, CancellationToken cancellationToken) =>
        WriteAsync("email-confirmation", "confirm", email, token, cancellationToken);

    public Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken) =>
        WriteAsync("password-reset", "reset", email, token, cancellationToken);

    private async Task WriteAsync(string kind, string page, string email, string token, CancellationToken cancellationToken)
    {
        var directory = configuration["Testalume:DevelopmentEmailDirectory"]
            ?? Path.Combine(environment.ContentRootPath, ".local", "emails");
        Directory.CreateDirectory(directory);
        var file = Path.Combine(directory, $"{DateTime.UtcNow:yyyyMMddHHmmssfff}-{kind}-{Guid.NewGuid():N}.txt");
        var web = configuration["Web:BaseUrl"] ?? "http://localhost:3000";
        await File.WriteAllTextAsync(
            file, $"to: {email}\ntoken: {token}\nlink: {web}/{page}?token={token}\n", cancellationToken);
    }
}
