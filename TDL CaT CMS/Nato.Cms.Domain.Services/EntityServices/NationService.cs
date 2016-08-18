using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interacting with <see cref="Nation"/> entities.
    /// </summary>
    public class NationService : BaseDbEntityService<Nation>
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
        /// Validate that a <see cref="Community"/> has been associated to the <see cref="Nation"/>.
        /// </summary>
        /// <param name="nation">The nation to valdidate.</param>
        /// <returns>
        /// Boolean value indicating whether the <see cref="Nation"/> has an associated <see cref="Community"/>.
        /// </returns>
        private bool IsCommunitySelected(Nation nation)
        {
            return nation.Communities.Any();
        }

        /// <summary>
        /// Validate that a name for a <see cref="Nation"/> does not already exist within the database.
        /// </summary>
        /// <param name="nationToExclude"><see cref="Nation"/> to exclude from searching.</param>
        /// <returns>
        /// Boolean value as to whether a name for a <see cref="Nation"/> already exists within the database.
        /// </returns>
        private bool NameExists(Nation nationToExclude)
        {
            return UnitOfWork.GetRepository<Nation>()
                  .Get(nation => nation.Id != nationToExclude.Id, true)
                  .Any(nation => nation.Name.ToLower() == nationToExclude.Name.ToLower());
        }

        /// <summary>
        /// Validate that an abbreviation for a <see cref="Nation"/> does not already exist within the database.
        /// </summary>
        /// <param name="nationToExclude"><see cref="Nation"/> to exclude from searching.</param>
        /// <returns>
        /// Boolean value as to whether an abbreviation for a <see cref="Nation"/> already exists within the database.
        /// </returns>
        private bool AbbreviationExists(Nation nationToExclude)
        {
            return UnitOfWork.GetRepository<Nation>()
                .Get(nation => nation.Id != nationToExclude.Id, true)
                .Any(nation => nation.Abbreviation.ToLower() == nationToExclude.Abbreviation.ToLower());
        }

        /// <summary>
        /// Validate that a short abbreviation for a <see cref="Nation"/> does not already exist within the database.
        /// </summary>
        /// <param name="nationToExclude"><see cref="Nation"/> to exclude from searching.</param>
        /// <returns>
        /// Boolean value as to whether a short abbreviation for a <see cref="Nation"/> already exists within the database.
        /// </returns>
        private bool ShortAbbreviationExists(Nation nationToExclude)
        {
            return UnitOfWork.GetRepository<Nation>()
                .Get(nation => nation.Id != nationToExclude.Id, true)
                .Any(nation => nation.ShortAbbreviation.ToLower() == nationToExclude.ShortAbbreviation.ToLower());
        }
    }
}
