using System.Threading.Tasks;
using BugTracker.Core.Application.Common.Services;
using BugTracker.Core.Domain.Entities;
using BugTracker.Core.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace BugTracker.Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        try
        {
            var (token, user) = await _authService.RegisterAsync(request.Username, request.Email, request.Password, request.Role);
            return Ok(new AuthResponse(token, user));
        }
        catch (System.Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        try
        {
            var (token, user) = await _authService.LoginAsync(request.Email, request.Password);
            return Ok(new AuthResponse(token, user));
        }
        catch (System.Exception ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}

public record RegisterRequest(string Username, string Email, string Password, UserRole Role);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, User User);
