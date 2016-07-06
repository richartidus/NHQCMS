using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Filters.GroupResolver
{
    /// <summary>
    /// Interface that <see cref="Group"/> resolvers must implement.
    /// </summary>
    internal interface IGroupResolver
    {
        /// <summary>
        /// Resolves the <see cref="Group"/> from the passed source object database ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the source domain model object.</param>
        /// <returns><see cref="Group"/> associated with the passed ID.</returns>
        Group GetGroup(int sourceObjectId);
    }
}
