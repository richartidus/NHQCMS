using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures
{
    /// <summary>
    /// Service for interacting with <see cref="Nation"/> entities.
    /// </summary>
    public class NationService : DocumentOwnerService<Nation>, INationService
    {
        /// <summary>
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for access to the database.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="permissionChecker">Permission checker.</param>
        public NationService(
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            IReleasabilityService releasabilityService,
            PermissionChecker permissionChecker)
            : base(unitOfWork, sharePointWebService, permissionChecker)
        {
            _releasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService), "Cannot be null.");
        }

        /// <summary>
        /// Overriding the save method so that any new nations can be added to the none releasability.
        /// </summary>
        /// <param name="entityToSave">The entity to save.</param>
        public override void Save(Nation entityToSave)
        {
            base.Save(entityToSave);
            _releasabilityService.UpdateNoneReleasabilityNewNation(entityToSave);
        }

        /// <summary>
        /// Overriding archive method to add nations to the None releasability if the nation is being reinstated.
        /// </summary>
        /// <param name="entityToArchive">The entity to archive or reinstate.</param>
        /// <param name="archive">Optional flag to determine whether the nation is being archived or reinstated.</param>
        public override void Archive(Nation entityToArchive, bool archive = true)
        {
            base.Archive(entityToArchive, archive);
            if (archive == false)
            {
                _releasabilityService.UpdateNoneReleasabilityNewNation(entityToArchive);
            }
        }

        /// <summary>
        /// Archives a <see cref="Nation"/>.
        /// </summary>
        /// <param name="nation">The <see cref="Nation"/> to archive.</param>
        public void ArchiveNation(Nation nation)
        {
            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    Archive(nation);
                    _releasabilityService.UpdateNoneReleasabilityArchivedNation(nation);

                    // For each of the given communities, sever it's link to the archived nation.
                    foreach (var community in nation.Communities.ToList())
                    {
                        community.Nations.Remove(nation);
                    }

                    // For each of the given releasabilities, sever it's link to the archived nation.
                    foreach (var releasability in nation.Releasabilities.ToList())
                    {
                        releasability.Nations.Remove(nation);
                    }

                    Repository.Save(nation);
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
        /// Ensures that a <see cref="Nation"/> is in a valid state to be commited to a data store.
        /// </summary>
        /// <param name="nation">The <see cref="Nation"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(Nation nation, Dictionary<string, string> modelErrors)
        {
            base.Validate(nation, modelErrors);
            if (IsCommunitySelected(nation) == false)
            {
                modelErrors.Add(nameof(nation.Communities), "A nation must have at least one Community associated.");
            }

            if (ShortAbbreviationExists(nation))
            {
                modelErrors.Add(nameof(nation.ShortAbbreviation), $"The {nameof(nation.ShortAbbreviation)} '{nation.ShortAbbreviation}' already exists.");
            }
        }

        /// <summary>
        /// Checks if a <see cref="Community"/> has been associated to the <see cref="Nation"/>.
        /// </summary>
        /// <param name="nation"><see cref="Nation"/> to check for.</param>
        /// <returns>True if there is an associated <see cref="Community"/>, false otherwise.</returns>
        private bool IsCommunitySelected(Nation nation)
        {
            return nation.Communities.Any();
        }

        /// <summary>
        /// Checks if the <see cref="Nation.ShortAbbreviation"/> is unique within the data store.
        /// </summary>
        /// <param name="nation"><see cref="Nation"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="Nation.ShortAbbreviation"/> value, false otherwise.</returns>
        private bool ShortAbbreviationExists(Nation nation)
        {
            return Repository
                .Get(repoNation => repoNation.Id != nation.Id, true)
                .Any(repoNation => string.Equals(repoNation.ShortAbbreviation, nation.ShortAbbreviation, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
