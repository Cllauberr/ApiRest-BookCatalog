using api_rest.Domain.Models;
using api_rest.Domain.Helpers;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Persistence.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Author> Authors { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().ToTable("Categories");
            builder.Entity<Category>().HasKey(p => p.Id);
            builder.Entity<Category>().Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Entity<Category>().Property(p => p.Name).IsRequired().HasMaxLength(30);
            builder.Entity<Category>().HasMany(p => p.Products).WithOne(p => p.Category).HasForeignKey(p => p.CategoryId);

            builder.Entity<Category>().HasData
            (
                new Category { Id = 100, Name = "Livros" }
            );

            builder.Entity<Author>().ToTable("Authors");
            builder.Entity<Author>().HasKey(a => a.Id);
            builder.Entity<Author>().Property(a => a.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Entity<Author>().Property(a => a.Name).IsRequired().HasMaxLength(100);
            builder.Entity<Author>().Property(a => a.Email).IsRequired().HasMaxLength(200);
            builder.Entity<Author>().Property(a => a.Biography).HasMaxLength(1000);
            builder.Entity<Author>().Property(a => a.BirthDate).IsRequired();
            builder.Entity<Author>().Property(a => a.IsActive).IsRequired();
            builder.Entity<Author>().HasMany(a => a.Products)
                .WithOne(p => p.Author)
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Product>().ToTable("Products");
            builder.Entity<Product>().HasKey(p => p.Id);
            builder.Entity<Product>().Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Entity<Product>().Property(p => p.Name).IsRequired().HasMaxLength(50);
            builder.Entity<Product>().Property(p => p.QuantityInPackage).IsRequired();
            builder.Entity<Product>().Property(p => p.UnitOfBook).IsRequired();

            builder.Entity<Product>().HasData
            (
                new Product
                {
                    Id = 100,
                    Name = "Senhor dos aneis",
                    QuantityInPackage = 4,
                    UnitOfBook = EUnitOfBook.romance,
                    CategoryId = 100,
                },

                new Product
                {
                    Id = 101,
                    Name = "Harry Potter",
                    QuantityInPackage = 5,
                    UnitOfBook = EUnitOfBook.fantasia,
                    CategoryId = 100,
                }
            );

            builder.Entity<User>().ToTable("Users");
            builder.Entity<User>().HasKey(p => p.Id);
            builder.Entity<User>().Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Entity<User>().Property(p => p.Login).IsRequired().HasMaxLength(50);
            builder.Entity<User>().Property(p => p.Password).IsRequired().HasMaxLength(256);
        }
    }
}
