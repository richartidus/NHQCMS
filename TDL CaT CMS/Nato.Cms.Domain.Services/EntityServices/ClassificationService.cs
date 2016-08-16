using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Exceptions;
using System;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for working with <see cref="Classification"/> entities.
    /// </summary>
    public class ClassificationService : BaseDbEntityService<Classification>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClassificationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        public ClassificationService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Ensures that a <see cref="Classification"/> is in a valid state to be committed to a data store.
        /// </summary>
        /// <param name="classification">The classification to validate.</param>
        protected override void Validate(Classification classification)
        {
            base.Validate(classification);

            var modelErrors = new Dictionary<string, string>();

            if (DuplicateExists(classification))
            {
                modelErrors.Add(nameof(classification.Name), $"The {nameof(classification.Name)} '{classification.Name}' already exists.");
            }

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Checks if the <see cref="Classification.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="classification">Classification to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="Classification.Name"/> value, false otherwise.</returns>
        private bool DuplicateExists(Classification classification)
        {
            return UnitOfWork.GetRepository<Classification>()
                .Get(
                    repoClassification => repoClassification.Id != classification.Id
                        && string.Equals(repoClassification.Name, classification.Name, StringComparison.CurrentCultureIgnoreCase),
                    true)
                .Any();
        }
    }
}
