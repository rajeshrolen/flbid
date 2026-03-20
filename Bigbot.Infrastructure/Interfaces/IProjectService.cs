using Bigbot.Infrastructure.CustomModal.Models;
using Bigbot.Core.DBModels;

namespace Bigbot.Infrastructure.Interfaces;

public interface IProjectService
{
    Task<ProjectDto> CreateProjectAsync(ProjectDto project);
    Task<ProjectDto?> GetProjectByExternalIdAsync(string externalProjectId);
    Task<bool> HasUserBidOnProjectAsync(int userId, int projectId);

    Task<List<ProjectDto>> GetProjectsAsync(ProjectFilters filters);
    Task<ProjectDto?> GetProjectByIdAsync(int id);
    Task<BidProposal> GenerateBidProposalAsync(int projectId, int userId);
    Task<List<ProjectDto>> GetProjectsFromDBAsync(int userId);
}
