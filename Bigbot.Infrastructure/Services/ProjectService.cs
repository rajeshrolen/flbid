using Bigbot.Core.Interface;
using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.EntityFrameworkCore;
using Bigbot.Infrastructure.Interfaces;
using Bigbot.Core.Repositories;


namespace Bigbot.Infrastructure.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IBidRepository _bidRepository;

    public ProjectService(IProjectRepository projectRepository, IBidRepository bidRepository)
    {
        _projectRepository = projectRepository;
        _bidRepository = bidRepository;
    }

    public async Task<ProjectDto?> GetProjectByExternalIdAsync(string externalId)
    {
        var entity = await _projectRepository.GetByExternalIdAsync(externalId);
        if (entity == null) return null;

        return MapToDto(entity);
    }

    public async Task<List<ProjectDto>> GetProjectsAsync(ProjectFilters filters)
    {
        var query = _projectRepository.Query();

        if (filters.MinBudget.HasValue)
            query = query.Where(p => p.MinBudget >= filters.MinBudget.Value);
        
        if (filters.MaxBudget.HasValue)
            query = query.Where(p => p.MaxBudget <= filters.MaxBudget.Value);

        if (!string.IsNullOrEmpty(filters.ProjectType))
            query = query.Where(p => p.ProjectType == filters.ProjectType);

        var DBModels = await query.ToListAsync();
        return DBModels.Select(MapToDto).ToList();
    }

    public async Task<ProjectDto> CreateProjectAsync(ProjectDto project)
    {
        var entity = new Project
        {
            ExternalProjectId = project.ExternalProjectId,
            Title = project.Title,
            Description = project.Description,
            MinBudget = project.BudgetMin,
            MaxBudget = project.BudgetMax,
            Currency = project.Currency
        };

        await _projectRepository.SaveProjectAsync(entity);

        return MapToDto(entity);
    }

    public async Task<ProjectDto?> GetProjectByIdAsync(int id)
    {
        var entity = await _projectRepository.GetByIdAsync(id);
        if (entity == null) return null;

        return MapToDto(entity);
    }

    public async Task<bool> HasUserBidOnProjectAsync(int userId, int projectId)
    {
        return await _bidRepository.Query()
            .AnyAsync(b => b.UserId == userId && b.ProjectId == projectId);
    }

    public async Task<BidProposal> GenerateBidProposalAsync(int projectId, int userId)
    {
        // Placeholder implementation for GenerateBidProposalAsync
        return new BidProposal
        {
            Amount = 500, // Placeholder
            CoverLetter = "Generated proposal content here.",
            EstimatedDays = 7,
            Notes = $"Proposal for project {projectId}"
        };
    }

    public async Task<List<ProjectDto>> GetProjectsFromDBAsync(int userId)
    {
        var DBModels = await _projectRepository.GetProjectsFromDBAsync(userId);
        return DBModels.Select(MapToDto).ToList();
    }

    private ProjectDto MapToDto(Project entity)
    {
        return new ProjectDto
        {
            Id = entity.Id,
            ExternalProjectId = entity.ExternalProjectId,
            Title = entity.Title,
            Description = entity.Description ?? string.Empty,
            BudgetMin = entity.MinBudget,
            BudgetMax = entity.MaxBudget,
            Currency = entity.Currency,
            CreatedAt = entity.CreatedAt
        };
    }
}
