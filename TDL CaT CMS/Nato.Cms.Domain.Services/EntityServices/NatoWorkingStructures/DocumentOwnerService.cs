using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures
{
    /// <summary>
    /// Service for working with <see cref="DocumentOwner"/> entities.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="DocumentOwner"/>.</typeparam>
    public class DocumentOwnerService<T> : BaseDbEntityService<T>, IDocumentOwnerService<T>
        where T : DocumentOwner
    {
        /// <summary>
        /// Service to use when working with SharePoint <see cref="Web"/>s.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

        /// <summary>
        /// Service for interaction with <see cref="Permission"/> checking.
        /// </summary>
        private readonly PermissionChecker _permissionChecker;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOwnerService{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="permissionChecker">Permission checker for checking the permissions of an entity.</param>
        public DocumentOwnerService(
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            PermissionChecker permissionChecker)
            : base(unitOfWork)
        {
            _sharePointWebService = sharePointWebService
                ?? throw new ArgumentNullException(nameof(sharePointWebService), "Cannot be null");
            _permissionChecker = permissionChecker
                ?? throw new ArgumentNullException(nameof(permissionChecker), "Cannot be null.");
        }

        /// <summary>
        /// Create a new <see cref="DocumentOwner"/>, with associated SharePoint site.
        /// </summary>
        /// <param name="documentOwner">The <see cref="DocumentOwner"/> to save.</param>
        public void Create(T documentOwner)
        {
            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    Save(documentOwner);
                    _sharePointWebService.CreateDocumentOwnerWeb(documentOwner);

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
        /// Updates a <see cref="DocumentOwner"/>, with associated SharePoint site.
        /// </summary>
        /// <param name="documentOwner">The <see cref="DocumentOwner"/> to update.</param>
        /// <param name="currentName">The current name of <see cref="DocumentOwner"/>.</param>
        public void Update(T documentOwner, string currentName)
        {
            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    Save(documentOwner);
                    _sharePointWebService.RenameDocumentOwnerWeb(documentOwner, currentName);

                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Method for getting all the <see cref="DocumentOwner"/>s for voting.
        /// </summary>
        /// <returns><see cref="DocumentOwner"/>s for voting.</returns>
        public IEnumerable<DocumentOwner> GetOwnersForVoting()
        {
            var documentOwners = GetAll()
                .ToList()
                .Where(owner => owner.CanVote == true);

            var additionalAccountRoles = UnitOfWork.GetRepository<AdditionalAccountRole>()
                .Get()
                .Where(role => role.CanVote);

            foreach (var additionalAccountRole in additionalAccountRoles)
            {
                if (!documentOwners.Select(owner => owner.Id).Contains(additionalAccountRole.Id))
                {
                    continue;
                }

                var permissionRole = additionalAccountRole.AccountPermissionRole();
                if (permissionRole.HasValue &&
                    !_permissionChecker.RoleHasPermission(permissionRole.Value, Permission.VotingVoteOnChangeProposals))
                {
                    documentOwners = documentOwners
                        .Where(owner => owner.Id != additionalAccountRole.Id)
                        .ToList();
                }
            }

            return documentOwners.ToList();
        }

        /// <summary>
        /// Ensures a <see cref="DocumentOwner"/> is valid.
        /// </summary>
        /// <param name="documentOwner"><see cref="DocumentOwner"/> to validate</param>
        /// <param name="modelErrors">Model errors for the <see cref="DocumentOwner"/>.</param>
        protected override void Validate(T documentOwner, Dictionary<string, string> modelErrors)
        {
            if (NameExists(documentOwner))
            {
                modelErrors.Add(nameof(documentOwner.Name), $"The {nameof(documentOwner.Name)} '{documentOwner.Name}' already exists.");
            }

            if (AbbreviationExists(documentOwner))
            {
                modelErrors.Add(nameof(documentOwner.Abbreviation), $"The {nameof(documentOwner.Abbreviation)} '{documentOwner.Abbreviation}' already exists.");
            }
        }

        /// <summary>
        /// Checks if the <see cref="DocumentOwner.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="documentOwner"><see cref="DocumentOwner"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="DocumentOwner.Name"/> value, false otherwise.</returns>
        private bool NameExists(DocumentOwner documentOwner)
        {
            return UnitOfWork.GetRepository<DocumentOwner>()
                  .Get(repoNation => repoNation.Id != documentOwner.Id, true)
                  .Any(repoNation => string.Equals(repoNation.Name, documentOwner.Name, StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Checks if the <see cref="DocumentOwner.Abbreviation"/> is unique within the data store.
        /// </summary>
        /// <param name="documentOwner"><see cref="DocumentOwner"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="DocumentOwner.Abbreviation"/> value, false otherwise.</returns>
        private bool AbbreviationExists(DocumentOwner documentOwner)
        {
            return UnitOfWork.GetRepository<DocumentOwner>()
                .Get(repoNation => repoNation.Id != documentOwner.Id, true)
                .Any(repoNation => string.Equals(repoNation.Abbreviation, documentOwner.Abbreviation, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
