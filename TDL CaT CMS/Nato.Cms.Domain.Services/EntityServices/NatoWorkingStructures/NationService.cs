using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures
{
    /// <summary>
    /// Service for interacting with <see cref="Nation"/> entities.
    /// </summary>
    public class NationService : DocumentOwnerService<Nation>, INationService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for access to the database.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        public NationService(UnitOfWork unitOfWork, ISharePointWebService sharePointWebService)
            : base(unitOfWork, sharePointWebService)
        {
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
