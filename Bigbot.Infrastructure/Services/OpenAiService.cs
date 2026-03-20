using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Bigbot.Infrastructure.Interfaces;
using Bigbot.Infrastructure.CustomModal.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Bigbot.Infrastructure.Services;

public class OpenAiService : IOpenAiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OpenAiService> _logger;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly int _maxTokens;
    private readonly double _temperature;

    public OpenAiService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<OpenAiService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _apiKey = _configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key not configured");
        _model = _configuration["OpenAI:Model"] ?? "gpt-4";
        _maxTokens = int.Parse(_configuration["OpenAI:MaxTokens"] ?? "1000");
        _temperature = double.Parse(_configuration["OpenAI:Temperature"] ?? "0.7");

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<string> GenerateBidProposalAsync(
        FreelancerProjectDetails project,
        UserProfile user,
        UserSettings settings)
    {
        try
        {
            var prompt = BuildProposalPrompt(project, user, settings);
            var response = await CallOpenAiAsync(prompt);
            return response.Trim();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating bid proposal");
            return GenerateFallbackProposal(project, user);
        }
    }

    public async Task<decimal> SuggestBidAmountAsync(
        FreelancerProjectDetails project,
        UserProfile user)
    {
        try
        {
            var prompt = $@"Analyze this project and suggest an optimal bid amount.

PROJECT:
Title: {project.Title}
Budget Range: {project.Currency} {project.BudgetMin} - {project.BudgetMax}
Description: {project.Description.Substring(0, Math.Min(500, project.Description.Length))}
Required Skills: {string.Join(", ", project.Jobs.Select(j => j.Name))}

FREELANCER:
Hourly Rate: ${user.HourlyRate ?? 0}
Experience: {user.Skills.Count} skills

Suggest a competitive bid amount within the budget range. Respond with ONLY the number, no currency symbol or text.";

            var response = await CallOpenAiAsync(prompt, maxTokens: 50);
            if (decimal.TryParse(response.Trim().Replace("$", "").Replace(",", ""), out var amount))
            {
                // Ensure amount is within budget range
                if (project.BudgetMin.HasValue && amount < project.BudgetMin.Value)
                    amount = project.BudgetMin.Value;
                if (project.BudgetMax.HasValue && amount > project.BudgetMax.Value)
                    amount = project.BudgetMax.Value;

                return amount;
            }

            // Fallback: use mid-point of budget range
            if (project.BudgetMin.HasValue && project.BudgetMax.HasValue)
                return (project.BudgetMin.Value + project.BudgetMax.Value) / 2;
            if (project.BudgetMin.HasValue)
                return project.BudgetMin.Value;
            if (project.BudgetMax.HasValue)
                return project.BudgetMax.Value;

            return 500; // Default fallback
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error suggesting bid amount");
            return project.BudgetMin ?? 500;
        }
    }

    public async Task<int> CalculateMatchScoreAsync(
        FreelancerProjectDetails project,
        List<string> userSkills)
    {
        try
        {
            var projectSkills = project.Jobs.Select(j => j.Name.ToLower()).ToList();
            var userSkillsLower = userSkills.Select(s => s.ToLower()).ToList();

            var matchingSkills = projectSkills.Count(skill => userSkillsLower.Contains(skill));
            var matchPercentage = projectSkills.Count > 0 
                ? (matchingSkills * 100) / projectSkills.Count 
                : 0;

            // Use AI for more nuanced scoring
            var prompt = $@"Rate how well this freelancer matches the project (0-100).

Project Skills: {string.Join(", ", projectSkills)}
Freelancer Skills: {string.Join(", ", userSkillsLower)}
Matching Skills: {matchingSkills}/{projectSkills.Count}

Consider skill relevance and experience. Respond with ONLY a number 0-100.";

            var response = await CallOpenAiAsync(prompt, maxTokens: 10);
            if (int.TryParse(response.Trim(), out var score) && score >= 0 && score <= 100)
                return score;

            return matchPercentage;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating match score");
            return 50; // Default fallback
        }
    }

    public bool DoesProjectMatchFilters(
        FreelancerProjectDetails project,
        UserSettings settings,
        List<string> userSkills)
    {
        // Budget check
        if (settings.MinBudget.HasValue && project.BudgetMax.HasValue && project.BudgetMax < settings.MinBudget.Value)
            return false;
        if (settings.MaxBudget.HasValue && project.BudgetMin.HasValue && project.BudgetMin > settings.MaxBudget.Value)
            return false;

        // Client rating check
        if (settings.MinClientRating.HasValue && project.Owner?.Rating.HasValue == true)
        {
            if (project.Owner.Rating < settings.MinClientRating.Value)
                return false;
        }

        // Payment verification check
        if (settings.OnlyPaymentVerified && project.Owner?.PaymentVerified != true)
            return false;

        // Client reviews check
        if (settings.MinClientReviews.HasValue && project.Owner?.ReviewCount.HasValue == true)
        {
            if (project.Owner.ReviewCount < settings.MinClientReviews.Value)
                return false;
        }

        // Excluded keywords check
        if (!string.IsNullOrEmpty(settings.ExcludedKeywords))
        {
            var excluded = settings.ExcludedKeywords.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var projectText = $"{project.Title} {project.Description}".ToLower();
            if (excluded.Any(keyword => projectText.Contains(keyword.Trim().ToLower())))
                return false;
        }

        // Required skills check
        if (!string.IsNullOrEmpty(settings.RequiredSkills))
        {
            var required = settings.RequiredSkills.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim().ToLower()).ToList();
            var projectSkills = project.Jobs.Select(j => j.Name.ToLower()).ToList();
            if (!required.Any(skill => projectSkills.Contains(skill)))
                return false;
        }

        return true;
    }

    private string BuildProposalPrompt(
        FreelancerProjectDetails project,
        UserProfile user,
        UserSettings settings)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Write a compelling freelance bid proposal for the following project.");
        sb.AppendLine();
        sb.AppendLine("PROJECT DETAILS:");
        sb.AppendLine($"Title: {project.Title}");
        sb.AppendLine($"Budget: {project.Currency} {project.BudgetMin} - {project.BudgetMax}");
        sb.AppendLine($"Description: {project.Description}");
        sb.AppendLine($"Required Skills: {string.Join(", ", project.Jobs.Select(j => j.Name))}");
        sb.AppendLine();
        sb.AppendLine("CLIENT INFORMATION:");
        if (project.Owner != null)
        {
            sb.AppendLine($"Name: {project.Owner.Username}");
            if (!string.IsNullOrEmpty(project.Owner.Country))
                sb.AppendLine($"Country: {project.Owner.Country}");
            if (project.Owner.Rating.HasValue)
                sb.AppendLine($"Rating: {project.Owner.Rating}/5.0");
            if (project.Owner.PaymentVerified == true)
                sb.AppendLine("Payment Verified: Yes");
        }
        sb.AppendLine();
        sb.AppendLine("FREELANCER PROFILE:");
        if (!string.IsNullOrEmpty(settings.ExperienceSummary))
            sb.AppendLine(settings.ExperienceSummary);
        else
            sb.AppendLine($"I am a professional freelancer with experience in {string.Join(", ", user.Skills)}.");
        
        if (user.HourlyRate.HasValue)
            sb.AppendLine($"Hourly Rate: ${user.HourlyRate}");
        
        if (!string.IsNullOrEmpty(settings.PortfolioLinks))
            sb.AppendLine($"Portfolio: {settings.PortfolioLinks}");
        sb.AppendLine();
        sb.AppendLine("WRITING INSTRUCTIONS:");
        sb.AppendLine($"- Tone: {settings.ProposalTone ?? "Professional"}");
        sb.AppendLine("- Length: 150-250 words");
        sb.AppendLine("- Address client's specific needs");
        sb.AppendLine("- Highlight relevant experience");
        sb.AppendLine("- Include clear call to action");
        
        if (!string.IsNullOrEmpty(settings.CustomAiInstructions))
            sb.AppendLine($"- {settings.CustomAiInstructions}");
        
        sb.AppendLine();
        sb.AppendLine("Write the bid proposal now:");

        return sb.ToString();
    }

    private async Task<string> CallOpenAiAsync(string prompt, int? maxTokens = null)
    {
        var requestBody = new
        {
            model = _model,
            messages = new[]
            {
                new { role = "user", content = prompt }
            },
            max_tokens = maxTokens ?? _maxTokens,
            temperature = _temperature
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<OpenAiResponse>(responseContent);
        return result?.Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty;
    }

    private string GenerateFallbackProposal(
        FreelancerProjectDetails project,
        UserProfile user)
    {
        return $@"Dear Client,

I am interested in your project ""{project.Title}"".

I have experience with {string.Join(", ", user.Skills.Take(3))} and believe I can help you achieve your goals.

Please let me know if you'd like to discuss this project further.

Best regards";
    }
}

public class OpenAiResponse
{
    public List<OpenAiChoice>? Choices { get; set; }
}

public class OpenAiChoice
{
    public OpenAiMessage? Message { get; set; }
}

public class OpenAiMessage
{
    public string? Content { get; set; }
}
