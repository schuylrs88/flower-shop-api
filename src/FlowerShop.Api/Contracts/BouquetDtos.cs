namespace FlowerShop.Api.Contracts;

public record CompositionItemDto(int ProductId, int Quantity);

public record BouquetResponse(int Id, string Name, decimal Price, string? Description, List<CompositionItemDto>? Composition);

public class CreateBouquetRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public List<CompositionItemDto>? Composition { get; set; }
}

public class UpdateBouquetRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public List<CompositionItemDto>? Composition { get; set; }
}