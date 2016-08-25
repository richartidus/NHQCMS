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
            var originatorsChoice = UnitOfWork.GetRepository<Releasability>().GetOriginatorsChoice();
            var entity = base.Get(id, includeArchived);
            if (entity.Id == originatorsChoice.Id)
            {
                throw new EntityNotFoundException($"Unable to find an unarchived {nameof(Releasability)} with the ID {id}.");
            }

            return entity;
        }

        /// <summary>
        /// Validate the <see cref="Releasability"/> that is being saved, and add model errors where necessary.
        /// </summary>
        /// <param name="releasability">Releasabilty to validate.</param>
        /// <param name="modelErrors">Existing model errors for the current model.</param>
        protected override void Validate(Releasability releasability, Dictionary<string, string> modelErrors)
        {
            if (NameExists(releasability))
            {
                modelErrors.Add(
                    nameof(Releasability.Name),
                    $"{nameof(Releasability.Name)} '{releasability.Name}' already exists.");
            }

            if (NationOrCommunitySelected(releasability) == false)
            {
                modelErrors.Add(string.Empty, "A Community or Nation must be selected.");
            }
        }

        /// <summary>
        /// Returns a boolean value as to whether the name of the <see cref="Releasability"/> already exists.
        /// </summary>
        /// <param name="releasability">Releasability containing the <see cref="Releasability.Name"/> property to check.</param>
        /// <returns>Boolean value as to whether the name of the <see cref="Releasability"/> already exists.</returns>
        private bool NameExists(Releasability releasability)
        {
            return UnitOfWork.GetRepository<Releasability>()
                .Get(existingReleasability => existingReleasability.Id != releasability.Id, true)
                .Any(existingReleasability => string.Equals(
                    existingReleasability.Name,
                    releasability.Name,
                    System.StringComparison.CurrentCultureIgnoreCase));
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
