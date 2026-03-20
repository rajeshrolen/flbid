using Bigbot.Core.Interface;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.AspNetCore.Mvc;
using Bigbot.Infrastructure.Interfaces;

namespace Bigbot.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly IBidService _bidService;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(
        IProjectService projectService, 
        IBidService bidService,
        ILogger<ProjectsController> logger)
    {
        _projectService = projectService;
        _bidService = bidService;
        _logger = logger;
    }

    /// <summary>
    /// Get project by external ID
    /// </summary>
    [HttpGet("external/{externalId}")]
    public async Task<ActionResult<ProjectDto>> GetProjectByExternalId(string externalId)
    {
        var project = await _projectService.GetProjectByExternalIdAsync(externalId);
        if (project == null)
        {
            return NotFound($"Project with external ID {externalId} not found");
        }
        return Ok(project);
    }

    /// <summary>
    /// Create a new project
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> CreateProject([FromBody] ProjectDto project)
    {
        var createdProject = await _projectService.CreateProjectAsync(project);
        return CreatedAtAction(nameof(GetProjectByExternalId), new { externalId = createdProject.ExternalProjectId }, createdProject);
    }

    /// <summary>
    /// Check if user has bid on a project
    /// </summary>
    [HttpGet("{projectId}/user/{userId}/has-bid")]
    public async Task<ActionResult<object>> HasUserBid(int projectId, int userId)
    {
        var hasBid = await _projectService.HasUserBidOnProjectAsync(userId, projectId);
        return Ok(new { projectId, userId, hasBid });
    }

    /// <summary>
    /// Get all projects (with optional filters)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetProjects([FromQuery] string? skills, [FromQuery] decimal? minBudget, [FromQuery] decimal? maxBudget)
    {
        var filters = new ProjectFilters
        {
            Skills = skills,
            MinBudget = minBudget,
            MaxBudget = maxBudget
        };
        var projects = await _projectService.GetProjectsAsync(filters);
        return Ok(projects);
    }

    /// <summary>
    /// Get project by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetProject(int id)
    {
        var project = await _projectService.GetProjectByIdAsync(id);
        if (project == null)
        {
            return NotFound($"Project with ID {id} not found");
        }
        return Ok(project);
    }

    /// <summary>
    /// Generate AI bid proposal for a project
    /// </summary>
    [HttpPost("{projectId}/generate-bid")]
    public async Task<ActionResult<BidProposal>> GenerateBid(int projectId)
    {
        var userId = GetUserIdFromToken();
        if (userId == null)
        {
            return Unauthorized(new { error = "User not authenticated" });
        }

        try
        {
            var proposal = await _projectService.GenerateBidProposalAsync(projectId, userId.Value);
            return Ok(proposal);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Submit bid on a project
    /// </summary>
    [HttpPost("{projectId}/bids")]
    public async Task<ActionResult<BidDto>> SubmitBid(int projectId, [FromBody] CreateBidDto dto)
    {
        var userId = GetUserIdFromToken();
        if (userId == null)
        {
            return Unauthorized(new { error = "User not authenticated" });
        }

        var project = await _projectService.GetProjectByIdAsync(projectId);
        if (project == null)
        {
            return NotFound($"Project with ID {projectId} not found");
        }

        var bid = new BidDto
        {
            UserId = userId.Value,
            ProjectId = project.Id,
            BidAmount = dto.Amount,
            Proposal = dto.Proposal,
            DeliveryDays = dto.DeliveryDays,
            IsSealed = dto.IsSealed,
            Status = "Pending",
            SubmittedAt = DateTime.UtcNow
        };

        var createdBid = await _bidService.CreateBidAsync(bid);
        return Ok(createdBid);
    }


    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<ProjectDto>>> GetUserProjects(int userId)
    {
        var skills = await _projectService.GetProjectsFromDBAsync(userId);
        return Ok(skills);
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

    public class CreateBidDto
    {
        public decimal Amount { get; set; }
        public string Proposal { get; set; } = string.Empty;
        public int DeliveryDays { get; set; }
        public bool IsSealed { get; set; }
    }
}
