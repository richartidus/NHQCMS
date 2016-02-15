using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Base class that group resolvers need to inherit from.
    /// </summary>
    internal abstract class BaseGroupResolver : IGroupResolver
    {
        /// <summary>
        /// Unit of Work to use for database access.
        /// </summary>
        protected readonly UnitOfWork UnitOfWork;

        /// <summary>
        /// Creates a base group resolver using the passed Unit of Work.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use when resolving group from database.</param>
        protected BaseGroupResolver(UnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }

        /// <summary>
        /// Resolves the group from the passed source object database ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the source domain model object.</param>
        /// <returns>Group associated with the passed ID.</returns>
        public abstract Group GetGroup(int sourceObjectId);
    }
}
