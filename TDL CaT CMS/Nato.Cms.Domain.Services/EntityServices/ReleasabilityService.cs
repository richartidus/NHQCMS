using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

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
    }
}
