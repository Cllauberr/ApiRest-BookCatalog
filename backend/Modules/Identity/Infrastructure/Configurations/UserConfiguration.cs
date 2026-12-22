using api_rest.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api_rest.Modules.Identity.Infrastructure.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(user => user.Id);
        builder.Property(user => user.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Property(user => user.Login).IsRequired().HasMaxLength(50);
        builder.Property(user => user.Password).IsRequired().HasMaxLength(256);
    }
}
