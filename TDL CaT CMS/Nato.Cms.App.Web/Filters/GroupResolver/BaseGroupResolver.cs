using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.GroupResolver
{
    /// <summary>
    /// Base class that group resolvers need to inherit from.
    /// </summary>
    internal abstract class BaseGroupResolver : IGroupResolver
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseGroupResolver"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use when resolving <see cref="Group"/> from database.</param>
        protected BaseGroupResolver(UnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets the unit of work to use for database access.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Resolves the <see cref="Group"/> from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the <see cref="Group"/> from.</param>
        /// <returns><see cref="Group"/> associated with the object.</returns>
        public abstract Group GetGroup(int sourceObjectId);
    }
}
