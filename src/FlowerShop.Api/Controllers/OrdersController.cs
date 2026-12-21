using FlowerShop.Api.Contracts;
using FlowerShop.Api.Data;
using FlowerShop.Api.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(AppDbContext db) : ControllerBase
{
    private static OrderResponse MapOrder(Order o) => new(
        o.Id, o.EmployeeId, o.ClientId, o.FloristId, o.CourierId, o.OrderType, o.Status,
        o.DeliveryAddress, o.TotalAmount, o.CreatedAt, o.CompletedAt,
        o.Items.Select(i => new OrderItemResponse(i.Id, i.BouquetId, i.ProductId, i.Quantity, i.UnitPrice)).ToList());

    private int CurrentEmployeeId()
    {
        var claim = User.FindFirst("userId")?.Value;
        return int.TryParse(claim, out var id) ? id : 0;
    }

    [HttpGet]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<OrderResponse>>> GetAll(
        [FromQuery] string? status,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.Orders.Include(o => o.Items).AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(o => o.Status == status);
        if (from.HasValue)
            q = q.Where(o => o.CreatedAt >= from.Value);
        if (to.HasValue)
            q = q.Where(o => o.CreatedAt <= to.Value);

        var items = await q.OrderByDescending(o => o.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();

        return Ok(items.Select(MapOrder));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<OrderResponse>> GetById(int id)
    {
        var o = await db.Orders.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        if (o is null) return NotFound();
        return Ok(MapOrder(o));
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest req)
    {
        if (req.Items.Count == 0)
            return BadRequest("Заказ должен содержать хотя бы одну позицию");

        var client = await db.Clients.FindAsync(req.ClientId);
        if (client is null) return NotFound("Клиент не найден");

        await using var tx = await db.Database.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                ClientId = req.ClientId,
                EmployeeId = CurrentEmployeeId(),
                OrderType = req.OrderType,
                Status = "new",
                DeliveryAddress = req.DeliveryAddress,
                CreatedAt = DateTime.Now,
                TotalAmount = 0
            };

            decimal total = 0;

            foreach (var item in req.Items)
            {
                if (item.Quantity <= 0)
                    return BadRequest("Количество должно быть больше 0");

                if (item.BouquetId.HasValue)
                {
                    var bouquet = await db.Bouquets.FindAsync(item.BouquetId.Value);
                    if (bouquet is null) return BadRequest($"Букет {item.BouquetId} не найден");

                    var unitPrice = bouquet.Price;
                    order.Items.Add(new OrderItem
                    {
                        BouquetId = item.BouquetId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice
                    });
                    total += unitPrice * item.Quantity;
                }
                else if (item.ProductId.HasValue)
                {
                    var product = await db.Products.FindAsync(item.ProductId.Value);
                    if (product is null) return BadRequest($"Товар {item.ProductId} не найден");
                    if (product.StockQty < item.Quantity)
                        return Conflict($"Недостаточно товара {product.Name} на складе");

                    product.StockQty -= item.Quantity;

                    order.Items.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    });
                    total += product.Price * item.Quantity;
                }
                else
                {
                    return BadRequest("В позиции должен быть указан BouquetId или ProductId");
                }
            }

            order.TotalAmount = total;
            db.Orders.Add(order);
            await db.SaveChangesAsync();
            await tx.CommitAsync();

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, MapOrder(order));
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<OrderResponse>> Update(int id, UpdateOrderRequest req)
    {
        var order = await db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        order.OrderType = req.OrderType;
        order.Status = req.Status;
        order.DeliveryAddress = req.DeliveryAddress;

        await db.SaveChangesAsync();
        return Ok(MapOrder(order));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        if (order.Status is "done" or "delivering")
            return Conflict("Нельзя удалить заказ в статусе done/delivering");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            foreach (var item in order.Items)
            {
                if (item.ProductId.HasValue)
                {
                    var product = await db.Products.FindAsync(item.ProductId.Value);
                    if (product is not null)
                        product.StockQty += item.Quantity;
                }
            }

            db.Orders.Remove(order);
            await db.SaveChangesAsync();
            await tx.CommitAsync();

            return NoContent();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    [HttpPost("{id:int}/check-stock")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> CheckStock(int id)
    {
        var order = await db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        var missing = new List<string>();

        foreach (var item in order.Items)
        {
            if (item.ProductId.HasValue)
            {
                var product = await db.Products.FindAsync(item.ProductId.Value);
                if (product is null || product.StockQty < item.Quantity)
                    missing.Add(item.ProductId.Value.ToString());
            }
        }

        return Ok(new { orderId = id, available = missing.Count == 0, missing });
    }

    [HttpPost("{id:int}/assign-florist")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> AssignFlorist(int id, [FromBody] AssignEmployeeRequest req)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null) return NotFound();

        var florist = await db.Employees.FindAsync(req.EmployeeId);
        if (florist is null || florist.Role != "florist")
            return BadRequest("Сотрудник не найден или не является флористом");

        order.Status = "assembling";
        order.FloristId = req.EmployeeId;
        await db.SaveChangesAsync();

        return Ok(new { orderId = id, status = order.Status, floristId = order.FloristId });
    }

    [HttpPost("{id:int}/assemble")]
    [Authorize(Roles = "Florist")]
    public async Task<IActionResult> Assemble(int id)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null) return NotFound();

        order.Status = "ready";
        await db.SaveChangesAsync();

        return Ok(new { orderId = id, status = order.Status });
    }

    [HttpPost("{id:int}/assign-courier")]
    [Authorize(Roles = "Florist")]
    public async Task<IActionResult> AssignCourier(int id, [FromBody] AssignEmployeeRequest req)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null) return NotFound();

        var courier = await db.Employees.FindAsync(req.EmployeeId);
        if (courier is null || courier.Role != "courier")
            return BadRequest("Сотрудник не найден или не является курьером");

        order.Status = "delivering";
        order.CourierId = req.EmployeeId;
        await db.SaveChangesAsync();

        return Ok(new { orderId = id, status = order.Status, courierId = order.CourierId });
    }

    [HttpPost("{id:int}/complete")]
    [Authorize(Roles = "Courier")]
    public async Task<IActionResult> Complete(int id)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null) return NotFound();

        order.Status = "done";
        order.CompletedAt = DateTime.Now;
        await db.SaveChangesAsync();

        return Ok(new { orderId = id, status = order.Status, completedAt = order.CompletedAt });
    }
}