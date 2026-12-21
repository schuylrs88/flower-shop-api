using FlowerShop.Api.Contracts;
using FlowerShop.Api.Data;
using FlowerShop.Api.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class EmployeesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? role,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(e =>
                e.LastName.ToLower().Contains(s) ||
                e.FirstName.ToLower().Contains(s) ||
                e.Login.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(role))
            q = q.Where(e => e.Role == role);

        var items = await q.OrderBy(e => e.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(e => new EmployeeResponse(
                e.Id, e.LastName, e.FirstName, e.MiddleName,
                e.Phone, e.Role, e.Login, e.IsBlocked))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeResponse>> GetById(int id)
    {
        var e = await db.Employees.FindAsync(id);
        if (e is null) return NotFound();

        return Ok(new EmployeeResponse(
            e.Id, e.LastName, e.FirstName, e.MiddleName,
            e.Phone, e.Role, e.Login, e.IsBlocked));
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeResponse>> Create(CreateEmployeeRequest req)
    {
        if (await db.Employees.AnyAsync(x => x.Login == req.Login))
            return Conflict("Логин уже занят");

        if (await db.Employees.AnyAsync(x => x.Phone == req.Phone))
            return Conflict("Телефон уже занят");

        var entity = new Employee
        {
            LastName = req.LastName,
            FirstName = req.FirstName,
            MiddleName = req.MiddleName,
            Phone = req.Phone,
            Role = req.Role,
            Login = req.Login,
            Password = req.Password,
            FailedAttempts = 0,
            IsBlocked = false
        };

        db.Employees.Add(entity);
        await db.SaveChangesAsync();

        var response = new EmployeeResponse(
            entity.Id, entity.LastName, entity.FirstName, entity.MiddleName,
            entity.Phone, entity.Role, entity.Login, entity.IsBlocked);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EmployeeResponse>> Update(int id, UpdateEmployeeRequest req)
    {
        var entity = await db.Employees.FindAsync(id);
        if (entity is null) return NotFound();

        entity.LastName = req.LastName;
        entity.FirstName = req.FirstName;
        entity.MiddleName = req.MiddleName;
        entity.Phone = req.Phone;
        entity.Role = req.Role;
        entity.IsBlocked = req.IsBlocked;

        await db.SaveChangesAsync();

        return Ok(new EmployeeResponse(
            entity.Id, entity.LastName, entity.FirstName, entity.MiddleName,
            entity.Phone, entity.Role, entity.Login, entity.IsBlocked));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Employees.FindAsync(id);
        if (entity is null) return NotFound();

        var used = await db.Orders.AnyAsync(o => o.EmployeeId == id)
                || await db.ActionHistories.AnyAsync(a => a.EmployeeId == id);

        if (used) return Conflict("Сотрудник связан с заказами или журналом");

        db.Employees.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}