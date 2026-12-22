using api_rest.Modules.Catalog.Domain;
using api_rest.Modules.Identity.Domain;
using api_rest.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Testalume.UnitTests;

public sealed class AppDbContextModelTests
{
    [Fact]
    public void Model_applies_module_table_names_and_property_constraints()
    {
        using var context = CreateContext();
        var model = context.Model;

        var category = GetEntityType(model, typeof(Category));
        var product = GetEntityType(model, typeof(Product));
        var author = GetEntityType(model, typeof(Author));
        var user = GetEntityType(model, typeof(User));

        Assert.Equal("Categories", category.GetTableName());
        Assert.Equal(30, category.FindProperty(nameof(Category.Name))?.GetMaxLength());

        Assert.Equal("Products", product.GetTableName());
        Assert.Equal(50, product.FindProperty(nameof(Product.Name))?.GetMaxLength());

        Assert.Equal("Authors", author.GetTableName());
        Assert.Equal(100, author.FindProperty(nameof(Author.Name))?.GetMaxLength());
        Assert.Equal(200, author.FindProperty(nameof(Author.Email))?.GetMaxLength());
        Assert.Equal(1000, author.FindProperty(nameof(Author.Biography))?.GetMaxLength());

        Assert.Equal("Users", user.GetTableName());
        Assert.Equal(50, user.FindProperty(nameof(User.Login))?.GetMaxLength());
        Assert.Equal(256, user.FindProperty(nameof(User.Password))?.GetMaxLength());
    }

    [Fact]
    public void Product_author_relationship_uses_nullable_foreign_key_and_set_null_delete_behavior()
    {
        using var context = CreateContext();
        var product = GetEntityType(context.Model, typeof(Product));
        var authorRelationship = Assert.Single(
            product.GetForeignKeys(),
            foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Author));

        Assert.Equal(DeleteBehavior.SetNull, authorRelationship.DeleteBehavior);
        Assert.True(authorRelationship.Properties.Single().IsNullable);
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=unit-tests;Username=unit-tests;Password=not-used")
            .Options;

        return new AppDbContext(options);
    }

    private static IEntityType GetEntityType(IModel model, Type entityType) =>
        model.FindEntityType(entityType)
        ?? throw new InvalidOperationException($"Entity type {entityType.Name} was not found.");
}
