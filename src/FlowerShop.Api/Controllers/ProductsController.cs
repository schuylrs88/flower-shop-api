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
public class ProductsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? category,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(p => p.Name.Contains(search));
        if (!string.IsNullOrWhiteSpace(category))
            q = q.Where(p => p.Category == category);

        var items = await q.OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(p => new ProductResponse(p.Id, p.Name, p.Category, p.Price, p.StockQty, p.MinStock, p.ExpiryDate))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();

        return Ok(new ProductResponse(p.Id, p.Name, p.Category, p.Price, p.StockQty, p.MinStock, p.ExpiryDate));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Create(CreateProductRequest req)
    {
        var entity = new Product
        {
            Name = req.Name,
            Category = req.Category,
            Price = req.Price,
            StockQty = req.StockQty,
            MinStock = req.MinStock,
            ExpiryDate = req.ExpiryDate
        };

        db.Products.Add(entity);
        await db.SaveChangesAsync();

        var response = new ProductResponse(entity.Id, entity.Name, entity.Category, entity.Price, entity.StockQty, entity.MinStock, entity.ExpiryDate);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Update(int id, UpdateProductRequest req)
    {
        var entity = await db.Products.FindAsync(id);
        if (entity is null) return NotFound();

        entity.Name = req.Name;
        entity.Category = req.Category;
        entity.Price = req.Price;
        entity.StockQty = req.StockQty;
        entity.MinStock = req.MinStock;
        entity.ExpiryDate = req.ExpiryDate;

        await db.SaveChangesAsync();
        return Ok(new ProductResponse(entity.Id, entity.Name, entity.Category, entity.Price, entity.StockQty, entity.MinStock, entity.ExpiryDate));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Products.FindAsync(id);
        if (entity is null) return NotFound();

        var used = await db.OrderItems.AnyAsync(oi => oi.ProductId == id);
        if (used) return Conflict("Товар используется в заказах");

        db.Products.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}