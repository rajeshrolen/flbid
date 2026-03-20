using Bigbot.Core.Interface;
using Bigbot.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using Bigbot.Infrastructure.CustomModal.Models;
using Bigbot.Core.DBModels;


namespace Bigbot.Infrastructure.Services;

public class AutoBiddingService : IAutoBiddingService
{
    private readonly IFreelancerApiService _freelancerApi;
    private readonly IOpenAiService _openAi;
    private readonly IBidRepository _bidRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly ISkillRepository _skillRepository;
    private readonly INotificationService _notificationService;
    private readonly ILogger<AutoBiddingService> _logger;

    public AutoBiddingService(
        IFreelancerApiService freelancerApi,
        IOpenAiService openAi,
        IBidRepository bidRepository,
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        ISkillRepository skillRepository,
        INotificationService notificationService,
        ILogger<AutoBiddingService> logger)
    {
        _freelancerApi = freelancerApi;
        _openAi = openAi;
        _bidRepository = bidRepository;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _skillRepository = skillRepository;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task ProcessAutoBiddingAsync()
    {
        _logger.LogInformation("Starting global auto-bidding process...");
        // In a real scenario, this might fetch all users with AutoBiddingEnabled and run for them
    }

    public async Task RunAutoBiddingForUserAsync(int userId)
    {
        try
        {
            var userEntity = await _userRepository.GetByIdWithSettingsAsync(userId);
            if (userEntity == null || userEntity.AutoBiddingEnabled==false || string.IsNullOrEmpty(userEntity.FreelancerOauthToken)) 
            {
                _logger.LogWarning($"Auto-bidding skipped for user {userId}: Not enabled or no token.");
                return;
            }

            // Check credits
            if (userEntity.AiCreditsRemaining <= 0)
            {
                await _notificationService.CreateNotificationAsync(userId, "Auto-Bidding Paused", "You have run out of AI credits.", "Warning");
                return;
            }

            // Fetch user skills
            var userSkills = (await _skillRepository.GetUserSkillsAsync(userId))
                            .Where(s => (bool)s.IsEnabled)
                            .Select(s => s.SkillName)
                            .ToArray();

            if (userSkills.Length == 0) return;

            // Fetch latest projects from Freelancer API using SearchProjectsAsync
            var projects = await _freelancerApi.SearchProjectsAsync(userEntity.FreelancerOauthToken, userSkills);

            foreach (var project in projects)
            {
                // Check if already bid
                var existingProject = await _projectRepository.GetByExternalIdAsync(project.Id.ToString());
                if (existingProject != null)
                {
                    var userBids = await _bidRepository.GetUserBidsAsync(userId);
                    var existingBid = userBids.Any(b => b.ProjectId == existingProject.Id);
                    if (existingBid) continue;
                }

                // Map FreelancerProject to FreelancerProjectDetails (minimal mapping for OpenAI filter check)
                var projectDetails = new FreelancerProjectDetails
                {
                    Id = project.Id,
                    ExternalProjectId = project.Id.ToString(),
                    Title = project.Title,
                    Description = project.Description,
                    BudgetMin = project.BudgetMin,
                    BudgetMax = project.BudgetMax,
                    Currency = project.Currency ?? "USD",
                    Jobs = project.Jobs?.Select(j => new FreelancerJob { Name = j }).ToList() ?? new List<FreelancerJob>()
                };

                // AI Match check
                var settingsDto = new UserSettings
                {
                    MinBudget = userEntity.UserSetting?.MinBudget,
                    MaxBudget = userEntity.UserSetting?.MaxBudget,
                    MinClientRating = (decimal?)userEntity.UserSetting?.MinClientRating,
                    OnlyPaymentVerified = userEntity.UserSetting?.OnlyPaymentVerified ?? false,
                    ExcludedKeywords = userEntity.UserSetting?.ExcludedKeywords,
                    RequiredSkills = userEntity.UserSetting?.RequiredSkills
                };

                if (_openAi.DoesProjectMatchFilters(projectDetails, settingsDto, userSkills.ToList()))
                {
                    _logger.LogInformation($"Match found for project: {project.Title}");
                    
                    // Generate Bid via AI
                    var profileDto = new UserProfile
                    {
                        Skills = userSkills.ToList(),
                        HourlyRate = userEntity.HourlyRate
                    };

                    var proposalText = await _openAi.GenerateBidProposalAsync(projectDetails, profileDto, settingsDto);
                    var amount = await _openAi.SuggestBidAmountAsync(projectDetails, profileDto);

                    // Place Bid on Freelancer.com
                    var bidResponse = await _freelancerApi.PlaceBidAsync(userEntity.FreelancerOauthToken, projectDetails.ExternalProjectId, amount, 7, proposalText);

                    if (bidResponse != null && bidResponse.Result != null)
                    {
                        var externalBidId = bidResponse.Result.BidId.ToString();

                        // Save Project and Bid locally
                        var projectEntity = existingProject;
                        if (projectEntity == null)
                        {
                            projectEntity = new Project
                            {
                                ExternalProjectId = projectDetails.ExternalProjectId,
                                Title = projectDetails.Title,
                                Description = projectDetails.Description,
                                MinBudget = projectDetails.BudgetMin,
                                MaxBudget = projectDetails.BudgetMax,
                                Currency = projectDetails.Currency,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            };
                            await _projectRepository.AddAsync(projectEntity);
                            await _projectRepository.SaveChangesAsync();
                        }

                        var bidEntity = new Bid
                        {
                            UserId = userId,
                            ProjectId = projectEntity.Id,
                            ExternalBidId = externalBidId,
                            BidAmount = amount,
                            Currency = projectDetails.Currency,
                            Proposal = proposalText,
                            IsAiGenerated = true,
                            IsAutoBid = true,
                            Status = "Active",
                            SubmittedAt = DateTime.UtcNow,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        await _bidRepository.AddAsync(bidEntity);
                        
                        // Deduct credit
                        userEntity.AiCreditsRemaining--;
                        _userRepository.Update(userEntity);

                        await _bidRepository.SaveChangesAsync();

                        await _notificationService.CreateNotificationAsync(userId, "Auto-Bid Placed", $"Successfully bid for: {project.Title}", "Success");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error in auto-bidding for user {userId}");
        }
    }
}
