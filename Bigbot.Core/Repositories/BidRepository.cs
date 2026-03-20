
using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;
using Microsoft.EntityFrameworkCore;

namespace Bigbot.Core.Repositories;

public class BidRepository : GenericRepository<Bid, int>, IBidRepository
{
    public BidRepository(BigbotContext context) : base(context)
    {
    }

    public async Task<List<Bid>> GetUserBidsAsync(int userId)
    {
        return await _dbSet.Where(b => b.UserId == userId)
                           .OrderByDescending(b => b.SubmittedAt)
                           .ToListAsync();
    }

    public async Task<int> GetBidCountAsync(int userId)
    {
        return await _dbSet.CountAsync(b => b.UserId == userId);
    }

    public async Task<Bid> PlaceBidAsync(Bid bid)
    {
        bid.SubmittedAt = DateTime.UtcNow;
        bid.CreatedAt = DateTime.UtcNow;
        bid.UpdatedAt = DateTime.UtcNow;

        await _dbSet.AddAsync(bid);
        await _context.SaveChangesAsync();
        return bid;
    }
}
