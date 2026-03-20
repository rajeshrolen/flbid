using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Core.DBModels;

namespace Bigbot.Core.Interface
{
    public interface IFreelancerProjectRepository : IGenericRepository<Freelancerproject, long>
    {
        Task UpsertManyAsync(IEnumerable<Freelancerproject> projects, CancellationToken ct = default);
        Task<Freelancerproject?> GetByProjectIdAsync(long projectId, CancellationToken ct = default);

    }
}
