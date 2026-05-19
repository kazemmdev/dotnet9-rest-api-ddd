namespace StudentApi.Domains.User.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // "User" or "Admin"
}

public record RegisterDto(string Username, string Password);

public record LoginDto(string Username, string Password);

public record AuthResponseDto(string Token, string Username, string Role);

public record AuthProfileDto(string UserId, string Username, string Role);