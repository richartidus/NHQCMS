using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for the Group repository.
    /// </summary>
    public static class GroupRepository
    {
        /// <summary>
        /// Gets the TDL CaT group from the database.
        /// </summary>
        /// <param name="repository">The group repository this extension will be applied to.</param>
        /// <returns>TDL CaT group.</returns>
        public static Group GetTdlCat(this GenericRepository<Group> repository)
        {
            const string tdlCatName = "TDL CaT";
            return repository.Get(group => group.Name == tdlCatName).First();
        }

        /// <summary>
        /// Gets the NHQC3S group from the database.
        /// </summary>
        /// <param name="repository">The group repository this extension will be applied to.</param>
        /// <returns>NHQC3S group.</returns>
        public static Group GetNhqc3s(this GenericRepository<Group> repository)
        {
            const string nhqc3sName = "NHQC3S";
            return repository.Get(group => group.Name == nhqc3sName).First();
        }

        /// <summary>
        /// Gets a group by its associated <see cref="SupportStaff"/> team.
        /// </summary>
        /// <param name="repository">The group repository this extension will be applied to.</param>
        /// <param name="supportStaff">The support staff team to find assigned to a group.</param>
        /// <returns>The group the support staff team is assigned to.</returns>
        /// <exception cref="EntityNotFoundException">
        /// Thrown if the passed support staff is not assigned to any groups.
        /// </exception>
        public static Group GetBySupportStaff(this GenericRepository<Group> repository, SupportStaff supportStaff)
        {
            if (supportStaff == null)
            {
                throw new ArgumentNullException(nameof(supportStaff), $"Cannot get using null {nameof(supportStaff)}.");
            }

            var matchingGroup = repository
                .Get(group => group.SupportStaff.Id == supportStaff.Id)
                .SingleOrDefault();

            if (matchingGroup == null)
            {
                throw new EntityNotFoundException(
                    $"Unable to find a {nameof(Group)} with an associated {nameof(SupportStaff)} ID of {supportStaff.Id}.");
            }

            return matchingGroup;
        }

        /// <summary>
        /// Gets a list of <see cref="Group"/> which users can request access to.
        /// </summary>
        /// <param name="repository">The group repository this extension will be applied to.</param>
        /// <returns>List of <see cref="Group"/> which users can request to join.</returns>
        public static IEnumerable<Group> GetJoinable(this GenericRepository<Group> repository)
        {
            return repository.Get(group =>
                group.Accounts.Any(account =>
                    account.Role == AccountRole.GroupManager &&
                    account.Status == AccountStatus.Activated));
        }
    }
}
