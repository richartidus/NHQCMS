using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface for services that interact with <see cref="User"/> objects.
    /// </summary>
    public interface IUserService : IBaseDbEntityService<User>
    {
        /// <summary>
        /// Produces a query to search the <see cref="User.DisplayName"/> property of active <see cref="User"/>s.
        /// </summary>
        /// <param name="searchTerms">Search term(s) to look for (space delimited).</param>
        /// <returns>Query with filter.</returns>
        IQueryable<User> SearchUsers(string searchTerms);

        /// <summary>
        /// Produces a query to search the <see cref="User.DisplayName"/> property of active <see cref="User"/>s with
        /// the <see cref="Statuses.NATO"/> status.
        /// </summary>
        /// <param name="searchTerms">Search term(s) to look for (space delimited).</param>
        /// <returns>Query with filter.</returns>
        IQueryable<User> SearchNatoUsers(string searchTerms);
    }
}