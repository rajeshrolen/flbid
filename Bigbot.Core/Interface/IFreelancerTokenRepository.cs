using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Core.DBModels;

namespace Bigbot.Core.Interface
{
    public interface IFreelancerTokenRepository : IGenericRepository<Freelancerauthtoken, ulong>
    {

        Task<Freelancerauthtoken?> GetByAppUserIdAsync(string appUserId, CancellationToken ct = default);
        Task UpsertAsync(Freelancerauthtoken token, CancellationToken ct = default);
    }
}
