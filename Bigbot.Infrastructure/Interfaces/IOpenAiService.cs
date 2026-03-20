using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.Infrastructure.Interfaces;

public interface IOpenAiService
{
    Task<string> GenerateBidProposalAsync(
        FreelancerProjectDetails project,
        UserProfile user,
        UserSettings settings);
    Task<decimal> SuggestBidAmountAsync(
        FreelancerProjectDetails project,
        UserProfile user);
    Task<int> CalculateMatchScoreAsync(
        FreelancerProjectDetails project,
        List<string> userSkills);
    bool DoesProjectMatchFilters(
        FreelancerProjectDetails project,
        UserSettings settings,
        List<string> userSkills);
}
