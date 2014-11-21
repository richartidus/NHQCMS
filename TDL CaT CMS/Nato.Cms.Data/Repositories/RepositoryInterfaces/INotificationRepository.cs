using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.Interfaces
{
    /// <summary>
    /// Additional functionality that repository must implement over a <see cref="IBasicRepository"/>
    /// </summary>
    public interface INotificationRepository : IBasicRepository<Notification, int> { }
}
