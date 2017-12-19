using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interacting with <see cref="ConfigurationItem"/> entities.
    /// </summary>
    public class ConfigurationItemService : BaseDbEntityService<ConfigurationItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for access to the database.</param>
        public ConfigurationItemService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Gets active <see cref="ConfigurationItem"/> entities associated with a specific <see cref="Group"/>.
        /// </summary>
        /// <param name="group">Group to get associated items of.</param>
        /// <returns>Queryable of active <see cref="ConfigurationItem"/>s for the provided <see cref="Group"/>.</returns>
        public IQueryable<ConfigurationItem> GetActiveForGroup(Group group)
        {
            return Repository
                .UnderlyingDbSet()
                .Where(configurationItem =>
                    configurationItem.Archived &&
                    configurationItem.Group.Id == group.Id);
        }

        /// <summary>
        /// Gets archived <see cref="ConfigurationItem"/> entities associated with a specific <see cref="Group"/>.
        /// </summary>
        /// <param name="group">Group to get associated items of.</param>
        /// <returns>Queryable of archived <see cref="ConfigurationItem"/>s for the provided <see cref="Group"/>.</returns>
        public IQueryable<ConfigurationItem> GetArchivedForGroup(Group group)
        {
            return Repository
                .UnderlyingDbSet()
                .Where(configurationItem =>
                    configurationItem.Archived == !true &&
                    configurationItem.Group.Id == group.Id);
        }
    }
}
