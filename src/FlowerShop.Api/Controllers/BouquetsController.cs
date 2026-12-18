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
            .Select(b => new BouquetResponse(b.Id, b.Name, b.Price, b.Description, b.Composition))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<BouquetResponse>> GetById(int id)
    {
        var b = await db.Bouquets.FindAsync(id);
        if (b is null) return NotFound();

        return Ok(new BouquetResponse(b.Id, b.Name, b.Price, b.Description, b.Composition));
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
            Composition = req.Composition
        };

        db.Bouquets.Add(entity);
        await db.SaveChangesAsync();

        var response = new BouquetResponse(entity.Id, entity.Name, entity.Price, entity.Description, entity.Composition);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, response);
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
        entity.Composition = req.Composition;

        await db.SaveChangesAsync();
        return Ok(new BouquetResponse(entity.Id, entity.Name, entity.Price, entity.Description, entity.Composition));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Bouquets.FindAsync(id);
        if (entity is null) return NotFound();

        var used = await db.OrderItems.AnyAsync(oi => oi.BouquetId == id);
        if (used) return Conflict("Букет используется в заказах");

        db.Bouquets.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}