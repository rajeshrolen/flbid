using Bigbot.Core.DBModels;
using Bigbot.Infrastructure.CustomModal.Models;

namespace Bigbot.Infrastructure.Interfaces;

public interface IBidService
{
    Task<BidDto> CreateBidAsync(BidDto bid);
    Task<BidDto?> GetBidByIdAsync(int bidId);
    Task<List<BidDto>> GetUserBidsAsync(int userId);
    Task<int> GetBidsCountTodayAsync(int userId);
    Task<int> GetBidsCountThisHourAsync(int userId);
    // Task CreateBidAsync(Bid bid);

    Task<AiBidResult> GenerateBidAsync(FreelancerProjectDto project, CancellationToken ct);
}
