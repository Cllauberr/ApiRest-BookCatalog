using api_rest.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api_rest.Modules.Catalog.Infrastructure.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(product => product.Id);
        builder.Property(product => product.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Property(product => product.Name).IsRequired().HasMaxLength(50);
        builder.Property(product => product.QuantityInPackage).IsRequired();
        builder.Property(product => product.UnitOfBook).IsRequired();
    }
}
