using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from a configuration item edition.
    /// </summary>
    internal class ConfigurationItemEditionResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from a configuration item edition.
        /// </summary>
        public ConfigurationItemEditionResolver(UnitOfWork unitOfWork)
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
            var configurationItemEdition = UnitOfWork.GetRepository<ConfigurationItemEdition>().Get(sourceObjectId);
            return configurationItemEdition.ConfigurationItem.Group;
        }
    }
}
