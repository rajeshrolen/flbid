using Bigbot.Core.Interface;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.AspNetCore.Mvc;
using Bigbot.Infrastructure.Interfaces;

namespace Bigbot.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserModal>> GetUser(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound($"User with ID {id} not found");
        }
        return Ok(user);
    }

    /// <summary>
    /// Get user settings
    /// </summary>
    [HttpGet("{id}/settings")]
    public async Task<ActionResult<UserSettings>> GetUserSettings(int id)
    {
        var settings = await _userService.GetUserSettingsAsync(id);
        if (settings == null)
        {
            return NotFound($"Settings for user {id} not found");
        }
        return Ok(settings);
    }

    /// <summary>
    /// Update user
    /// </summary>
    [HttpPost("{id}")]
    public async Task<ActionResult> UpdateUser(int id, [FromBody] UserModal user)
    {
        if (id != user.Id)
        {
            return BadRequest("User ID mismatch");
        }

        await _userService.UpdateUserAsync(user);
        return Ok(new { message = "User updated successfully" });
    }
}
