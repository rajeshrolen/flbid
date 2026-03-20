using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;
using Microsoft.EntityFrameworkCore;

namespace Bigbot.Core.Repositories
{
    public class FreelancerProjectRepository : GenericRepository<Freelancerproject, long>, IFreelancerProjectRepository
    {
        public FreelancerProjectRepository(BigbotContext context) : base(context) { }

        public Task<Freelancerproject?> GetByProjectIdAsync(long projectId, CancellationToken ct = default)
            => _dbSet.FirstOrDefaultAsync(x => x.ProjectId == projectId, ct);


        public async Task UpsertManyAsync(IEnumerable<Freelancerproject> projects, CancellationToken ct = default)
        {
            // Since ProjectId is PK, Add() will fail on duplicates.
            // We'll do a safe upsert by checking existence and updating.
            foreach (var p in projects)
            {
                var existing = await _dbSet.FirstOrDefaultAsync(x => x.ProjectId == p.ProjectId, ct);
                if (existing == null)
                {
                    p.LastSeenUtc = DateTime.UtcNow;
                    await _dbSet.AddAsync(p, ct);
                }
                else
                {
                    existing.Title = p.Title;
                    existing.Description = p.Description;
                    existing.SeoUrl = p.SeoUrl;
                    existing.BudgetMin = p.BudgetMin;
                    existing.BudgetMax = p.BudgetMax;
                    existing.CurrencyCode = p.CurrencyCode;
                    existing.LastSeenUtc = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync(ct);
        }
    }
}
