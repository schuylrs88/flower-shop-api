using FlowerShop.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ActionLogsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? employeeId,
        [FromQuery] string? tableName,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.ActionHistories.AsQueryable();

        if (employeeId.HasValue)
            q = q.Where(a => a.EmployeeId == employeeId.Value);
        if (!string.IsNullOrWhiteSpace(tableName))
            q = q.Where(a => a.TableName == tableName);
        if (from.HasValue)
            q = q.Where(a => a.ActionTime >= from.Value);
        if (to.HasValue)
            q = q.Where(a => a.ActionTime <= to.Value);

        var items = await q.OrderByDescending(a => a.ActionTime)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(a => new
            {
                a.Id,
                a.EmployeeId,
                a.ActionType,
                a.TableName,
                a.RecordId,
                a.Details,
                a.ActionTime
            })
            .ToListAsync();

        return Ok(items);
    }
}