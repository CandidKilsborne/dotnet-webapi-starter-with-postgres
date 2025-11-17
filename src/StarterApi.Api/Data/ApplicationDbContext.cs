using Microsoft.EntityFrameworkCore;
using StarterApi.Api.Models;

namespace StarterApi.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed some initial data
        modelBuilder.Entity<Item>().HasData(
            new Item { Id = 1, Name = "Sample Item 1", Description = "This is a sample item", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Item { Id = 2, Name = "Sample Item 2", Description = "Another sample item", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Item { Id = 3, Name = "Sample Item 3", Description = "Yet another sample item", IsActive = false, CreatedAt = DateTime.UtcNow }
        );
    }
}
