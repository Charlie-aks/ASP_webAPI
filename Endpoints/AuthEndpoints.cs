using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Day3_WebApi.Data;
using Day3_WebApi.Models;
using MiniValidation;

namespace Day3_WebApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/register", Register);
        group.MapPost("/login", Login);
    }

    private static async Task<IResult> Register(RegisterDto dto, AppDbContext db)
    {
        if (!MiniValidator.TryValidate(dto, out var errors))
        {
            return Results.ValidationProblem(errors);
        }

        // Kiểm tra user tồn tại
        if (await db.Users.AnyAsync(u => u.Username.ToLower() == dto.Username.ToLower()))
        {
            return Results.BadRequest(new { Message = "Tên đăng nhập đã tồn tại" });
        }

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = dto.Password, // Demo: Không băm password để giữ code đơn giản dễ đọc
            Role = "User"
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return Results.Ok(new { Message = "Đăng ký thành công" });
    }

    private static async Task<IResult> Login(LoginDto dto, AppDbContext db, IConfiguration config)
    {
        if (!MiniValidator.TryValidate(dto, out var errors))
        {
            return Results.ValidationProblem(errors);
        }

        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username && u.PasswordHash == dto.Password);
        
        if (user == null)
        {
            return Results.Unauthorized();
        }

        // Tạo JWT Token
        var token = GenerateJwtToken(user, config);

        return Results.Ok(new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Role = user.Role
        });
    }

    private static string GenerateJwtToken(User user, IConfiguration config)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(2), // Token sống 2 tiếng
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
