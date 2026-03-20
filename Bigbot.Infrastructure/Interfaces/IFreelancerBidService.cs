using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bigbot.Infrastructure.Interfaces
{
    public interface IFreelancerBidService
    {
        Task<(long bidId, string rawResponse)> PlaceBidAsync(
        string appUserId, long projectId, string proposal, decimal amount, int periodDays, int milestonePercentage, CancellationToken ct);


        Task RunOnceAsync(CancellationToken ct);
       
    }
}
