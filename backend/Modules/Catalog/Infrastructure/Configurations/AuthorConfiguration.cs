using api_rest.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api_rest.Modules.Catalog.Infrastructure.Configurations;

public sealed class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.ToTable("Authors");
        builder.HasKey(author => author.Id);
        builder.Property(author => author.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Property(author => author.Name).IsRequired().HasMaxLength(100);
        builder.Property(author => author.Email).IsRequired().HasMaxLength(200);
        builder.Property(author => author.Biography).HasMaxLength(1000);
        builder.Property(author => author.BirthDate).IsRequired();
        builder.Property(author => author.IsActive).IsRequired();
        builder.HasMany(author => author.Products)
            .WithOne(product => product.Author)
            .HasForeignKey(product => product.AuthorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
