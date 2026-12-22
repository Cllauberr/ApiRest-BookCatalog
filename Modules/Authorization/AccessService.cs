using api_rest.Modules.Authorization.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Authorization;

/// <summary>Usuário autenticado que executa uma operação.</summary>
public sealed record Actor(Guid Id, bool MfaSatisfied);

/// <summary>Módulos em que um usuário pode exercer uma permissão.</summary>
public sealed record ModuleScope(bool Global, IReadOnlyList<string> Modules)
{
    public static readonly ModuleScope None = new(false, []);

    public bool Any => Global || Modules.Count > 0;

    public bool Allows(string moduleKey) => Global || Modules.Contains(moduleKey);
}

public interface IAccessService
{
    Task<ModuleScope> ScopeAsync(Actor actor, string permission, CancellationToken cancellationToken);
}

/// <summary>Consulta a fonte canônica a cada operação; não há cache de concessões.</summary>
public sealed class AccessService(TestalumeDbContext context) : IAccessService
{
    public async Task<ModuleScope> ScopeAsync(Actor actor, string permission, CancellationToken cancellationToken)
    {
        var (userId, mfaSatisfied) = actor;
        var assignments = context.ScopedRoleAssignments
            .AsNoTracking()
            .Where(assignment => assignment.UserId == userId && assignment.RevokedAt == null);

        // Administradores sem o segundo fator não exercem nenhuma permissão.
        if (!mfaSatisfied
            && await assignments.AnyAsync(a => Roles.Administrative.Contains(a.Role), cancellationToken))
        {
            return ModuleScope.None;
        }

        var fromRoles = await assignments
            .Where(a => context.RolePermissions.Any(rp => rp.Role == a.Role && rp.Permission == permission))
            .Select(a => a.ModuleKey)
            .ToListAsync(cancellationToken);
        var fromGrants = await context.ScopedPermissionAssignments
            .AsNoTracking()
            .Where(a => a.UserId == userId && a.RevokedAt == null && a.Permission == permission)
            .Select(a => (string?)a.ModuleKey)
            .ToListAsync(cancellationToken);

        var modules = fromRoles.Concat(fromGrants).ToList();
        return new ModuleScope(modules.Contains(null), modules.OfType<string>().Distinct().ToList());
    }
}
