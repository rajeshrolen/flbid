
using Bigbot.Core.Interface;

namespace Bigbot.Core.DBModels;

public interface IBidRepository : IGenericRepository<Bid, int>
{
    Task<List<Bid>> GetUserBidsAsync(int userId);
    Task<int> GetBidCountAsync(int userId);
    Task<Bid> PlaceBidAsync(Bid bid);
}
