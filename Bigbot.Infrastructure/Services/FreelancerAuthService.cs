using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;
using Bigbot.Infrastructure.HttpClients;
using Bigbot.Infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Bigbot.Infrastructure.Services
{
    public class FreelancerAuthService : IFreelancerAuthService
    {
        private readonly IConfiguration _cfg;
        private readonly IFreelancerTokenRepository _tokenRepo;
        private readonly HttpClient _http; // plain http for token endpoint
        private readonly FreelancerApiClient _api;

        public FreelancerAuthService(IConfiguration cfg, IFreelancerTokenRepository tokenRepo, IHttpClientFactory httpFactory, FreelancerApiClient api)
        {
            _cfg = cfg;
            _tokenRepo = tokenRepo;
            _http = httpFactory.CreateClient("FreelancerAuth");
            _api = api;
        }

        public string BuildAuthorizeUrl(string appUserId)
        {
            var authorize = _cfg["Freelancer:AuthAuthorizeUrl"]!;
            var clientId = _cfg["Freelancer:ClientId"]!;
            var redirect = Uri.EscapeDataString(_cfg["Freelancer:RedirectUri"]!);
            var state = Uri.EscapeDataString(appUserId);

            // Scopes depend on your Freelancer app permissions.
            // Keep it configurable; example includes read projects + place bids.
            var scope = Uri.EscapeDataString("read_projects place_bids");

            return $"{authorize}?response_type=code&client_id={clientId}&redirect_uri={redirect}&scope={scope}&state={state}";
        }

        public async Task HandleCallbackAsync(string appUserId, string code, CancellationToken ct)
        {
            var tokenUrl = _cfg["Freelancer:AuthTokenUrl"]!;
            var clientId = _cfg["Freelancer:ClientId"]!;
            var clientSecret = _cfg["Freelancer:ClientSecret"]!;
            var redirect = _cfg["Freelancer:RedirectUri"]!;

            var form = new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["code"] = code,
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["redirect_uri"] = redirect
            };

            using var res = await _http.PostAsync(tokenUrl, new FormUrlEncodedContent(form), ct);
            res.EnsureSuccessStatusCode();

            var json = await res.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);

            var accessToken = doc.RootElement.GetProperty("access_token").GetString()!;
            var refreshToken = doc.RootElement.TryGetProperty("refresh_token", out var rt) ? rt.GetString() : null;
            var expiresIn = doc.RootElement.TryGetProperty("expires_in", out var ei) ? ei.GetInt32() : 3600;

            //  Use DateTime.UtcNow for MySQL DATETIME/TIMESTAMP columns
            var expiresAtUtc = DateTime.UtcNow.AddSeconds(Math.Max(0, expiresIn - 60));


            // ✅ NEW: fetch "bidder_id" (freelancer user id) using access token
            long freelancerUserId = 0;
            try
            {
                freelancerUserId = await _api.GetMyUserIdAsync(accessToken, ct);
            }
            catch
            {
                // Optional: keep 0 if call fails; bidding will fail later until resolved
                // You can also throw here if you want to enforce it.
            }

            await _tokenRepo.UpsertAsync(new Freelancerauthtoken
            {
                AppUserId = appUserId,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAtUtc = expiresAtUtc,
                FreelancerUserId = freelancerUserId,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            }, ct);
        }


        public async Task<string> GetValidAccessTokenAsync(string appUserId, CancellationToken ct)
        {
            var token = await _tokenRepo.GetByAppUserIdAsync(appUserId, ct)
                ?? throw new InvalidOperationException("Freelancer not connected.");

            if (token.ExpiresAtUtc > DateTime.UtcNow.AddMinutes(1))
                return token.AccessToken;

            if (string.IsNullOrWhiteSpace(token.RefreshToken))
                return token.AccessToken; // fallback

            // Refresh flow (if enabled for your app)
            var tokenUrl = _cfg["Freelancer:AuthTokenUrl"]!;
            var clientId = _cfg["Freelancer:ClientId"]!;
            var clientSecret = _cfg["Freelancer:ClientSecret"]!;

            var form = new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = token.RefreshToken!,
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret
            };

            using var req = new HttpRequestMessage(HttpMethod.Post, tokenUrl)
            {
                Content = new FormUrlEncodedContent(form)
            };

            using var res = await _http.SendAsync(req, ct);
            res.EnsureSuccessStatusCode();

            var json = await res.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);

            token.AccessToken = doc.RootElement.GetProperty("access_token").GetString()!;
            token.RefreshToken = doc.RootElement.TryGetProperty("refresh_token", out var rt) ? rt.GetString() : token.RefreshToken;
            var expiresIn = doc.RootElement.TryGetProperty("expires_in", out var ei) ? ei.GetInt32() : 3600;
            token.ExpiresAtUtc = DateTime.UtcNow.AddSeconds(Math.Max(0, expiresIn - 60));

            token.UpdatedAtUtc = DateTime.UtcNow;
            await _tokenRepo.UpsertAsync(token, ct);
            return token.AccessToken;
         }

        public async Task<long> GetFreelancerUserIdAsync(string appUserId, CancellationToken ct)
        {
            var token = await _tokenRepo.GetByAppUserIdAsync(appUserId, ct)
                ?? throw new InvalidOperationException("Freelancer not connected.");

            if (token.FreelancerUserId.HasValue) return token.FreelancerUserId.Value;

            // You can fetch "self" from Freelancer API (SDK exposes get_self / get_self_user_id) :contentReference[oaicite:9]{index=9}
            // Keep endpoint configurable if needed; common pattern:
            // GET /users/0.1/self
            // For now, return 0 and fill after implementing self endpoint on your environment.
            return 0;
        }

    }
}
