using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.UserResolver
{
    /// <summary>
    /// Gets the <see cref="User"/> from an <see cref="Account"/>.
    /// </summary>
    internal class AccountResolver : BaseUserResolver
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccountResolver"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use when resolving <see cref="User"/> from data store.</param>
        public AccountResolver(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Resolves the <see cref="User"/> from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the <see cref="User"/> from.</param>
        /// <returns><see cref="User"/> associated with the object.</returns>
        public override User GetUser(int sourceObjectId)
        {
            var account = UnitOfWork.GetRepository<Account>().Get(sourceObjectId);
            return account.User;
        }
    }
}
