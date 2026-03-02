using Microsoft.EntityFrameworkCore;
using pos_application.Models;

namespace pos_application.Data;

public class AppDbContext : DbContext
{
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Replace this with your actual connection string if needed
        string connectionString = "Server=localhost;Database=pos_database;User=root;Password=;";
        
        // Auto-detect MySQL version
        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Order>()
            .Property(o => o.Tax)
            .HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Order>()
            .Property(o => o.SubTotal)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.Price)
            .HasColumnType("decimal(18,2)");
        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.SubTotal)
            .HasColumnType("decimal(18,2)");
    }
}
