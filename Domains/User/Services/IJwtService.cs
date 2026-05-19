namespace StudentApi.Domains.User.Services;

using StudentApi.Domains.User.Models;

public interface IJwtService
{
    string GenerateToken(User user);
}