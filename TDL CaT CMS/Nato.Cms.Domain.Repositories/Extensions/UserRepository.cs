using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="GenericRepository{TEntity}"/> of type <see cref="User"/>
    /// </summary>
    public static class UserRepository
    {
        /// <summary>
        /// Gets all users that have been activated within the system
        /// </summary>
        /// <param name="repository">Repository containing user entities.</param>
        /// <returns>All users that have been activated within the system.</returns>
        public static IEnumerable<User> GetAllActiveUsers(this GenericRepository<User> repository)
        {
            return repository.Get().Where(user => user.Accounts.Any(account => account.Status == AccountStatus.Activated));
        }

        /// <summary>
        /// Retrieve and return the user by providing the username currently being used.
        /// </summary>
        /// <param name="repository">Repository containing user entities.</param>
        /// <param name="userName">Currently used username.</param>
        /// <returns>User that matches the username provided.</returns>
        public static User GetByUsername(this GenericRepository<User> repository, string userName)
        {
            var currentUser = repository.Get(user => user.Email.ToLower() == userName.ToLower())
                .FirstOrDefault();

            return currentUser;
        }

        /// <summary>
        /// Retrieves all super users within the system.
        /// </summary>
        /// <param name="repository">Repository containing user entities.</param>
        /// <returns>All super users.</returns>
        public static IEnumerable<User> GetSuperUsers(this GenericRepository<User> repository)
        {
            return repository.Get(user => user.SuperUser);
        }
    }
}
