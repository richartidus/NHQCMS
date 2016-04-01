using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Models.Domain;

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
            return repository.Get(u => u.Accounts.Any(a => a.Activated));
        }

        /// <summary>
        /// Retrieve and return the current user that is logged in, by providing the username currently being used.
        /// </summary>
        /// <param name="repository">Repository containing user entities.</param>
        /// <param name="userName">Currently used username.</param>
        /// <returns>User that is currently logged in.</returns>
        public static User GetCurrentUserByUsername(this GenericRepository<User> repository, string userName)
        {
            var currentUser = repository.Get(user => string.Equals(user.Email, userName, System.StringComparison.InvariantCultureIgnoreCase))
                .FirstOrDefault();

            return currentUser;
        }
    }
}
