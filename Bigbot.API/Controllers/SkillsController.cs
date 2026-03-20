using Bigbot.Core.Interface;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.AspNetCore.Mvc;
using Bigbot.Infrastructure.Interfaces;

namespace Bigbot.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly ISkillService _skillService;
    private readonly ILogger<SkillsController> _logger;

    public SkillsController(ISkillService skillService, ILogger<SkillsController> logger)
    {
        _skillService = skillService;
        _logger = logger;
    }

    /// <summary>
    /// Get all skills for a user
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<SkillDto>>> GetUserSkills(int userId)
    {
        var skills = await _skillService.GetUserSkillsAsync(userId);
        return Ok(skills);
    }

    /// <summary>
    /// Get skill by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<SkillDto>> GetSkill(int id)
    {
        var skill = await _skillService.GetSkillByIdAsync(id);
        if (skill == null)
        {
            return NotFound($"Skill with ID {id} not found");
        }
        
        return Ok(skill);
    }

    /// <summary>
    /// Create a new skill
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<SkillDto>> CreateSkill([FromBody] CreateSkillDto dto)
    {
        var skill = await _skillService.CreateSkillAsync(dto);
        return CreatedAtAction(nameof(GetSkill), new { id = skill.Id }, skill);
    }

    /// <summary>
    /// Get skill statistics for a user
    /// </summary>
    [HttpGet("user/{userId}/stats")]
    public async Task<ActionResult<SkillStatsDto>> GetSkillStats(int userId)
    {
        var stats = await _skillService.GetSkillStatsAsync(userId);
        return Ok(stats);
    }
    
    /// <summary>
    /// Toggle skill enabled status
    /// </summary>
    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> ToggleSkill(int id, [FromQuery] bool isEnabled)
    {
        var success = await _skillService.ToggleSkillAsync(id, isEnabled);
        if (!success) return NotFound();
        return NoContent();
    }

    /// <summary>
    /// Update skill priority
    /// </summary>
    [HttpPatch("{id}/priority")]
    public async Task<IActionResult> UpdatePriority(int id, [FromQuery] int priority)
    {
        var success = await _skillService.UpdatePriorityAsync(id, priority);
        if (!success) return NotFound();
        return NoContent();
    }

    /// <summary>
    /// Delete a skill
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSkill(int id)
    {
        var success = await _skillService.DeleteSkillAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    /// <summary>
    /// Sync user skills from Freelancer
    /// </summary>
    [HttpPost("sync/{userId}")]
    public async Task<ActionResult<List<string>>> SyncSkills(int userId)
    {
        var addedSkills = await _skillService.SyncSkillsAsync(userId);
        return Ok(addedSkills);
    }
}
