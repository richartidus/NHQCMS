using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for the interaction with a <see cref="MilitaryService"/> entity.
    /// </summary>
    public class MilitaryServiceService : BaseDbEntityService<MilitaryService>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, used for database interaction.</param>
        public MilitaryServiceService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Ensures that a <see cref="MilitaryService"/> is in a valid state to be committed to a data store.
        /// </summary>
        /// <param name="militaryService">The <see cref="MilitaryService"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(MilitaryService militaryService, Dictionary<string, string> modelErrors)
        {
            if (NameExists(militaryService))
            {
                modelErrors.Add(nameof(militaryService.Name), $"The {nameof(militaryService.Name)} '{militaryService.Name}' already exists.");
            }

            if (AbbreviationExists(militaryService))
            {
                modelErrors.Add(nameof(militaryService.Abbreviation), $"The {nameof(militaryService.Abbreviation)} '{militaryService.Abbreviation}' already exists.");
            }
        }

        /// <summary>
        /// Checks if the <see cref="MilitaryService.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="militaryService"><see cref="MilitaryService"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="MilitaryService.Name"/> value, false otherwise.</returns>
        private bool NameExists(MilitaryService militaryService)
        {
            return UnitOfWork.GetRepository<MilitaryService>()
                  .Get(repoMilitaryService => repoMilitaryService.Id != militaryService.Id, true)
                  .Any(repoMilitaryService => string.Equals(repoMilitaryService.Name, militaryService.Name, StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Checks if the <see cref="MilitaryService.Abbreviation"/> is unique within the data store.
        /// </summary>
        /// <param name="militaryService"><see cref="MilitaryService"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="MilitaryService.Abbreviation"/> value, false otherwise.</returns>
        private bool AbbreviationExists(MilitaryService militaryService)
        {
            return UnitOfWork.GetRepository<MilitaryService>()
                .Get(repoMilitaryService => repoMilitaryService.Id != militaryService.Id, true)
                .Any(repoMilitaryService => string.Equals(repoMilitaryService.Abbreviation, militaryService.Abbreviation, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
