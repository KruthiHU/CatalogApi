namespace CatalogApi.Models;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Sku { get; set; }
    public decimal Price { get; set; }
    public required string Slug { get; set; }
    public bool IsAvailable { get; set; }
}