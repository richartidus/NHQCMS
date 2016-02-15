using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;


namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="GenericRepository"/> of type <see cref="User"/>
    /// </summary>
    public static class UserRepository
    {
        /// <summary>
        /// Gets all users that have been activated within the system
        /// </summary>
        /// <param name="repository"></param>
        /// <returns></returns>
        public static IEnumerable<User> GetAllActiveUsers(this GenericRepository<User> repository)
        {
            return repository.Get(u => u.Accounts.Any(a => a.Activated));
        }
    }
}
