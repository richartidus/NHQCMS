using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for working with <see cref="Classification"/> entities.
    /// </summary>
    public class ClassificationService : PositionalEntityService<Classification>, IClassificationService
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
        /// Gets the public <see cref="Classification"/>.
        /// </summary>
        /// <returns>The public <see cref="Classification"/>.</returns>
        public Classification GetPublicClassification()
        {
            return GetAll()
                .Where(x => x.Name == Classification.PublicName)
                .SingleOrDefault();
        }

        /// <summary>
        /// Ensures that a <see cref="Classification"/> is in a valid state to be committed to a data store.
        /// </summary>
        /// <param name="classification">The <see cref="Classification"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(Classification classification, Dictionary<string, string> modelErrors)
        {
            if (NameExists(classification))
            {
                modelErrors.Add(nameof(classification.Name), $"The {nameof(classification.Name)} '{classification.Name}' already exists.");
            }
        }

        /// <summary>
        /// Checks if the <see cref="Classification.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="classification"><see cref="Classification"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="Classification.Name"/> value, false otherwise.</returns>
        private bool NameExists(Classification classification)
        {
            return Repository
                .Get(repoClassification => repoClassification.Id != classification.Id, true)
                .Any(repoClassification => string.Equals(repoClassification.Name, classification.Name, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
