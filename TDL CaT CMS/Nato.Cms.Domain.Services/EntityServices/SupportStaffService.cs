using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.SharePointServices;
using Group = Nato.Cms.Domain.Models.Group;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Responsible for retrieving <see cref="SupportStaff"/> entities.
    /// </summary>
    public class SupportStaffService : DocumentOwnerService<SupportStaff>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        public SupportStaffService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Gets the repository for <see cref="SupportStaff"/> entities.
        /// </summary>
        private GenericRepository<SupportStaff> SupportStaffRepository => UnitOfWork.GetRepository<SupportStaff>();

        /// <summary>
        /// Get all the Support Staff that do not have an association to a Group.
        /// </summary>
        /// <returns>List of Support Staff that do not have an association to a Group.</returns>
        public IEnumerable<SupportStaff> GetSupportStaffWithoutGroups()
        {
            var supportStaffWithGroups = GetSupportStaffWithGroups();

            var supportStaffWithoutGroups = SupportStaffRepository
                .Get()
                .Where(supportStaff => !supportStaffWithGroups.Any(group => group.Id == supportStaff.Id))
                .ToList();

            return supportStaffWithoutGroups;
        }

        /// <summary>
        /// Get all the Support staff that have an association to a Group.
        /// </summary>
        /// <returns>List of Support Staff that have an association to a Group.</returns>
        public IEnumerable<SupportStaff> GetSupportStaffWithGroups()
        {
            var supportStaffWithGroups = UnitOfWork.GetRepository<Group>()
                .Get()
                .Select(group => new SupportStaff(group.SupportStaff.Name, group.SupportStaff.Abbreviation, group.SupportStaff.Id));

            return supportStaffWithGroups;
        }

        /// <summary>
        /// Checks if a support staff is assigned to the provided group.
        /// </summary>
        /// <param name="group">Group to check the support staff against.</param>
        /// <param name="supportStaff">Support staff to check against the group.</param>
        /// <returns>True if the passed support staff is assigned to the passed group, false otherwise.</returns>
        /// <remarks>
        /// If passed a null group, returns false (support staff is not assignable to a null group).
        /// </remarks>
        public bool SupportStaffIsAssignedToGroup(Group group, SupportStaff supportStaff)
        {
            return group != null && group.SupportStaff.Id == supportStaff.Id;
        }

        /// <summary>
        /// Saves changes to a new or modified <see cref="SupportStaff"/> to the repository.
        /// </summary>
        /// <param name="supportStaff">The new or modified entity.</param>
        /// <param name="sharePointWebService">Service for working with SharePoint <see cref="Web"/>s.</param>
        public void Save(SupportStaff supportStaff, ISharePointWebService sharePointWebService)
        {
            using (var transaction = SupportStaffRepository.BeginTransaction())
            {
                try
                {
                    Save(supportStaff);
                    sharePointWebService.CreateDocumentOwnerWeb(supportStaff);

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}