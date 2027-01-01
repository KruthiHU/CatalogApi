using System;

namespace CatalogApi.Models;

public record Product(int Id, string Name, string Sku, decimal Price, string Slug, bool IsAvailable);