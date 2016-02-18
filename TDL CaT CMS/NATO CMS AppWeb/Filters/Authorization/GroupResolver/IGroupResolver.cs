using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Interface that group resolvers must implement.
    /// </summary>
    internal interface IGroupResolver
    {
        /// <summary>
        /// Resolves the group from the passed source object database ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the source domain model object.</param>
        /// <returns>Group associated with the passed ID.</returns>
        Group GetGroup(int sourceObjectId);
    }
}
