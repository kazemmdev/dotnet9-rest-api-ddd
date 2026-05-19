namespace StudentApi.Domains.User.Services;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentApi.Domains.User.Models;

public class JwtService(IConfiguration config, ILogger<IJwtService> logger) : IJwtService
{
    protected readonly IConfiguration _config = config;
    protected readonly ILogger<IJwtService> _logger = logger;

    public string GenerateToken(User user)
    {
        var setting = _config.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(setting["SecretKey"]!));

        _logger.LogDebug("Key: {key}", key);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
        };

        _logger.LogDebug("Claims: {claims}", claims);

        var token = new JwtSecurityToken(
            issuer: setting["Issuer"],
            audience: setting["Audience"],
            claims,
            expires: DateTime.UtcNow.AddHours(Double.Parse(setting["ExpirationHours"]!)),
            signingCredentials: new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256
            )
        );


        _logger.LogDebug("Token: {token}", token);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}