namespace FlowerShop.Api.Contracts;

public record BouquetResponse(int Id, string Name, decimal Price, string? Description, string? Composition);

public class CreateBouquetRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public string? Composition { get; set; }
}

public class UpdateBouquetRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public string? Composition { get; set; }
}