namespace Bigbot.Infrastructure.Interfaces;

public interface IAutoBiddingService
{
    Task ProcessAutoBiddingAsync();
    Task RunAutoBiddingForUserAsync(int userId);
}
