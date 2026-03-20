using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;
using Bigbot.Core.Repositories;
using Bigbot.Infrastructure.HttpClients;
using Bigbot.Infrastructure.Interfaces;

namespace Bigbot.Infrastructure.Services
{
    public class FreelancerProjectSyncService : IFreelancerProjectSyncService
    {
        private readonly IFreelancerAuthService _auth;
        private readonly FreelancerApiClient _api;
        private readonly IFreelancerProjectRepository _projectsRepo;
        private readonly ISkillRepository _skillRepo;

        public FreelancerProjectSyncService(
        IFreelancerAuthService auth,
        FreelancerApiClient api,
        IFreelancerProjectRepository projectsRepo,
        ISkillRepository skillRepo)
        {
            _auth = auth;
            _api = api;
            _projectsRepo = projectsRepo;
            _skillRepo = skillRepo;
        }

        public async Task<int> SyncNowAsync(string appUserId, int userId, List<int> skillIds, int limit, CancellationToken ct)
        {
            if (skillIds == null || skillIds.Count == 0) return 0;

            // ✅ only fetch the skills the user selected (and only for that user)
            var selectedSkills = await _skillRepo.GetUserSkillsByIdsAsync(userId, skillIds, ct);

            // build query keywords from skill names
            var keywords = selectedSkills
                .Where(s => !string.IsNullOrWhiteSpace(s.SkillName))
                .Select(s => s.SkillName.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (keywords.Count == 0) return 0;

            var token = await _auth.GetValidAccessTokenAsync(appUserId, ct);

            var query = Uri.EscapeDataString(string.Join(" ", keywords));
            if (limit <= 0) limit = 50;
            if (limit > 200) limit = 200;

            var path = $"projects/0.1/projects/active/?query={query}&limit={limit}";

            using var doc = await _api.GetAsync(path, token, ct);

            var entities = new List<Freelancerproject>();



            // NOTE: adjust parsing if your actual response differs
             if (doc.RootElement.TryGetProperty("result", out var result) &&
                result.TryGetProperty("projects", out var projectsEl) &&
                projectsEl.ValueKind == JsonValueKind.Array)
            {
                foreach (var p in projectsEl.EnumerateArray())
                {
                    var projectId = p.GetProperty("id").GetInt64();
                    var title = p.TryGetProperty("title", out var t) ? t.GetString() : null;

                    // seo_url is present in your sample
                    var seoUrl = p.TryGetProperty("seo_url", out var seo) ? seo.GetString() : null;

                    // description is null in your sample, so fallback to preview_description
                    string? desc = null;
                    if (p.TryGetProperty("description", out var d) && d.ValueKind == JsonValueKind.String)
                        desc = d.GetString();

                    if (string.IsNullOrWhiteSpace(desc) &&
                        p.TryGetProperty("preview_description", out var pd) &&
                        pd.ValueKind == JsonValueKind.String)
                    {
                        desc = pd.GetString();
                    }

                    // currency.code is at top-level in your sample
                    string? currencyCode = null;
                    if (p.TryGetProperty("currency", out var cur) && cur.ValueKind == JsonValueKind.Object &&
                        cur.TryGetProperty("code", out var code) && code.ValueKind == JsonValueKind.String)
                    {
                        currencyCode = code.GetString();
                    }

                    // budget.minimum/maximum in your sample
                    decimal? budgetMin = null;
                    decimal? budgetMax = null;

                    if (p.TryGetProperty("budget", out var b) && b.ValueKind == JsonValueKind.Object)
                    {
                        if (b.TryGetProperty("minimum", out var mn) && mn.ValueKind == JsonValueKind.Number)
                            budgetMin = mn.GetDecimal();

                        if (b.TryGetProperty("maximum", out var mx) && mx.ValueKind == JsonValueKind.Number)
                            budgetMax = mx.GetDecimal();
                    }

                    entities.Add(new Freelancerproject
                    {
                        ProjectId = projectId,
                        Title = title ?? "",
                        Description = desc,
                        SeoUrl = seoUrl,
                        BudgetMin = budgetMin,
                        BudgetMax = budgetMax,
                        CurrencyCode = currencyCode,
                        LastSeenUtc = DateTime.UtcNow
                    });
                }
                //var first = projectsEl.EnumerateArray().FirstOrDefault();
                //Console.WriteLine(first.GetRawText());
            }

            if (entities.Count > 0)
                await _projectsRepo.UpsertManyAsync(entities, ct);

            return entities.Count;
        }
    }
}
