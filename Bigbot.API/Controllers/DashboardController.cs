using Bigbot.Core.Interface;
using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.AspNetCore.Mvc;
using Bigbot.Infrastructure.Interfaces;

namespace Bigbot.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(
        IDashboardService dashboardService,
        ILogger<DashboardController> logger)
    {
        _dashboardService = dashboardService;
        _logger = logger;
    }

    /// <summary>
    /// Get dashboard statistics for current user
    /// </summary>
    [HttpGet("stats")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<ActionResult<DashboardStatsDto>> GetStats()
    {
        var userId = GetUserIdFromToken();
        if (userId == null)
        {
            return Unauthorized(new { error = "User not authenticated" });
        }

        var stats = await _dashboardService.GetStatsAsync(userId.Value);
        return Ok(stats);
    }

    /// <summary>
    /// Get recent projects
    /// </summary>
    [HttpGet("recent-projects")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<ActionResult<List<RecentActivityDto>>> GetRecentProjects()
    {
        var userId = GetUserIdFromToken();
        if (userId == null)
        {
            return Unauthorized(new { error = "User not authenticated" });
        }

        var recentActivity = await _dashboardService.GetRecentActivityAsync(userId.Value, 10);
        return Ok(recentActivity);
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