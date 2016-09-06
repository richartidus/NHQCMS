using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.UserResolver
{
    /// <summary>
    /// Base class that user resolvers need to inherit from.
    /// </summary>
    internal abstract class BaseUserResolver
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseUserResolver"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use when resolving <see cref="User"/> from data store.</param>
        protected BaseUserResolver(UnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets the unit of work to use for database access.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Resolves the <see cref="User"/> from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the <see cref="User"/> from.</param>
        /// <returns><see cref="User"/> associated with the object.</returns>
        public abstract User GetUser(int sourceObjectId);
    }
}
