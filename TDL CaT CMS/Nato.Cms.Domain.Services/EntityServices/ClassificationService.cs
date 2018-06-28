using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for working with <see cref="Classification"/> entities.
    /// </summary>
    public class ClassificationService : PositionalEntityService<Classification>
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
        /// Overriding Save method.
        /// </summary>
        /// <param name="classification">The Classification to save to the database.</param>
        public override void Save(Classification classification)
        {
            if (classification == null)
            {
                throw new ArgumentNullException(nameof(classification), "Cannot be null.");
            }

            // Ensures that the public classification can only have its position modiifed and nothing else.
            if (classification.Name == Classification.PublicName)
            {
                // Gets the former position of Public classification.
                var publicClassification = GetAll()
                .Where(c => c.Name == Classification.PublicName)
                .Select(c => c.Position)
                .Single();

                if (classification.Position != publicClassification)
                {
                    base.Save(classification);
                }
                else
                {
                    throw new InvalidOperationException($"Cannot create/modify/delete Classifications named {Classification.PublicName}");
                }
            }
            else
            {
                base.Save(classification);
            }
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
