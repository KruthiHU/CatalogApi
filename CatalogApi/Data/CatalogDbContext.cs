using System;
using CatalogApi.Models;
using Microsoft.EntityFrameworkCore;   

namespace CatalogApi.Data;

public class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var product = modelBuilder.Entity<Product>();
        product.Property(p => p.Price).HasPrecision(18, 2);
        product.HasIndex(p => p.Sku).IsUnique();
        product.HasData(
            new Product { Id = 1, Name = "Wireless Mouse", Sku = "WM-001", Price = 799m, Slug = "wireless-mouse", IsAvailable = true },
            new Product { Id = 2, Name = "Mechanical Keyboard", Sku = "KB-002", Price = 3499m, Slug = "mechanical-keyboard" });
    }
}
