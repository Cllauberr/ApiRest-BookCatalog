using api_rest.Modules.Authorization.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Authorization;

/// <summary>Concessões administrativas feitas fora da API pública, sempre auditadas.</summary>
public sealed class GrantService(TestalumeDbContext context, TimeProvider time)
{
    public async Task GrantRoleAsync(
        string email, string role, string? moduleKey, string justification, CancellationToken cancellationToken = default)
    {
        Validate(justification);
        if (role == Roles.Member || !Roles.All.Contains(role))
        {
            throw new ArgumentException($"Unknown or automatic role: {role}.");
        }

        if (role == Roles.PlatformAdmin ? moduleKey is not null : !ModuleKeys.IsKnown(moduleKey))
        {
            throw new ArgumentException("PlatformAdmin is global; other roles require a known module.");
        }

        var userId = await FindUserAsync(email, cancellationToken);
        if (await context.ScopedRoleAssignments.AnyAsync(
            a => a.UserId == userId && a.Role == role && a.ModuleKey == moduleKey && a.RevokedAt == null,
            cancellationToken))
        {
            return;
        }

        context.ScopedRoleAssignments.Add(new ScopedRoleAssignment
        {
            UserId = userId,
            Role = role,
            ModuleKey = moduleKey,
            GrantedAt = time.GetUtcNow(),
            Justification = justification
        });
        await AuditAsync("role.grant", userId, $"{role} {moduleKey ?? "global"}: {justification}", cancellationToken);
    }

    public async Task RevokeRoleAsync(
        string email, string role, string? moduleKey, string justification, CancellationToken cancellationToken = default)
    {
        Validate(justification);
        var userId = await FindUserAsync(email, cancellationToken);
        var assignments = await context.ScopedRoleAssignments
            .Where(a => a.UserId == userId && a.Role == role && a.ModuleKey == moduleKey && a.RevokedAt == null)
            .ToListAsync(cancellationToken);
        if (assignments.Count == 0)
        {
            return;
        }

        if (role == Roles.PlatformAdmin && !await context.ScopedRoleAssignments.AnyAsync(
            a => a.Role == Roles.PlatformAdmin && a.UserId != userId && a.RevokedAt == null, cancellationToken))
        {
            throw new InvalidOperationException("The last active PlatformAdmin cannot be removed.");
        }

        assignments.ForEach(a => a.RevokedAt = time.GetUtcNow());
        await AuditAsync("role.revoke", userId, $"{role} {moduleKey ?? "global"}: {justification}", cancellationToken);
    }

    public async Task GrantPermissionAsync(
        string email, string permission, string moduleKey, string justification, CancellationToken cancellationToken = default)
    {
        Validate(justification);
        if (!Permissions.IndividuallyGrantable.Contains(permission) || !ModuleKeys.IsKnown(moduleKey))
        {
            throw new ArgumentException("Only review and appeal permissions can be granted, within a known module.");
        }

        var userId = await FindUserAsync(email, cancellationToken);
        context.ScopedPermissionAssignments.Add(new ScopedPermissionAssignment
        {
            UserId = userId,
            Permission = permission,
            ModuleKey = moduleKey,
            GrantedAt = time.GetUtcNow(),
            Justification = justification
        });
        await AuditAsync("permission.grant", userId, $"{permission} {moduleKey}: {justification}", cancellationToken);
    }

    private static void Validate(string justification) => ArgumentException.ThrowIfNullOrWhiteSpace(justification);

    private async Task<Guid> FindUserAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = email.ToUpperInvariant();
        return await context.Users
            .Where(u => u.NormalizedEmail == normalized && u.EmailConfirmed)
            .Select(u => (Guid?)u.Id)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new ArgumentException("No verified account uses this e-mail.");
    }

    private async Task AuditAsync(string action, Guid userId, string details, CancellationToken cancellationToken)
    {
        context.AdministrativeAuditEvents.Add(new AdministrativeAuditEvent
        {
            Actor = $"cli:{Environment.UserName}",
            Action = action,
            TargetUserId = userId,
            Details = details,
            CreatedAt = time.GetUtcNow()
        });
        await context.SaveChangesAsync(cancellationToken);
    }
}
