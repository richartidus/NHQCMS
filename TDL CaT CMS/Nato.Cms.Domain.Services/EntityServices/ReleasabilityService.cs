using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="Releasability"/> entities.
    /// </summary>
    public class ReleasabilityService : BaseDbEntityService<Releasability>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ReleasabilityService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Retrieve an entity, dependent on whether it is archived or not, or an Originators Choice Releasability.
        /// </summary>
        /// <param name="id">Id of the entity to retrieve.</param>
        /// <param name="includeArchived">Boolean value indicating whether the entity can be archived or not.</param>
        /// <returns>Entity retrieved from the database.</returns>
        public override Releasability Get(int id, bool includeArchived = false)
        {
            var entity = base.Get(id, includeArchived);

            var originatorsChoice = UnitOfWork.GetRepository<Releasability>().GetOriginatorsChoice();
            if (entity.Id == originatorsChoice.Id)
            {
                throw new EntityNotFoundException($"Unable to find an unarchived {nameof(Releasability)} with the ID {id}.");
            }

            return entity;
        }

        /// <summary>
        /// Ensures that a <see cref="Releasability"/> is in a valid state to be committed to a data store.
        /// </summary>
        /// <param name="releasability">The <see cref="Releasability"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(Releasability releasability, Dictionary<string, string> modelErrors)
        {
            if (NameExists(releasability))
            {
                modelErrors.Add(nameof(releasability.Name), $"The {nameof(releasability.Name)} '{releasability.Name}' already exists.");
            }

            if (NationOrCommunitySelected(releasability) == false)
            {
                modelErrors.Add(string.Empty, "A Community or Nation must be selected.");
            }
        }

        /// <summary>
        /// Checks if the <see cref="Releasability.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="releasability"><see cref="Releasability"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="Releasability.Name"/> value, false otherwise.</returns>
        private bool NameExists(Releasability releasability)
        {
            return UnitOfWork.GetRepository<Releasability>()
                .Get(repoReleasability => repoReleasability.Id != releasability.Id, true)
                .Any(repoReleasability => string.Equals(repoReleasability.Name, releasability.Name, System.StringComparison.CurrentCultureIgnoreCase));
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
