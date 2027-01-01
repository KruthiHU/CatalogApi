using System;
using CatalogApi.Models;
namespace CatalogApi.Services;

public interface IProductService
{
    IReadOnlyList<Product> GetAll();
    Product? GetById(int id);
}
