using Microsoft.EntityFrameworkCore;
using Paltrack.Core.Entities;

namespace Paltrack.Infrastructure.Data;

public class PaltrackDbContext : DbContext
{
    public PaltrackDbContext(DbContextOptions<PaltrackDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<GridItem> GridItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User entity configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<GridItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Supplier).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
        });

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Email = "admin@paltrack.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin2025!"),
                FirstName = "Sandisiwe",
                LastName = "Vutula",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            }
        );

        var gridItems = new List<GridItem>();
        var categories = new[] { "Electronics", "Clothing", "Books", "Home & Garden", "Sports" };
        var suppliers = new[] { "Supplier A", "Supplier B", "Supplier C", "Supplier D", "Supplier E" };
        var statuses = new[] { "Active", "Inactive", "Pending", "Discontinued" };
        var random = new Random(42); 

        for (int i = 1; i <= 50; i++)
        {
            gridItems.Add(new GridItem
            {
                Id = i,
                Name = $"Product {i}",
                Category = categories[random.Next(categories.Length)],
                Price = Math.Round((decimal)(random.NextDouble() * 1000 + 10), 2),
                Quantity = random.Next(1, 1000),
                Description = $"Description for Product {i}",
                Supplier = suppliers[random.Next(suppliers.Length)],
                Status = statuses[random.Next(statuses.Length)],
                CreatedDate = DateTime.UtcNow.AddDays(-random.Next(365)),
                IsActive = random.Next(2) == 1
            });
        }

        modelBuilder.Entity<GridItem>().HasData(gridItems);
    }
}

