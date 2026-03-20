using Bigbot.Core.Interface;
using Bigbot.Infrastructure.Interfaces;
using Bigbot.Infrastructure.CustomModal.Models;
using Bigbot.Core.DBModels;
using Microsoft.EntityFrameworkCore;
using Bigbot.Infrastructure.HttpClients;
using Microsoft.Extensions.Configuration;
using System.Text.Json;



namespace Bigbot.Infrastructure.Services;

public class BidService : IBidService
{
    private readonly IBidRepository _bidRepository;
    private readonly GeminiClient _gemini;
    private readonly IConfiguration _cfg;


    public BidService(IBidRepository bidRepository, GeminiClient gemini, IConfiguration cfg)
    {
        _bidRepository = bidRepository;
        _gemini = gemini;
        _cfg = cfg;
    }

    public async Task<BidDto> CreateBidAsync(BidDto bid)
    {
        var entity = new Bid
        {
            UserId = bid.UserId,
            ProjectId = bid.ProjectId,
            ExternalBidId = bid.ExternalBidId,
            BidAmount = bid.BidAmount,
            Currency = bid.Currency,
            DeliveryDays = bid.DeliveryDays,
            Proposal = bid.Proposal,
            IsAiGenerated = bid.IsAiGenerated,
            IsSealed = bid.IsSealed,
            IsAutoBid = bid.IsAutoBid,
            Status = bid.Status
        };

        await _bidRepository.PlaceBidAsync(entity);

        return MapToDto(entity);
    }

    public async Task<BidDto?> GetBidByIdAsync(int bidId)
    {
        var entity = await _bidRepository.GetByIdAsync(bidId);
        if (entity == null) return null;

        return MapToDto(entity);
    }

    public async Task<List<BidDto>> GetUserBidsAsync(int userId)
    {
        var DBModels = await _bidRepository.GetUserBidsAsync(userId);
        return DBModels.Select(MapToDto).ToList();
    }

    public async Task<int> GetBidsCountTodayAsync(int userId)
    {
        var today = DateTime.UtcNow.Date;
        return await _bidRepository.Query()
            .CountAsync(b => b.UserId == userId && b.SubmittedAt >= today);
    }

    public async Task<int> GetBidsCountThisHourAsync(int userId)
    {
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        return await _bidRepository.Query()
            .CountAsync(b => b.UserId == userId && b.SubmittedAt >= oneHourAgo);
    }

    private BidDto MapToDto(Bid entity)
    {
        return new BidDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            ProjectId = entity.ProjectId,
            ExternalBidId = entity.ExternalBidId,
            BidAmount = entity.BidAmount,
            Currency = entity.Currency,
            DeliveryDays = entity.DeliveryDays,
            Proposal = entity.Proposal,
            IsAiGenerated = (bool)entity.IsAiGenerated,
            IsSealed = (bool)entity.IsSealed,
            IsAutoBid = (bool)entity.IsAutoBid,
            Status = entity.Status,
            SubmittedAt = entity.SubmittedAt
        };
    }

    public async Task<AiBidResult> GenerateBidAsync(FreelancerProjectDto project, CancellationToken ct)
    {
        //  var model = _cfg["OpenAI:Model"] ?? "gpt-4o-mini";

        // Ask for STRICT JSON so parsing is reliable
        var prompt = $@"
Return ONLY raw JSON.
Do NOT use markdown.
Do NOT wrap in triple backticks.
Do NOT add any explanation.

Return exactly:
{{""proposalText"":""..."",""amount"":0,""periodDays"":0}}

Project:
Title: {project.Title}
Description: {project.Description}
BudgetMin: {project.BudgetMin}
BudgetMax: {project.BudgetMax}
Currency: {project.CurrencyCode}

- proposalText under 1500 characters...
";
        //var payload = new
        //{
        //    model,
        //    input = prompt
        //};

        var output = await _gemini.GenerateBidJsonAsync( prompt, ct);

        // output is JSON text (we forced it)
        using var doc = JsonDocument.Parse(output);
        return new AiBidResult
        {
            ProposalText = doc.RootElement.GetProperty("proposalText").GetString() ?? "",
            Amount = doc.RootElement.GetProperty("amount").GetDecimal(),
            PeriodDays = doc.RootElement.GetProperty("periodDays").GetInt32()
        };
    }


}
