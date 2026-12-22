using api_rest.Modules.Authorization.Domain;
using api_rest.Modules.Identity.Domain;
using api_rest.Modules.Library.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Testalume.Persistence
{
    public class TestalumeDbContext(DbContextOptions<TestalumeDbContext> options)
        : IdentityUserContext<AppUser, Guid>(options)
    {
        public DbSet<AuthSession> AuthSessions => Set<AuthSession>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<MfaChallenge> MfaChallenges => Set<MfaChallenge>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<ScopedRoleAssignment> ScopedRoleAssignments => Set<ScopedRoleAssignment>();
        public DbSet<ScopedPermissionAssignment> ScopedPermissionAssignments => Set<ScopedPermissionAssignment>();
        public DbSet<AdministrativeAuditEvent> AdministrativeAuditEvents => Set<AdministrativeAuditEvent>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<CatalogResource> Resources => Set<CatalogResource>();
        public DbSet<ResourceVersion> ResourceVersions => Set<ResourceVersion>();
        public DbSet<VersionContributor> VersionContributors => Set<VersionContributor>();
        public DbSet<Submission> Submissions => Set<Submission>();
        public DbSet<ReviewEvent> ReviewEvents => Set<ReviewEvent>();
        public DbSet<AvailabilityEvent> AvailabilityEvents => Set<AvailabilityEvent>();
        public DbSet<Appeal> Appeals => Set<Appeal>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(TestalumeDbContext).Assembly);
        }
    }
}
