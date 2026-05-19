namespace StudentApi.Domains.User.Services;

using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using StudentApi.Domains.User.Models;
using StudentApi.Exceptions;

public class AuthService(AppDbContext db, IHttpContextAccessor context, IJwtService jwt, ILogger<IAuthService> logger) : IAuthService
{
    private readonly AppDbContext _db = db;
    private readonly IJwtService _jwt = jwt;
    private readonly IHttpContextAccessor _context = context;
    private readonly ILogger<IAuthService> _logger = logger;


    public async Task<AuthResponseDto> Login(LoginDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);

        if(user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password) ) 
        {
            throw new AppException("Invalid username or password");
        }

        return new AuthResponseDto(_jwt.GenerateToken(user), user.Username, user.Role);

    }

    public async Task<AuthResponseDto> Register(RegisterDto dto)
    {
        if(await _db.Users.AnyAsync(u => u.Username == dto.Username))
        {
            throw new AppException("Username is defined");
        }

        var user = new User
        {
          Username = dto.Username,
          Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)   
        };

        _db.Users.Add(user);

        await _db.SaveChangesAsync();

        _logger.LogInformation("An user with Id: {Id} created successfully!", user.Id);

        return new AuthResponseDto(_jwt.GenerateToken(user), user.Username, user.Role);
    }

    public async Task<AuthProfileDto> GetMe()
    {
        return new AuthProfileDto(
            UserId: _context.HttpContext!.User.FindFirst(ClaimTypes.NameIdentifier)?.Value!,
            Username: _context.HttpContext!.User.FindFirst(ClaimTypes.Name)?.Value!,
            Role: _context.HttpContext!.User.FindFirst(ClaimTypes.Role)?.Value!
        );
    }
}