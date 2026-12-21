namespace FlowerShop.Api.Contracts;

public record OrderItemResponse(int Id, int? BouquetId, int? ProductId, int Quantity, decimal UnitPrice);

public record OrderResponse(int Id, int EmployeeId, int ClientId, int? FloristId, int? CourierId,
    string OrderType, string Status, string? DeliveryAddress, decimal TotalAmount, DateTime CreatedAt, DateTime? CompletedAt,
    List<OrderItemResponse> Items);

public class CreateOrderItemRequest
{
    public int? BouquetId { get; set; }
    public int? ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CreateOrderRequest
{
    public int ClientId { get; set; }
    public string OrderType { get; set; } = "pickup";
    public string? DeliveryAddress { get; set; }
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

public class UpdateOrderRequest
{
    public string OrderType { get; set; } = "pickup";
    public string Status { get; set; } = "new";
    public string? DeliveryAddress { get; set; }
}

public class AssignEmployeeRequest
{
    public int EmployeeId { get; set; }
}