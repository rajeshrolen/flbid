using Bigbot.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bigbot.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutoBiddingController : ControllerBase
{
    private readonly IAutoBiddingService _autoBiddingService;
    private readonly ILogger<AutoBiddingController> _logger;

    public AutoBiddingController(IAutoBiddingService autoBiddingService, ILogger<AutoBiddingController> logger)
    {
        _autoBiddingService = autoBiddingService;
        _logger = logger;
    }

    /// <summary>
    /// Trigger auto-bidding process for a user
    /// </summary>
    [HttpPost("process/{userId}")]
    public async Task<ActionResult> ProcessAutoBidding(int userId)
    {
        try
        {
            await _autoBiddingService.RunAutoBiddingForUserAsync(userId);
            return Ok(new { message = $"Auto-bidding process started for user {userId}" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing auto-bidding for user {UserId}", userId);
            return StatusCode(500, new { error = "An error occurred while processing auto-bidding" });
        }
    }
}
