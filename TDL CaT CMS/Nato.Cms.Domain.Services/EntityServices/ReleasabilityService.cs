using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="Releasability"/> entities.
    /// </summary>
    public class ReleasabilityService : BaseDbEntityService<Releasability>, IReleasabilityService
    {
        /// <summary>
        /// Flag for None releasability being updatable or not.
        /// </summary>
        private bool _noneBeingUpdated;

        /// <summary>
        /// ID to use for the Originators Choice releasability option.
        /// </summary>
        public const int OriginatorsChoiceId = -1;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ReleasabilityService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Gets all selectable releasabilities.
        /// </summary>
        /// <returns>List of releasabilities that should be used in views.</returns>
        public IQueryable<Releasability> GetSelectableReleasabilities()
        {
            return GetAll().Where(releasability => releasability.OriginatorsChoice == false);
        }

        /// <summary>
        /// Method for removing a community from the 'None' releasability.
        /// </summary>
        /// <param name="community">The community to remove.</param>
        public void UpdateNoneReleasabilityArchivedCommunity(Community community)
        {
            var none = GetNoneReleasability();
            var communities = new List<Community>();
            communities.AddRange(none.Communities);
            communities.Remove(community);
            communities.Distinct();
            none.Communities = communities;

            // Set flag to true to allow None releasability to be updated.
            _noneBeingUpdated = true;
            Save(none);
            _noneBeingUpdated = false;
        }

        /// <summary>
        /// Method for updating the None releasability for when a nation gets archived.
        /// </summary>
        /// <param name="nation">The nation to remove from the releasability.</param>
        public void UpdateNoneReleasabilityArchivedNation(Nation nation)
        {
            var none = GetNoneReleasability();
            var nations = new List<Nation>();
            nations.AddRange(none.AllNations);
            nations.Remove(nation);
            nations.Distinct();
            none.Nations = nations;

            // Set flag to true to allow None releasability to be updated.
            _noneBeingUpdated = true;
            Save(none);
            _noneBeingUpdated = false;
        }

        /// <summary>
        /// Method for adding a <see cref="Nation"/> to the None <see cref="Releasability"/>.
        /// </summary>
        /// <param name="nation">The <see cref="Nation"/> to add to the None <see cref="Releasability"/>.</param>
        public void UpdateNoneReleasabilityNewNation(Nation nation)
        {
            var none = GetNoneReleasability();
            var nations = new List<Nation>();
            nations.AddRange(none.AllNations);
            nations.Add(nation);
            nations.Distinct();
            none.Nations = nations;

            // Set flag to true to allow None releasability to be updated.
            _noneBeingUpdated = true;
            Save(none);
            _noneBeingUpdated = false;
        }

        /// <summary>
        /// Mehtod for adding a new <see cref="Community"/> to the None <see cref="Releasability"/>.
        /// </summary>
        /// <param name="community">The <see cref="Community"/> to add to the <see cref="Releasability"/>.</param>
        public void UpdateNoneReleasabilityNewCommunity(Community community)
        {
            var none = GetNoneReleasability();
            var communities = new List<Community>();
            communities.AddRange(none.Communities);
            communities.Add(community);
            communities.Distinct();
            none.Communities = communities;

            // Set flag to true to allow None releasability to be updated.
            _noneBeingUpdated = true;
            Save(none);
            _noneBeingUpdated = false;
        }

        /// <summary>
        /// Method for getting the 'None' <see cref="Releasability"/>.
        /// </summary>
        /// <returns>The 'None' <see cref="Releasability"/>.</returns>
        public Releasability GetNoneReleasability()
        {
            return GetAll()
                .Where(releasability => releasability.Name == Releasability.NoneName)
                .Single();
        }

        /// <summary>
        /// Ensures that a <see cref="Releasability"/> is in a valid state to be committed to a data store.
        /// </summary>
        /// <param name="releasability">The <see cref="Releasability"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(Releasability releasability, Dictionary<string, string> modelErrors)
        {
            // Originators choice is treated as a special releasability by the system and should not be used.
            if (string.Equals(releasability.Name, "Originators Choice", StringComparison.OrdinalIgnoreCase))
            {
                modelErrors.Add(nameof(releasability.Name), $"The {nameof(releasability.Name)} 'Originators Choice' cannot be used.");
            }

            if (NameExists(releasability))
            {
                modelErrors.Add(nameof(releasability.Name), $"The {nameof(releasability.Name)} '{releasability.Name}' already exists.");
            }

            if (NationOrCommunitySelected(releasability) == false)
            {
                modelErrors.Add(string.Empty, "A Community or Nation must be selected.");
            }

            if (IsNoneReleasability(releasability) && _noneBeingUpdated == false)
            {
                modelErrors.Add(nameof(releasability.Name), $"The Releasability '{Releasability.NoneReleasabilityName}' cannot be modified.");
            }
        }

        /// <summary>
        /// Checks if the <see cref="Releasability.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="releasability"><see cref="Releasability"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="Releasability.Name"/> value, false otherwise.</returns>
        private bool NameExists(Releasability releasability)
        {
            return Repository
                .Get(repoReleasability => repoReleasability.Id != releasability.Id, true)
                .Any(repoReleasability => string.Equals(repoReleasability.Name, releasability.Name, System.StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Method for determining if the <see cref="Releasability"/> given is the None <see cref="Releasability"/>.
        /// </summary>
        /// <param name="releasabilityToCheck">The <see cref="Releasability"/> to check.</param>
        /// <returns>True or false.</returns>
        private bool IsNoneReleasability(Releasability releasabilityToCheck)
        {
            var noneReleasability = GetAll()
                .Where(releasability => releasability.Name == Releasability.NoneReleasabilityName)
                .Single();

            return releasabilityToCheck == noneReleasability;
        }

        /// <summary>
        /// Returns a boolean value as to whether a <see cref="Community"/> or <see cref="Nation"/>
        /// has been selected.
        /// </summary>
        /// <param name="releasability">Releasability to validate.</param>
        /// <returns>
        /// Boolean value as to whether a <see cref="Community"/> or <see cref="Nation"/> has been selected.
        /// </returns>
        private bool NationOrCommunitySelected(Releasability releasability)
        {
            return releasability.Communities.Any() || releasability.Nations.Any();
        }
    }
}
