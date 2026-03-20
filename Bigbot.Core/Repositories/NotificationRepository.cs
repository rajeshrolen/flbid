
using Bigbot.Core.DBModels;
using Bigbot.Core.Interface;

namespace Bigbot.Core.Repositories;

public class NotificationRepository : GenericRepository<Notification, int>, INotificationRepository
{
    public NotificationRepository(BigbotContext context) : base(context)
    {
    }
}
