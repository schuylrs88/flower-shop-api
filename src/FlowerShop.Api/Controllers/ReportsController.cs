using FlowerShop.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController(AppDbContext db) : ControllerBase
{
    [HttpGet("sales")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Sales(DateTime from, DateTime to)
    {
        if (from > to) return BadRequest("from > to");

        var data = await db.Orders
            .Where(o => o.CreatedAt >= from && o.CreatedAt <= to)
            .GroupBy(o => o.CreatedAt.Date)
            .Select(g => new
            {
                date = g.Key,
                ordersCount = g.Count(),
                totalSum = g.Sum(x => x.TotalAmount)
            })
            .OrderBy(x => x.date)
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("stock")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Stock([FromQuery] string? category)
    {
        var q = db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(category))
            q = q.Where(p => p.Category == category);

        var data = await q.Select(p => new
        {
            productId = p.Id,
            name = p.Name,
            stockQty = p.StockQty,
            minStock = p.MinStock
        }).ToListAsync();

        var summary = new
        {
            items = data,
            totalStock = data.Sum(x => x.stockQty),
            minStock = data.Any() ? data.Min(x => x.stockQty) : 0
        };

        return Ok(summary);
    }

    [HttpGet("popular-products")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PopularProducts(DateTime from, DateTime to, int limit = 10)
    {
        if (from > to) return BadRequest("from > to");
        limit = Math.Clamp(limit, 1, 50);

        var data = await db.OrderItems
            .Where(oi => oi.Order!.CreatedAt >= from && oi.Order.CreatedAt <= to)
            .GroupBy(oi => oi.ProductId)
            .Where(g => g.Key != null)
            .Select(g => new
            {
                productId = g.Key,
                salesCount = g.Sum(x => x.Quantity)
            })
            .OrderByDescending(x => x.salesCount)
            .Take(limit)
            .ToListAsync();

        return Ok(data);
    }
}