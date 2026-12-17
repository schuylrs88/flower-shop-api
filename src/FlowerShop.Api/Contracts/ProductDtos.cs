namespace FlowerShop.Api.Contracts;

public record ProductResponse(int Id, string Name, string Category, decimal Price,
    int StockQty, int? MinStock, DateOnly? ExpiryDate);

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "flower";
    public decimal Price { get; set; }
    public int StockQty { get; set; }
    public int? MinStock { get; set; }
    public DateOnly? ExpiryDate { get; set; }
}

public class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "flower";
    public decimal Price { get; set; }
    public int StockQty { get; set; }
    public int? MinStock { get; set; }
    public DateOnly? ExpiryDate { get; set; }
}