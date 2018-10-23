using System;
using System.Collections.Generic;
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
        /// Method for getting a <see cref="User"/> for deletion, uses additional validation to ensure that the user can be deleted.
        /// Throws <see cref="InvalidOperationException"/> if <see cref="User"/> cannot be deleted.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to get for deletion.</param>
        /// <returns>The user to delete.</returns>
        User GetUserToDelete(int id);

        /// <summary>
        /// Method for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="userToDelete">The <see cref="User"/> to delete.</param>
        void DeleteUser(User userToDelete);

        /// <summary>
        /// Produces a query to search the <see cref="User.DisplayName"/> property of active <see cref="User"/>s.
        /// </summary>
        /// <param name="searchTerms">Search term(s) to look for (space delimited).</param>
        /// <returns>Query with filter.</returns>
        IQueryable<User> SearchUsers(string searchTerms);

        /// <summary>
        /// Produces a query to search the <see cref="User.DisplayName"/> property of active <see cref="User"/>s.
        /// </summary>
        /// <param name="searchTerms">Search term(s) to look for (space delimited).</param>
        /// <returns>Query with filter.</returns>
        IEnumerable<User> SearchNhqc3sUsers(string searchTerms);

        /// <summary>
        /// Produces a query to search the <see cref="User.DisplayName"/> property of active <see cref="User"/>s with
        /// the <see cref="Statuses.NATO"/> status.
        /// </summary>
        /// <param name="searchTerms">Search term(s) to look for (space delimited).</param>
        /// <returns>Query with filter.</returns>
        IQueryable<User> SearchNatoUsers(string searchTerms);

        /// <summary>
        /// Produces a query to serach the <see cref="User.DisplayName"/> property of active <see cref="User"/>s,
        /// filtered by a <see cref="Group"/>.
        /// </summary>
        /// <param name="group">Group to search by.</param>
        /// <param name="searchTerms">Search term(s) to look for (space delimited).</param>
        /// <returns>Query with filter.</returns>
        IQueryable<User> SearchUsersInGroup(Group group, string searchTerms);

        /// <summary>
        /// Method for returning a valid list of <see cref="User"/>s.
        /// </summary>
        /// <returns>A valid list of <see cref="User"/>s</returns>
        IQueryable<User> GetValidUsers();
    }
}