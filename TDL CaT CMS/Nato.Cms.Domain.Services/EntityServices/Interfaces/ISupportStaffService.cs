using System.Collections.Generic;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Group = Nato.Cms.Domain.Models.Group;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Service interface for <see cref="SupportStaffService"/>.
    /// </summary>
    public interface ISupportStaffService : IDocumentOwnerService<SupportStaff>
    {
        /// <summary>
        /// Get all the Support Staff that do not have an association to a Group.
        /// </summary>
        /// <returns>List of Support Staff that do not have an association to a Group.</returns>
        IEnumerable<SupportStaff> GetSupportStaffWithoutGroups();

        /// <summary>
        /// Get all the Support staff that have an association to a Group.
        /// </summary>
        /// <returns>List of Support Staff that have an association to a Group.</returns>
        IEnumerable<SupportStaff> GetSupportStaffWithGroups();

        /// <summary>
        /// Checks if a support staff is assigned to the provided group.
        /// </summary>
        /// <param name="group">Group to check the support staff against.</param>
        /// <param name="supportStaff">Support staff to check against the group.</param>
        /// <returns>True if the passed support staff is assigned to the passed group, false otherwise.</returns>
        /// <remarks>
        /// If passed a null group, returns false (support staff is not assignable to a null group).
        /// </remarks>
        bool SupportStaffIsAssignedToGroup(Group group, SupportStaff supportStaff);
    }
}
