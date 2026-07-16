using DeliveryApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(o => o.OrderNumber).HasMaxLength(32);
            entity.HasIndex(o => o.OrderNumber).IsUnique();
            entity.Property(o => o.SenderCity).HasMaxLength(200);
            entity.Property(o => o.SenderAddress).HasMaxLength(500);
            entity.Property(o => o.RecipientCity).HasMaxLength(200);
            entity.Property(o => o.RecipientAddress).HasMaxLength(500);
        });
    }
}
