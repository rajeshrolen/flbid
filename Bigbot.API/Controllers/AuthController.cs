using Bigbot.Infrastructure.Interfaces;
using Bigbot.Core.DBModels;
using Microsoft.AspNetCore.Mvc;
using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// User login
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            if (string.IsNullOrEmpty(loginDto.Email) || string.IsNullOrEmpty(loginDto.Password))
            {
                return BadRequest(new { error = "Email and password are required" });
            }

            _logger.LogInformation("Login attempt for email: {Email}", loginDto.Email);

            var response = await _authService.LoginAsync(loginDto);
            if (response == null)
            {
                return Unauthorized(new { error = "Invalid email or password" });
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for email {Email}", loginDto.Email);
            return StatusCode(500, new { error = "An error occurred during login" });
        }
    }

    /// <summary>
    /// User registration
    /// </summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            if (string.IsNullOrEmpty(registerDto.Email) || string.IsNullOrEmpty(registerDto.Password))
            {
                return BadRequest(new { error = "Email and password are required" });
            }

            _logger.LogInformation("Registration attempt for email: {Email}", registerDto.Email);

            var response = await _authService.RegisterAsync(registerDto);
            if (response == null)
            {
                return Conflict(new { error = "User with this email already exists" });
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for email {Email}", registerDto.Email);
            return StatusCode(500, new { error = "An error occurred during registration" });
        }
    }
}