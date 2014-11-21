using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the Notification model
    /// </summary>
    public class NotificationRepository : EntityFrameworkRepositoryBase<Notification, int>, INotificationRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public NotificationRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
