using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.App.Web.Filters.UserResolver
{
    /// <summary>
    /// Gets the <see cref="User"/> from an <see cref="Account"/>.
    /// </summary>
    internal class AccountResolver : BaseUserResolver
    {
        /// <summary>
        /// Service to use when working with <see cref="Account"/> entities.
        /// </summary>
        private readonly AccountService _accountService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountResolver"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use when resolving <see cref="User"/> from data store.</param>
        public AccountResolver(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _accountService = new AccountService(unitOfWork);
        }

        /// <summary>
        /// Resolves the <see cref="User"/> from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the <see cref="User"/> from.</param>
        /// <returns><see cref="User"/> associated with the object.</returns>
        public override User GetUser(int sourceObjectId)
        {
            var account = _accountService.Get(sourceObjectId);
            return account.User;
        }
    }
}
