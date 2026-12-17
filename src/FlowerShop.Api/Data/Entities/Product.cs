namespace FlowerShop.Api.Data.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // flower, packaging, other
    public decimal Price { get; set; }
    public int StockQty { get; set; }
    public int? MinStock { get; set; }
    public DateOnly? ExpiryDate { get; set; }
}