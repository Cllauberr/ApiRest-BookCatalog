using System.Security.Cryptography;
using System.Text;
using api_rest.Modules.Identity.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace api_rest.Modules.Identity;

/// <summary>Cifra a chave TOTP e guarda apenas o hash dos códigos de recuperação.</summary>
public sealed class ProtectedUserStore(TestalumeDbContext context, IDataProtectionProvider protection, IdentityErrorDescriber errors)
    : UserOnlyStore<AppUser, TestalumeDbContext, Guid>(context, errors)
{
    private const string HashPrefix = "h:";
    private readonly IDataProtector _protector = protection.CreateProtector("Testalume.Identity.AuthenticatorKey");

    public override Task SetAuthenticatorKeyAsync(AppUser user, string key, CancellationToken cancellationToken) =>
        base.SetAuthenticatorKeyAsync(user, _protector.Protect(key), cancellationToken);

    public override async Task<string?> GetAuthenticatorKeyAsync(AppUser user, CancellationToken cancellationToken)
    {
        var value = await base.GetAuthenticatorKeyAsync(user, cancellationToken);
        return value is null ? null : _protector.Unprotect(value);
    }

    // A base chama este método com os códigos restantes (já com hash) após cada uso.
    public override Task ReplaceCodesAsync(AppUser user, IEnumerable<string> recoveryCodes, CancellationToken cancellationToken) =>
        base.ReplaceCodesAsync(
            user,
            recoveryCodes.Select(code => code.StartsWith(HashPrefix, StringComparison.Ordinal) ? code : Hash(code)).ToList(),
            cancellationToken);

    public override Task<bool> RedeemCodeAsync(AppUser user, string code, CancellationToken cancellationToken) =>
        base.RedeemCodeAsync(user, Hash(code), cancellationToken);

    private static string Hash(string code) =>
        HashPrefix + Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
}
