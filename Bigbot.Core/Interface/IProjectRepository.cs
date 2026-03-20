using Bigbot.Core.DBModels;

namespace Bigbot.Core.Interface;

public interface IProjectRepository : IGenericRepository<Project, int>
{
    Task<Project?> GetByExternalIdAsync(string externalProjectId);
    Task<Project> SaveProjectAsync(Project project);
    //Task<List<Skill>> GetUserSkillsAsync(int userId);

    Task<List<Project>> GetProjectsFromDBAsync(int userId);
}
