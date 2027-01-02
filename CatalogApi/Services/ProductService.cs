using System;
using CatalogApi.Models;
namespace CatalogApi.Services;

public class InMemoryProductService
{
 private readonly List<Product> _products =
    [
        new(1, "Wireless Mouse", "WM-001", 799m, "wireless-mouse", true),
        new(2, "Mechanical Keyboard", "KB-002", 3499m, "mechanical-keyboard", false)
    ];

    public IReadOnlyList<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);
}
