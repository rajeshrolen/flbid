using System.Net.Http.Headers;
using System.Text.Json;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.EntityFrameworkCore;
using Bigbot.Infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Bigbot.Infrastructure.Services;

public class FreelancerApiService : IFreelancerApiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<FreelancerApiService> _logger;
    private readonly string _baseUrl;
    private readonly string _apiVersion;

    public FreelancerApiService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<FreelancerApiService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _baseUrl = _configuration["FreelancerAPI:BaseUrl"] ?? "https://www.freelancer.com/api";
        _apiVersion = _configuration["FreelancerAPI:ApiVersion"] ?? "0.1";
    }

    private void SetAuthHeaders(string token)
    {
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("freelancer-oauth-v1", token);
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<FreelancerUserResponse?> GetUserProfileAsync(string token)
    {
        try
        {
            SetAuthHeaders(token);
            var response = await _httpClient.GetAsync($"{_baseUrl}/users/{_apiVersion}/self/");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<FreelancerUserResponse>(content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user profile");
            return null;
        }
    }

    public async Task<List<FreelancerProjectModal>> SearchProjectsAsync(
        string token,
        string[]? skills = null,
        decimal? minBudget = null,
        decimal? maxBudget = null,
        string[]? countries = null,
        int limit = 50)
    {
        try
        {
            SetAuthHeaders(token);
            var queryParams = new List<string>
            {
                $"limit={limit}"
            };

            if (skills != null && skills.Length > 0)
            {
                foreach (var skill in skills)
                {
                    queryParams.Add($"jobs[]={Uri.EscapeDataString(skill)}");
                }
            }

            if (minBudget.HasValue)
                queryParams.Add($"min_avg_price={minBudget.Value}");

            if (maxBudget.HasValue)
                queryParams.Add($"max_avg_price={maxBudget.Value}");

            if (countries != null && countries.Length > 0)
            {
                foreach (var country in countries)
                {
                    queryParams.Add($"countries[]={Uri.EscapeDataString(country)}");
                }
            }

            var url = $"{_baseUrl}/projects/{_apiVersion}/projects/active/?{string.Join("&", queryParams)}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<FreelancerProjectsResponse>(content);
            return result?.Result ?? new List<FreelancerProjectModal>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching projects");
            return new List<FreelancerProjectModal>();
        }
    }

    public async Task<FreelancerProjectDetails?> GetProjectDetailsAsync(string token, string projectId)
    {
        try
        {
            SetAuthHeaders(token);
            var response = await _httpClient.GetAsync($"{_baseUrl}/projects/{_apiVersion}/projects/{projectId}/");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<FreelancerProjectDetailsResponse>(content);
            return result?.Result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting project details for project {ProjectId}", projectId);
            return null;
        }
    }

    public async Task<FreelancerBidResponse?> PlaceBidAsync(
        string token,
        string projectId,
        decimal bidAmount,
        int periodDays,
        string description,
        bool isSealed = false)
    {
        try
        {
            SetAuthHeaders(token);
            var requestBody = new
            {
                project_id = int.Parse(projectId),
                bidder_id = 0,
                amount = bidAmount,
                period = periodDays,
                description = description,
                milestone_percentage = 100,
                @sealed = isSealed
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/projects/{_apiVersion}/bids/", content);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<FreelancerBidResponse>(responseContent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error placing bid on project {ProjectId}", projectId);
            return null;
        }
    }

    public async Task<List<FreelancerBid>> GetUserBidsAsync(string token, string? projectId = null)
    {
        try
        {
            SetAuthHeaders(token);
            var url = $"{_baseUrl}/projects/{_apiVersion}/bids/";
            if (!string.IsNullOrEmpty(projectId))
                url += $"?projects[]={projectId}";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<FreelancerBidsResponse>(content);
            return result?.Result ?? new List<FreelancerBid>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user bids");
            return new List<FreelancerBid>();
        }
    }

    public async Task<bool> RetractBidAsync(string token, string bidId)
    {
        try
        {
            SetAuthHeaders(token);
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/projects/{_apiVersion}/bids/{bidId}/");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retracting bid {BidId}", bidId);
            return false;
        }
    }

    public async Task<List<string>> SyncUserSkillsAsync(string token)
    {
        try
        {
            var profile = await GetUserProfileAsync(token);
            // Extract skills from profile - adjust based on actual API response structure
            return new List<string>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing user skills");
            return new List<string>();
        }
    }
}
