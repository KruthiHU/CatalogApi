using System;
using CatalogApi.Data;
using CatalogApi.Models;
using Microsoft.EntityFrameworkCore;
namespace CatalogApi.Services;

public class EFProductService(CatalogDbContext db) : IProductService
{
     public async Task<IReadOnlyList<Product>> GetAllAsync() =>
        await db.Products.AsNoTracking().ToListAsync();

    public Task<Product?> GetByIdAsync(int id) =>
        db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
}
