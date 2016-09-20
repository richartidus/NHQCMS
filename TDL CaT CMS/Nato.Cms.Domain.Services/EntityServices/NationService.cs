using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interacting with <see cref="Nation"/> entities.
    /// </summary>
    public class NationService : DocumentOwnerService<Nation>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for access to the database.</param>
        public NationService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Ensures that a <see cref="Nation"/> is in a valid state to be commited to a data store.
        /// </summary>
        /// <param name="nation">The <see cref="Nation"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(Nation nation, Dictionary<string, string> modelErrors)
        {
            if (IsCommunitySelected(nation) == false)
            {
                modelErrors.Add(nameof(nation.Communities), "A nation must have at least one Community associated.");
            }

            if (NameExists(nation))
            {
                modelErrors.Add(nameof(nation.Name), $"The {nameof(nation.Name)} '{nation.Name}' already exists.");
            }

            if (AbbreviationExists(nation))
            {
                modelErrors.Add(nameof(nation.Abbreviation), $"The {nameof(nation.Abbreviation)} '{nation.Abbreviation}' already exists.");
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
        /// Checks if the <see cref="DocumentOwner.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="nation"><see cref="Nation"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="DocumentOwner.Name"/> value, false otherwise.</returns>
        private bool NameExists(Nation nation)
        {
            return UnitOfWork.GetRepository<DocumentOwner>()
                  .Get(repoNation => repoNation.Id != nation.Id, true)
                  .Any(repoNation => string.Equals(repoNation.Name, nation.Name, StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Checks if the <see cref="DocumentOwner.Abbreviation"/> is unique within the data store.
        /// </summary>
        /// <param name="nation"><see cref="Nation"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="DocumentOwner.Abbreviation"/> value, false otherwise.</returns>
        private bool AbbreviationExists(Nation nation)
        {
            return UnitOfWork.GetRepository<DocumentOwner>()
                .Get(repoNation => repoNation.Id != nation.Id, true)
                .Any(repoNation => string.Equals(repoNation.Abbreviation, nation.Abbreviation, StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Checks if the <see cref="Nation.ShortAbbreviation"/> is unique within the data store.
        /// </summary>
        /// <param name="nation"><see cref="Nation"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="Nation.ShortAbbreviation"/> value, false otherwise.</returns>
        private bool ShortAbbreviationExists(Nation nation)
        {
            return UnitOfWork.GetRepository<Nation>()
                .Get(repoNation => repoNation.Id != nation.Id, true)
                .Any(repoNation => string.Equals(repoNation.ShortAbbreviation, nation.ShortAbbreviation, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
