using Bigbot.Core.Interface;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.AspNetCore.Mvc;
using Bigbot.Infrastructure.Interfaces;

namespace Bigbot.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly ISettingsService _settingsService;
    private readonly ILogger<SettingsController> _logger;

    public SettingsController(
        ISettingsService settingsService,
        ILogger<SettingsController> logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    /// <summary>
    /// Get user settings
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<SettingsDto>> GetSettings()
    {
        var userId = GetUserIdFromToken();
        if (userId == null)
        {
            return Unauthorized(new { error = "User not authenticated" });
        }

        var settings = await _settingsService.GetSettingsAsync(userId.Value);
        if (settings == null)
        {
            return NotFound(new { error = "Settings not found" });
        }

        return Ok(settings);
    }

    /// <summary>
    /// Update settings
    /// </summary>
    [HttpPost]
    public async Task<ActionResult> UpdateSettings([FromBody] UpdateSettingsDto dto)
    {
        var userId = GetUserIdFromToken();
        if (userId == null)
        {
            return Unauthorized(new { error = "User not authenticated" });
        }

        var result = await _settingsService.UpdateSettingsAsync(userId.Value, dto);
        if (!result)
        {
            return NotFound(new { error = "User not found" });
        }

        return Ok(new { message = "Settings updated successfully" });
    }

    private int? GetUserIdFromToken()
    {
        var userIdClaim = User.FindFirst("userId")?.Value
            ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (int.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }
        return null;
    }
}