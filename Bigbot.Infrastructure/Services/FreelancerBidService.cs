using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Bigbot.Core.Interface;
using Bigbot.Core.Repositories;
using Bigbot.Infrastructure.HttpClients;
using Bigbot.Infrastructure.Interfaces;

namespace Bigbot.Infrastructure.Services
{
    public class FreelancerBidService : IFreelancerBidService
    {
        private readonly IFreelancerAuthService _auth;
        private readonly FreelancerApiClient _api;
        private readonly IFreelancerTokenRepository _token;

        public FreelancerBidService(IFreelancerAuthService auth, FreelancerApiClient api, IFreelancerTokenRepository token)
        {
            _auth = auth;
            _api = api;
            _token = token;
        }

        public async Task<(long bidId, string rawResponse)> PlaceBidAsync(
       string appUserId, long projectId, string proposal, decimal amount, int periodDays, int milestonePercentage, CancellationToken ct)
        {
            var token = await _auth.GetValidAccessTokenAsync(appUserId, ct);

            var tokenRow = await _token.GetByAppUserIdAsync(appUserId, ct)
       ?? throw new InvalidOperationException("Freelancer not connected.");

            long bidderId;

            if (!tokenRow.FreelancerUserId.HasValue || tokenRow.FreelancerUserId.Value <= 0)
            {
                // fetch live
                bidderId = await _api.GetMyUserIdAsync(token, ct);

                // save for future calls
                tokenRow.FreelancerUserId = bidderId;
                await _token.UpsertAsync(tokenRow, ct); // or update method
            }
            else
            {
                bidderId = tokenRow.FreelancerUserId.Value;
            }

            //var bidderId = tokenRow.FreelancerUserId.Value;


            // Common Freelancer pattern: POST /projects/0.1/projects/{project_id}/bids/
            //var path = $"projects/0.1/projects/{projectId}/bids/";
            var path = "projects/0.1/bids/";
            var body = new
            {
                project_id = projectId,
                bidder_id = bidderId,
                amount = amount,
                period = periodDays,
                description = proposal,
                milestone_percentage = milestonePercentage
                // Some setups also need bidder_id; if your API requires it, add it here.
            };

            using var doc = await _api.PostJsonAsync(path, token, body, ct);

            // Usually: { result: { id: <bidId> } }
            long bidId = 0;

            if (doc.RootElement.TryGetProperty("result", out var r))
            {
                if (r.TryGetProperty("id", out var idEl) && idEl.ValueKind == JsonValueKind.Number)
                    bidId = idEl.GetInt64();
                else if (r.TryGetProperty("bid_id", out var bidIdEl) && bidIdEl.ValueKind == JsonValueKind.Number)
                    bidId = bidIdEl.GetInt64();
            }

            //if (doc.RootElement.TryGetProperty("result", out var r) && r.TryGetProperty("id", out var idEl))
            //    bidId = idEl.GetInt64();

            return (bidId, doc.RootElement.GetRawText());
        }


        // ✅ required by interface
        public Task RunOnceAsync(CancellationToken ct)
        {
            // TODO: implement orchestration:
            // 1) fetch projects (service)
            // 2) filter projects not already bid (biddrafts unique ProjectId)
            // 3) generate AI bid (IBidService.GenerateBidAsync)
            // 4) place bid (PlaceBidAsync)
            // 5) update biddrafts status + FreelancerBidId
            return Task.CompletedTask;
        }
    }
}
