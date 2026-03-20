using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bigbot.Core.Interface;
using Bigbot.Infrastructure.CustomModal.Models;
using Bigbot.Infrastructure.HttpClients;
using Bigbot.Infrastructure.Interfaces;
using Bigbot.Core.DBModels;

namespace Bigbot.Infrastructure.Services
{
    public class FreelancerProjectService : IFreelancerProjectService
    {
        private readonly IFreelancerAuthService _auth;
        private readonly FreelancerApiClient _api;
        private readonly IFreelancerProjectRepository _repo;

        public FreelancerProjectService(IFreelancerAuthService auth, FreelancerApiClient api, IFreelancerProjectRepository repo)
        {
            _auth = auth;
            _api = api;
            _repo = repo;
        }

        public async Task<IReadOnlyList<FreelancerProjectDto>> SearchActiveProjectsAsync(
        string appUserId, string keyword, int limit, CancellationToken ct)
        {
            var token = await _auth.GetValidAccessTokenAsync(appUserId, ct);

            var path = $"/projects/0.1/projects/active/?query={Uri.EscapeDataString(keyword)}&limit={limit}";
            using var doc = await _api.GetAsync(path, token, ct);

            var projectsEl = doc.RootElement.GetProperty("result").GetProperty("projects");

            var dtos = new List<FreelancerProjectDto>();
            var entities = new List<Freelancerproject>();

            foreach (var p in projectsEl.EnumerateArray())
            {
                var id = p.GetProperty("id").GetInt64();
                var title = p.GetProperty("title").GetString() ?? "";
                var desc = p.TryGetProperty("description", out var d) ? d.GetString() : null;
                var seo = p.TryGetProperty("seo_url", out var s) ? s.GetString() : null;

                decimal? min = null; decimal? max = null; string? currency = null;
                if (p.TryGetProperty("budget", out var b))
                {
                    min = b.TryGetProperty("minimum", out var mn) ? mn.GetDecimal() : null;
                    max = b.TryGetProperty("maximum", out var mx) ? mx.GetDecimal() : null;
                    if (b.TryGetProperty("currency", out var c) && c.TryGetProperty("code", out var cc))
                        currency = cc.GetString();
                }

                dtos.Add(new FreelancerProjectDto
                {
                    ProjectId = id,
                    Title = title,
                    Description = desc,
                    SeoUrl = seo,
                    BudgetMin = min,
                    BudgetMax = max,
                    CurrencyCode = currency
                });

                entities.Add(new Freelancerproject
                {
                    ProjectId = id,
                    Title = title,
                    Description = desc,
                    SeoUrl = seo,
                    BudgetMin = min,
                    BudgetMax = max,
                    CurrencyCode = currency,
                    LastSeenUtc = DateTime.UtcNow
                });
            }

            await _repo.UpsertManyAsync(entities, ct);
            return dtos;
        }

    }
}
