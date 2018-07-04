using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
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
        /// Overriding Save() method in BaseDbEntityService to ensure that only the position of public <see cref="Classification"/>s can be modified.
        /// </summary>
        /// <param name="classification">The entity to save and check.</param>
        public override void Save(Classification classification)
        {
            if (classification == null)
            {
                throw new ArgumentNullException(nameof(classification), "Cannot be null.");
            }

            if (IsPublicClassification(classification))
            {
                if (CanSave(classification))
                {
                    // Ensures that when the Classification to save is 'Public classification', The name doesn't change.
                    base.Save(classification);
                }
            }
            else
            {
                base.Save(classification);
            }
        }

        /// <summary>
        /// Overriding Archive() method in BaseDbEntityService to ensure that Public <see cref="Classification"/> isn't archived.
        /// </summary>
        /// <param name="entityToArchive">The entity to archive.</param>
        /// <param name="archive">Optional archive parameter.</param>
        public override void Archive(Classification entityToArchive, bool archive = true)
        {
            entityToArchive.Archived = true;
            if (!IsPublicClassification(entityToArchive))
            {
                base.Archive(entityToArchive, archive);
            }
            else
            {
                throw new ModelInvalidException(nameof(Classification), "Public classifications cannot be archived.");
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
        /// Checks whether the <see cref="Classification"/> to save is the public classification.
        /// </summary>
        /// <param name="classification">The <see cref="Classification"/> to check.</param>
        /// <returns>True or false.</returns>
        private bool IsPublicClassification(Classification classification)
        {
            var returnResult = false;
            var publicClassification = GetPublicClassification();

            // If the classification is:
            // - Called Public
            // - Contains the word public
            // - Has the same Id as the public classification
            // - Directly equals to public classification
            // Then:
            // - Return true
            if ((classification.Name == Classification.PublicName)
                || (classification.Name.ToLower().Contains("Public"))
                || (classification.Id == publicClassification.Id)
                || (classification == publicClassification))
            {
                returnResult = true;
            }

            return returnResult;
        }

        /// <summary>
        /// Performs checks to see if Public <see cref="Classification"/> can be saved.
        /// </summary>
        /// <param name="classification">The <see cref="Classification"/> to check.</param>
        /// <returns>True or false.</returns>
        private bool CanSave(Classification classification)
        {
            var publicClassification = GetPublicClassification();

            var returnResult = false;

            // Ensures only the position of public classification is changed.
            if (PublicClassification_PositionalChange(classification, publicClassification))
            {
                returnResult = true;
            }
            else if (PublicClassification_Unchanged(classification, publicClassification))
            {
                returnResult = true;
            }
            else
            {
                returnResult = false;
                throw new ModelInvalidException("Classification", "Public classifications cannot be modified in any way.");
            }

            return returnResult;
        }

        /// <summary>
        /// Determines whether the <see cref="Classification"/> change is a positional change.
        /// </summary>
        /// <param name="classification">The <see cref="Classification"/> to save.</param>
        /// <param name="publicClassification">The <see cref="Classification"/> to check against.</param>
        /// <returns>True or false.</returns>
        private bool PublicClassification_PositionalChange(
            Classification classification,
            Classification publicClassification)
        {
            if (classification == null)
            {
                throw new ArgumentNullException(nameof(classification));
            }

            var returnResult = false;
            if (publicClassification.Position != classification.Position
                && publicClassification.Name == classification.Name
                && classification.Archived == false)
            {
                returnResult = true;
            }

            return returnResult;
        }

        /// <summary>
        /// Determines whether the <see cref="Classification"/> is unchanged.
        /// </summary>
        /// <param name="classification">The <see cref="Classification"/> to check.</param>
        /// <param name="publicClassification">The Public <see cref="Classification"/> to check against.</param>
        /// <returns>True or false.</returns>
        private bool PublicClassification_Unchanged(
            Classification classification,
            Classification publicClassification)
        {
            if (classification == null)
            {
                throw new ArgumentNullException(nameof(classification));
            }

            var returnResult = false;

            if (publicClassification.Name == classification.Name
                && publicClassification.Id == classification.Id
                && publicClassification.Position == classification.Position)
            {
                returnResult = true;
            }

            return returnResult;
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

        /// <summary>
        /// Gets the public <see cref="Classification"/> to check against the <see cref="Classification"/> to save.
        /// </summary>
        /// <returns>The public <see cref="Classification"/>.</returns>
        private Classification GetPublicClassification()
        {
            return GetAll()
                .Where(c => c.Name == Classification.PublicName)
                .AsNoTracking()
                .FirstOrDefault();
        }
    }
}
