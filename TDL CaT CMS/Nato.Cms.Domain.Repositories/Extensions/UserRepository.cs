using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="GenericRepository{TEntity}"/> of type <see cref="User"/>
    /// </summary>
    public static class UserRepository
    {
        /// <summary>
        /// Retrieve and return the user by providing the username currently being used.
        /// </summary>
        /// <param name="repository">Repository containing user entities.</param>
        /// <param name="userName">Currently used username.</param>
        /// <param name="includeArchived">Boolean value indicating whether to include archived entities.</param>
        /// /// <returns>User that matches the username provided.</returns>
        public static User GetByUsername(this GenericRepository<User> repository, string userName, bool includeArchived = false)
        {
            var currentUser = repository.Get(user => user.Email.ToLower() == userName.ToLower(), includeArchived)
                .FirstOrDefault();

            return currentUser;
        }

        /// <summary>
        /// Retrieve and return the user by providing the username currently being used including archived users.
        /// </summary>
        /// <param name="repository">Repository containing user entities.</param>
        /// <param name="userName">Currently used username.</param>
        /// <returns>User that matches the username provided.</returns>
        /// <remarks>
        /// Should only be used if GetByUsername() returned null.
        /// </remarks>
        public static User GetByUsernameWithArchived(this GenericRepository<User> repository, string userName)
        {
            var currentUser = repository.Get(user => user.Email.ToLower() == userName.ToLower(), true)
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
