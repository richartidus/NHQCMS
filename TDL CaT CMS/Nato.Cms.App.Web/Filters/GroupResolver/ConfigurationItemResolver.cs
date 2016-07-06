using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.GroupResolver
{
    /// <summary>
    /// Gets the <see cref="Group"/> from a <see cref="ConfigurationItem"/>.
    /// </summary>
    internal class ConfigurationItemResolver : BaseGroupResolver
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemResolver"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use when resolving <see cref="Group"/> from database.</param>
        public ConfigurationItemResolver(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Resolves the <see cref="Group"/> from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the <see cref="Group"/> from.</param>
        /// <returns><see cref="Group"/> associated with the object.</returns>
        public override Group GetGroup(int sourceObjectId)
        {
            var configurationItem = UnitOfWork.GetRepository<ConfigurationItem>().Get(sourceObjectId);
            return configurationItem.Group;
        }
    }
}
