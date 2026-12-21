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
public class ClientsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<ClientResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.Clients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(c =>
                c.LastName.ToLower().Contains(s) ||
                c.FirstName.ToLower().Contains(s) ||
                c.Phone.Contains(s));
        }

        var items = await q.OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(c => new ClientResponse(
                c.Id, c.LastName, c.FirstName, c.MiddleName,
                c.Phone, c.City, c.Street, c.House, c.Apartment,
                c.BonusBalance, c.EmployeeId))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<ClientResponse>> GetById(int id)
    {
        var c = await db.Clients.FindAsync(id);
        if (c is null) return NotFound();

        return Ok(new ClientResponse(
            c.Id, c.LastName, c.FirstName, c.MiddleName,
            c.Phone, c.City, c.Street, c.House, c.Apartment,
            c.BonusBalance, c.EmployeeId));
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<ClientResponse>> Create(CreateClientRequest req)
    {
        if (await db.Clients.AnyAsync(c => c.Phone == req.Phone))
            return Conflict("Клиент с таким телефоном уже существует");

        var entity = new Client
        {
            LastName = req.LastName,
            FirstName = req.FirstName,
            MiddleName = req.MiddleName,
            Phone = req.Phone,
            City = req.City,
            Street = req.Street,
            House = req.House,
            Apartment = req.Apartment,
            BonusBalance = req.BonusBalance,
            EmployeeId = req.EmployeeId ?? 1
        };

        db.Clients.Add(entity);
        await db.SaveChangesAsync();

        var response = new ClientResponse(
            entity.Id, entity.LastName, entity.FirstName, entity.MiddleName,
            entity.Phone, entity.City, entity.Street, entity.House, entity.Apartment,
            entity.BonusBalance, entity.EmployeeId);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<ClientResponse>> Update(int id, UpdateClientRequest req)
    {
        var entity = await db.Clients.FindAsync(id);
        if (entity is null) return NotFound();

        entity.LastName = req.LastName;
        entity.FirstName = req.FirstName;
        entity.MiddleName = req.MiddleName;
        entity.Phone = req.Phone;
        entity.City = req.City;
        entity.Street = req.Street;
        entity.House = req.House;
        entity.Apartment = req.Apartment;
        entity.BonusBalance = req.BonusBalance;

        await db.SaveChangesAsync();

        return Ok(new ClientResponse(
            entity.Id, entity.LastName, entity.FirstName, entity.MiddleName,
            entity.Phone, entity.City, entity.Street, entity.House, entity.Apartment,
            entity.BonusBalance, entity.EmployeeId));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Clients.FindAsync(id);
        if (entity is null) return NotFound();

        var hasOrders = await db.Orders.AnyAsync(o => o.ClientId == id);
        if (hasOrders) return Conflict("У клиента есть заказы");

        db.Clients.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}