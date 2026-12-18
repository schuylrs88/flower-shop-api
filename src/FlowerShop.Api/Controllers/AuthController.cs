using FlowerShop.Api.Contracts.Auth;
using FlowerShop.Api.Data;
using FlowerShop.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, IJwtTokenService jwt) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest req)
    {
        var user = await db.Employees.FirstOrDefaultAsync(e => e.Login == req.Login);

        if (user is null || user.IsBlocked || user.Password != req.Password)
            return Unauthorized();

        var token = jwt.GenerateToken(user);
        return Ok(new LoginResponse(
            token,
            Capitalize(user.Role),
            $"{user.LastName} {user.FirstName}"));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<MeResponse>> Me()
    {
        var idClaim = User.FindFirst("userId")?.Value;
        if (idClaim is null || !int.TryParse(idClaim, out var id))
            return Unauthorized();

        var user = await db.Employees.FindAsync(id);
        if (user is null) return Unauthorized();

        return Ok(new MeResponse(
            user.Id,
            user.Login,
            Capitalize(user.Role),
            $"{user.LastName} {user.FirstName}"));
    }

    private static string Capitalize(string s) =>
        string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s[1..];
}