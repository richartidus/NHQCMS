using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Resolves the Group ID from a value which is already a Group ID.
    /// </summary>
    internal class IdResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from a group ID.
        /// </summary>
        public IdResolver(UnitOfWork unitOfWork)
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
            return UnitOfWork.GetRepository<Group>().Get(sourceObjectId);
        }
    }
}
