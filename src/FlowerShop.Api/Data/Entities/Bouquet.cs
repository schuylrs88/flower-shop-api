namespace FlowerShop.Api.Data.Entities;

public class Bouquet
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public List<CompositionItem>? Composition { get; set; }
}