using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.Infrastructure.Interfaces
{
    public interface IFreelancerProjectService
    {
        Task<IReadOnlyList<FreelancerProjectDto>> SearchActiveProjectsAsync(
        string appUserId, string keyword, int limit, CancellationToken ct);
    }
}
