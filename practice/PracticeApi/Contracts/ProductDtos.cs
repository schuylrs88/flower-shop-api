using System.ComponentModel.DataAnnotations;

namespace PracticeApi.Contracts;

public record Product(int Id, string Name, decimal Price, int Stock);

public class CreateProductRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}

public class UpdateProductRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}

public record BuyProductRequest(int Quantity);

public record ProductStats(int TotalCount, int TotalStock, decimal AvgPrice, decimal MaxPrice);