using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures
{
    /// <summary>
    /// Service for interacting with <see cref="NatoAgency"/> entities.
    /// </summary>
    public class NatoAgencyService : BaseDbEntityService<NatoAgency>, INatoAgencyService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgencyService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public NatoAgencyService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Validate a <see cref="NatoAgency"/> entity.
        /// </summary>
        /// <param name="natoAgency">The <see cref="NatoAgency"/> to validate.</param>
        /// <param name="modelErrors">The existing model errors for the <see cref="NatoAgency"/>.</param>
        protected override void Validate(NatoAgency natoAgency, Dictionary<string, string> modelErrors)
        {
            if (NameExists(natoAgency))
            {
                modelErrors.Add(nameof(natoAgency.Name), $"The {nameof(natoAgency.Name)} '{natoAgency.Name}' already exists.");
            }
        }

        /// <summary>
        /// Checks to see if the passed name is unique in the database.
        /// </summary>
        /// <param name="natoAgency">The <see cref="NatoAgency"/> to validate.</param>
        /// <returns>Boolean value as to whether the name is unique.</returns>
        private bool NameExists(NatoAgency natoAgency)
        {
            var nameIsUnique = Repository
               .Get(agency => agency.Id != natoAgency.Id, true)
               .Any(agency => agency.Name.Equals(natoAgency.Name, StringComparison.OrdinalIgnoreCase));

            return nameIsUnique;
        }
    }
}
