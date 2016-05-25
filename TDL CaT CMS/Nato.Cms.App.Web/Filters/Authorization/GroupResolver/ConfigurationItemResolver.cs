using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from a configuration item.
    /// </summary>
    internal class ConfigurationItemResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from a configuration item.
        /// </summary>
        public ConfigurationItemResolver(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Resolves the group from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the group from.</param>
        /// <returns>Group associated with the object.</returns>
        public override Group GetGroup(int sourceObjectId)
        {
            var configurationItem = UnitOfWork.GetRepository<ConfigurationItem>().Get(sourceObjectId);
            return configurationItem.Group;
        }
    }
}
