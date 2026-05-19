namespace StudentApi.Domains.User.Controller;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Domains.User.Models;
using StudentApi.Domains.User.Services;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService auth): ControllerBase
{
    protected readonly IAuthService _auth = auth;

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto) => Ok(await _auth.Register(dto));


    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto) => Ok(await _auth.Login(dto));

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<AuthProfileDto>> Me() => Ok(await _auth.GetMe());
}