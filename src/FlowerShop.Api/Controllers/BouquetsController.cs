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
public class BouquetsController(AppDbContext db) : ControllerBase
{
    private static BouquetResponse Map(Bouquet b) => new(
        b.Id, b.Name, b.Price, b.Description,
        b.Composition?.Select(c => new CompositionItemDto(c.ProductId, c.Quantity)).ToList());

    [HttpGet]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<BouquetResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.Bouquets.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(b => b.Name.Contains(search));

        var items = await q.OrderBy(b => b.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();

        return Ok(items.Select(Map));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<BouquetResponse>> GetById(int id)
    {
        var b = await db.Bouquets.FindAsync(id);
        if (b is null) return NotFound();
        return Ok(Map(b));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BouquetResponse>> Create(CreateBouquetRequest req)
    {
        var entity = new Bouquet
        {
            Name = req.Name,
            Price = req.Price,
            Description = req.Description,
            Composition = req.Composition?
                .Select(c => new CompositionItem { ProductId = c.ProductId, Quantity = c.Quantity })
                .ToList()
        };

        db.Bouquets.Add(entity);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, Map(entity));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BouquetResponse>> Update(int id, UpdateBouquetRequest req)
    {
        var entity = await db.Bouquets.FindAsync(id);
        if (entity is null) return NotFound();

        entity.Name = req.Name;
        entity.Price = req.Price;
        entity.Description = req.Description;
        entity.Composition = req.Composition?
            .Select(c => new CompositionItem { ProductId = c.ProductId, Quantity = c.Quantity })
            .ToList();

        await db.SaveChangesAsync();
        return Ok(Map(entity));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Bouquets.FindAsync(id);
        if (entity is null) return NotFound();

        var usedInOrders = await db.OrderItems.AnyAsync(oi => oi.BouquetId == id);
        if (usedInOrders) return Conflict("Букет используется в заказах");

        db.Bouquets.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}