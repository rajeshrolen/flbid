using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bigbot.Infrastructure.Interfaces
{
    public interface IFreelancerProjectSyncService
    {
        Task<int> SyncNowAsync(string appUserId, int userId, List<int> skillIds, int limit, CancellationToken ct);
    }
}
