using System;
using System.Collections.Generic;
using CatalogApi.Models;

namespace CatalogApi.Services;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
}
