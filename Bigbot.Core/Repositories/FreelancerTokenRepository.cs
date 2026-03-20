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
    public class FreelancerTokenRepository : GenericRepository<Freelancerauthtoken, ulong>, IFreelancerTokenRepository
    {
        public FreelancerTokenRepository(BigbotContext context) : base(context) { }

        public Task<Freelancerauthtoken?> GetByAppUserIdAsync(string appUserId, CancellationToken ct = default) =>
        _dbSet.FirstOrDefaultAsync(x => x.AppUserId == appUserId, ct);

        public async Task UpsertAsync(Freelancerauthtoken token, CancellationToken ct = default)
        {
            var existing = await GetByAppUserIdAsync(token.AppUserId, ct);
            if (existing == null)
            {
                token.CreatedAtUtc = DateTime.UtcNow;
                token.UpdatedAtUtc = DateTime.UtcNow;
                await _dbSet.AddAsync(token, ct);
            }
            else
            {
                existing.AccessToken = token.AccessToken;
                existing.RefreshToken = token.RefreshToken;
                existing.ExpiresAtUtc = token.ExpiresAtUtc;
                existing.FreelancerUserId = token.FreelancerUserId;
                existing.UpdatedAtUtc = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync(ct);
        }


    }
}
