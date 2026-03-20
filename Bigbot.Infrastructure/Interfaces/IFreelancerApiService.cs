using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.Infrastructure.Interfaces;

public interface IFreelancerApiService
{
    Task<FreelancerUserResponse?> GetUserProfileAsync(string token);
    Task<List<FreelancerProjectModal>> SearchProjectsAsync(
        string token,
        string[]? skills = null,
        decimal? minBudget = null,
        decimal? maxBudget = null,
        string[]? countries = null,
        int limit = 50);
    Task<FreelancerProjectDetails?> GetProjectDetailsAsync(string token, string projectId);
    Task<FreelancerBidResponse?> PlaceBidAsync(
        string token,
        string projectId,
        decimal bidAmount,
        int periodDays,
        string description,
        bool isSealed = false);
    Task<List<FreelancerBid>> GetUserBidsAsync(string token, string? projectId = null);
    Task<bool> RetractBidAsync(string token, string bidId);
    Task<List<string>> SyncUserSkillsAsync(string token);
}
