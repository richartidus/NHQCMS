using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for working with <see cref="Account"/> entities.
    /// </summary>
    public class AccountService : BaseDbEntityService<Account>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccountService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        public AccountService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes an <see cref="Account"/> from the repository.
        /// </summary>
        /// <param name="account"><see cref="Account"/> to delete.</param>
        public void Delete(Account account)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            UnitOfWork.GetRepository<Account>().Delete(account.Id);
        }
    }
}
