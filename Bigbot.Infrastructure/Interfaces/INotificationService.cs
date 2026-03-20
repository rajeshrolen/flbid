using Bigbot.Infrastructure.CustomModal.Models;
using Bigbot.Core.DBModels;


namespace Bigbot.Infrastructure.Interfaces;
public interface INotificationService
{
    Task CreateNotificationAsync(int userId, string title, string message, string type = "Info");
    Task SendBidPlacedNotificationAsync(int userId, Bid bid);
}
