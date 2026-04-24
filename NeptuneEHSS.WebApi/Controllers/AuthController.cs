using Microsoft.AspNetCore.Mvc;
using NeptuneEHSS.Application.DTOs;
using NeptuneEHSS.Application.Interfaces;

namespace NeptuneEHSS.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService _authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto request)
    {
        // For now, we are letting the global exception handler (or Swagger) catch errors
        var response = await _authService.RegisterAsync(request);
        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto request)
    {
        var response = await _authService.LoginAsync(request);
        return Ok(response);
    }
}