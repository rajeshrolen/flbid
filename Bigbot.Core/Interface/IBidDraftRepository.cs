using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Core.DBModels;

namespace Bigbot.Core.Interface
{
    public interface IBidDraftRepository : IGenericRepository<Biddraft, ulong>
    {
        Task<bool> ExistsForProjectAsync(long projectId, CancellationToken ct = default);
        Task<Biddraft?> GetByProjectIdAsync(long projectId, CancellationToken ct = default);
        Task DeleteByProjectIdAsync(long projectId, CancellationToken ct = default);
        Task<Biddraft> CreateAndSaveAsync(Biddraft draft, CancellationToken ct = default);
        Task UpdateAndSaveAsync(Biddraft draft, CancellationToken ct = default);
    }
}
