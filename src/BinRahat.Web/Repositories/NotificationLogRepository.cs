using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Repositories.Interfaces;

namespace BinRahat.Web.Repositories;

public class NotificationLogRepository(ApplicationDbContext context) : GenericRepository<NotificationLog>(context), INotificationLogRepository
{
}
