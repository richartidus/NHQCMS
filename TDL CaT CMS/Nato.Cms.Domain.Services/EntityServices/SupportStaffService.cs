using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Domain.Services.SharePointServices;
using Group = Nato.Cms.Domain.Models.Group;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Responsible for retrieving <see cref="SupportStaff"/> entities.
    /// </summary>
    public class SupportStaffService
    {
        /// <summary>
        /// Pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// The repository for <see cref="SupportStaff"/> entities.
        /// </summary>
        private readonly GenericRepository<SupportStaff> _supportStaffRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        public SupportStaffService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _supportStaffRepository = _unitOfWork.GetRepository<SupportStaff>();
        }

        /// <summary>
        /// Get all the Support Staff that do not have an association to a Group.
        /// </summary>
        /// <returns>List of Support Staff that do not have an association to a Group.</returns>
        public IEnumerable<SupportStaff> GetSupportStaffWithoutGroups()
        {
            var supportStaffWithGroups = GetSupportStaffWithGroups();

            var supportStaffWithoutGroups = _supportStaffRepository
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
            var supportStaffWithGroups = _unitOfWork.GetRepository<Group>()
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
            ValidateModel(supportStaff);

            using (var transaction = _supportStaffRepository.BeginTransaction())
            {
                try
                {
                    _supportStaffRepository.Save(supportStaff);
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

        /// <summary>
        /// Ensures that a <see cref="SupportStaff"/> is in a valid state to be committed
        /// to a data store.
        /// </summary>
        /// <param name="supportStaff">The entity to validate.</param>
        private void ValidateModel(SupportStaff supportStaff)
        {
            var modelErrors = new Dictionary<string, string>();

            if (DuplicateNameExists(supportStaff))
            {
                modelErrors.Add(
                    nameof(supportStaff.Name),
                    $"The {nameof(supportStaff.Name)} '{supportStaff.Name}' already exists.");
            }

            if (DuplicateAbbreviationExists(supportStaff))
            {
                modelErrors.Add(
                    nameof(supportStaff.Name),
                    $"The {nameof(supportStaff.Abbreviation)} '{supportStaff.Abbreviation}' already exists.");
            }

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Checks if the <see cref="NatoWorkingStructureEntity.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="modifiedSupportStaff">The <see cref="SupportStaff"/> with the name to check for.</param>
        /// <returns>True if there is already a usage of the name, false otherwise.</returns>
        private bool DuplicateNameExists(SupportStaff modifiedSupportStaff)
        {
            // Check for any existing entity with same name.
            // Ignores the current entity (using Id) since it is allowed the same name.
            return _supportStaffRepository
                .Get(
                    existingSupportStaff =>
                        existingSupportStaff.Id != modifiedSupportStaff.Id
                        && existingSupportStaff.Name == modifiedSupportStaff.Name,
                    true)
                .Any();
        }

        /// <summary>
        /// Checks if the <see cref="DocumentOwner.Abbreviation"/> is unique within the data store.
        /// </summary>
        /// <param name="modifiedSupportStaff">The <see cref="SupportStaff"/> with the abbreviation to check for.</param>
        /// <returns>True if there is already a usage of the abbreviation, false otherwise.</returns>
        private bool DuplicateAbbreviationExists(SupportStaff modifiedSupportStaff)
        {
            // Check for any existing entity with same abbreviation.
            // Ignores the current entity (using Id) since it is allowed the same abbreviation.
            return _supportStaffRepository
                .Get(
                    existingSupportStaff =>
                        existingSupportStaff.Id != modifiedSupportStaff.Id
                        && existingSupportStaff.Abbreviation == modifiedSupportStaff.Abbreviation,
                    true)
                .Any();
        }
    }
}