using System;
using System.Linq;
using Nato.Cms.Models.Domain;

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
        /// <param name="repository">The Group repository the extension method applies to.</param>
        /// <returns>TDL CaT group.</returns>
        public static Group GetTdlCat(this GenericRepository<Group> repository)
        {
            const string TDL_CAT_NAME = "TDL CaT";
            return repository.Get(group => group.Name == TDL_CAT_NAME).First();
        }

        /// <summary>
        /// Gets the NHQC3S group from the database
        /// </summary>
        /// <param name="repository">The group repository this extension will be applied to</param>
        /// <returns>The Nhqc3s group</returns>
        public static Group GetNhqc3s(this GenericRepository<Group> repository)
        {
            const string NHQC3S_NAME = "NHQC3S";
            return repository.Get(group => group.Name == NHQC3S_NAME).First();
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
    }
}
