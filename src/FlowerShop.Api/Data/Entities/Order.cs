namespace FlowerShop.Api.Data.Entities;

public class Order
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int ClientId { get; set; }
    public int? FloristId { get; set; }
    public int? CourierId { get; set; }
    public string OrderType { get; set; } = "pickup";
    public string Status { get; set; } = "new";
    public string? DeliveryAddress { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Employee? Employee { get; set; }
    public Client? Client { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}