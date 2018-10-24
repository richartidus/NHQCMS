using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Responsible for retrieving <see cref="User"/> entities.
    /// </summary>
    public class UserService : BaseDbEntityService<User>, IUserService
    {
        /// <summary>
        /// Service for interaction with <see cref="Account"/> entities.
        /// </summary>
        private readonly IAccountService _accountService;

        /// <summary>
        /// Service for interaction with accounts in Extranet and Sharepoint.
        /// </summary>
        private readonly IMembershipService _membershipService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="accountService">Service for interaction with <see cref="Account"/> entities.</param>
        /// <param name="membershipService">Service for interaction with accounts in Extranet and SharePoint.</param>
        public UserService(
            UnitOfWork unitOfWork,
            IAccountService accountService,
            IMembershipService membershipService)
            : base(unitOfWork)
        {
            _accountService = accountService
                ?? throw new ArgumentNullException(nameof(accountService), "Cannot be null.");
            _membershipService = membershipService
                ?? throw new ArgumentNullException(nameof(membershipService), "Cannot be null.");
        }

        /// <summary>
        /// Method for getting a <see cref="User"/> for deletion, uses additional validation to ensure that the user can be deleted.
        /// Throws <see cref="InvalidOperationException"/> if <see cref="User"/> cannot be deleted.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to get for deletion.</param>
        /// <returns>The user to delete.</returns>
        public User GetUserToDelete(int id)
        {
            var user = Get(id);
            if (ValidateUserCanBeDeleted(user) == false)
            {
                throw new InvalidOperationException("This user cannot be deleted.");
            }

            return user;
        }

        /// <summary>
        /// Method for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="userToDelete">The <see cref="User"/> to delete.</param>
        public void DeleteUser(User userToDelete)
        {
            if (userToDelete == null)
            {
                throw new ArgumentNullException(nameof(userToDelete), "Cannot be null.");
            }

            _accountService.DeleteAll(userToDelete);
            Archive(userToDelete);
        }

        /// <summary>
        /// Produces a query to search the <see cref="User.DisplayName"/> property of active <see cref="User"/>s.
        /// </summary>
        /// <param name="searchTerms">Search term(s) to look for (space delimited).</param>
        /// <returns>Query with filter.</returns>
        public IQueryable<User> SearchUsers(string searchTerms)
        {
            return FilterUsersQueryByTerms(searchTerms, GetActiveUsers());
        }

        /// <summary>
        /// Produces a query to search the <see cref="User.DisplayName"/> property of active <see cref="User"/>s.
        /// </summary>
        /// <param name="searchTerms">Search term(s) to look for (space delimited).</param>
        /// <returns>Query with filter.</returns>
        public IEnumerable<User> SearchNhqc3sUsers(string searchTerms)
        {
            // Get users whose name matches the search text.
            var nhqc3sUsers = FilterUsersQueryByTerms(searchTerms, GetActiveUsers()).ToList();

            // Filter out users who aren't NHQ3CS staff.
            nhqc3sUsers = nhqc3sUsers.Where(user => user.IsNatoSupportStaff()).ToList();

            return nhqc3sUsers;
        }

        /// <summary>
        /// Method for returning a valid list of <see cref="User"/>s.
        /// </summary>
        /// <returns>A valid list of <see cref="User"/>s</returns>
        public IQueryable<User> GetValidUsers()
        {
            return GetAll()
                .SelectMany(user => user.Accounts)
                .Where(account => account.Status == AccountStatus.Activated)
                .Select(account => account.User)
                .Distinct();
        }

        /// <summary>
        /// Produces a query to search the <see cref="User.DisplayName"/> property of active <see cref="User"/>s with
        /// the <see cref="Statuses.NATO"/> status.
        /// </summary>
        /// <param name="searchTerms">Search term(s) to look for (space delimited).</param>
        /// <returns>Query with filter.</returns>
        public IQueryable<User> SearchNatoUsers(string searchTerms)
        {
            // Filter search results to only include NATO users.
            return SearchUsers(searchTerms)
                .Where(user => user.Status == Statuses.NATO);
        }

        /// <summary>
        /// Produces a query to serach the <see cref="User.DisplayName"/> property of active <see cref="User"/>s,
        /// filtered by a <see cref="Group"/>.
        /// </summary>
        /// <param name="group">Group to search by.</param>
        /// <param name="searchTerms">Search term(s) to look for (space delimited).</param>
        /// <returns>Query with filter.</returns>
        public IQueryable<User> SearchUsersInGroup(Group group, string searchTerms)
        {
            var activeUsers = GetActiveUsers().Where(user => user.Accounts.Any(account => account.Group.Id == group.Id));
            return FilterUsersQueryByTerms(searchTerms, activeUsers);
        }

        /// <summary>
        /// Searches the <see cref="User.DisplayName"/> property of active <see cref="User"/>s.
        /// </summary>
        /// <param name="searchTerms">Search terms to look for (space delimited).</param>
        /// <param name="usersQuery">Query to apply filter to.</param>
        /// <returns>List of found <see cref="User"/>s.</returns>
        private IQueryable<User> FilterUsersQueryByTerms(string searchTerms, IQueryable<User> usersQuery)
        {
            var searchParts = searchTerms.Split(' ');
            return FilterUsersQueryByTerms(searchParts.ToList(), usersQuery);
        }

        /// <summary>
        /// Searches the <see cref="User.DisplayName"/> property of an <see cref="IQueryable{User}"/>.
        /// </summary>
        /// <param name="searchParts">Search part(s) to look for.</param>
        /// <param name="usersQuery">Query to apply filter to.</param>
        /// <returns>Updated query that filters by terms.</returns>
        private IQueryable<User> FilterUsersQueryByTerms(List<string> searchParts, IQueryable<User> usersQuery)
        {
            // Get the next term to search for.
            var searchTerm = searchParts.FirstOrDefault();

            var query = usersQuery;

            // If there is another search term to search for, add Where clause to the query.
            if (searchTerm != null)
            {
                query = usersQuery.Where(user =>
                    user.FirstName.Contains(searchTerm) ||
                    user.LastName.Contains(searchTerm) ||
                    user.NatoRankTitle.Name.Contains(searchTerm) ||
                    user.Nationality.Abbreviation.Contains(searchTerm));

                // Remove the term since it has now been added to the query.
                searchParts.RemoveAt(0);

                // Re-curse to filter by any remaining terms.
                query = FilterUsersQueryByTerms(searchParts, query);
            }

            return query;
        }

        /// <summary>
        /// Gets a query for active users.
        /// </summary>
        /// <returns>Query for users which have an active account.</returns>
        private IQueryable<User> GetActiveUsers()
        {
            // Get the underlying DB set to directly query the database.
            var accountDbSet = UnitOfWork.GetRepository<Account>().UnderlyingDbSet();

            // Get active accounts.
            var activeAccounts = accountDbSet
                .Where(account => account.Status == AccountStatus.Activated);

            // Select only users and apply distinct to remove duplicates (users with more than 1 account).
            return activeAccounts
                .Select(account => account.User)
                .Distinct();
        }

        /// <summary>
        /// Method for validating if the <see cref="User"/> can be deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to validate.</param>
        /// <returns>True if the <see cref="User"/> can be deleted.</returns>
        private bool ValidateUserCanBeDeleted(User user)
        {
            // TODO: Implement future logic here.
            return user.HasActiveAccount();
        }
    }
}
