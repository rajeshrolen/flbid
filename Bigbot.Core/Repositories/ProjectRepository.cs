
using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;
using Microsoft.EntityFrameworkCore;

namespace Bigbot.Core.Repositories;

public class ProjectRepository : GenericRepository<Project, int>, IProjectRepository
{
    public ProjectRepository(BigbotContext context) : base(context)
    {
    }

    public async Task<Project?> GetByExternalIdAsync(string externalProjectId)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.ExternalProjectId == externalProjectId);
    }

    public async Task<Project> SaveProjectAsync(Project project)
    {
        project.CreatedAt = DateTime.UtcNow;
        project.UpdatedAt = DateTime.UtcNow;

        await _dbSet.AddAsync(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<List<Project>> GetProjectsFromDBAsync(int userId)
    {
        return await _dbSet.Where(s => s.Id == userId).ToListAsync();


    }

}
