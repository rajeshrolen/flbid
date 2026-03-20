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
    public class BidDraftRepository : GenericRepository<Biddraft, ulong>, IBidDraftRepository
    {
        public BidDraftRepository(BigbotContext context) : base(context) { }

        public Task<bool> ExistsForProjectAsync(long projectId, CancellationToken ct = default)
        => _dbSet.AnyAsync(x => x.ProjectId == projectId, ct);

        public Task<Biddraft?> GetByProjectIdAsync(long projectId, CancellationToken ct = default)
            => _dbSet.FirstOrDefaultAsync(x => x.ProjectId == projectId, ct);


        public async Task DeleteByProjectIdAsync(long projectId, CancellationToken ct = default)
        {
            var row = await GetByProjectIdAsync(projectId, ct);
            if (row != null)
            {
                _dbSet.Remove(row);
                await _context.SaveChangesAsync(ct);
            }
        }

        public async Task<Biddraft> CreateAndSaveAsync(Biddraft draft, CancellationToken ct = default)
        {
            await _dbSet.AddAsync(draft, ct);
            await _context.SaveChangesAsync(ct);
            return draft;
        }

        public async Task UpdateAndSaveAsync(Biddraft draft, CancellationToken ct = default)
        {
            _dbSet.Update(draft);
            await _context.SaveChangesAsync(ct);
        }
    }
}
