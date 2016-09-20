using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for working with <see cref="DocumentOwner"/> entities.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="DocumentOwner"/>.</typeparam>
    public class DocumentOwnerService<T> : BaseDbEntityService<T>
        where T : DocumentOwner
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOwnerService{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        public DocumentOwnerService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Ensures a <see cref="DocumentOwner"/> is valid.
        /// </summary>
        /// <param name="documentOwner"><see cref="DocumentOwner"/> to validate</param>
        /// <param name="modelErrors">Model errors for the <see cref="DocumentOwner"/>.</param>
        protected override void Validate(T documentOwner, Dictionary<string, string> modelErrors)
        {
            if (NameExists(documentOwner))
            {
                modelErrors.Add(nameof(documentOwner.Name), $"The {nameof(documentOwner.Name)} '{documentOwner.Name}' already exists.");
            }

            if (AbbreviationExists(documentOwner))
            {
                modelErrors.Add(nameof(documentOwner.Abbreviation), $"The {nameof(documentOwner.Abbreviation)} '{documentOwner.Abbreviation}' already exists.");
            }
        }

        /// <summary>
        /// Checks if the <see cref="DocumentOwner.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="documentOwner"><see cref="DocumentOwner"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="DocumentOwner.Name"/> value, false otherwise.</returns>
        private bool NameExists(DocumentOwner documentOwner)
        {
            return UnitOfWork.GetRepository<DocumentOwner>()
                  .Get(repoNation => repoNation.Id != documentOwner.Id, true)
                  .Any(repoNation => string.Equals(repoNation.Name, documentOwner.Name, StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Checks if the <see cref="DocumentOwner.Abbreviation"/> is unique within the data store.
        /// </summary>
        /// <param name="documentOwner"><see cref="DocumentOwner"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="DocumentOwner.Abbreviation"/> value, false otherwise.</returns>
        private bool AbbreviationExists(DocumentOwner documentOwner)
        {
            return UnitOfWork.GetRepository<DocumentOwner>()
                .Get(repoNation => repoNation.Id != documentOwner.Id, true)
                .Any(repoNation => string.Equals(repoNation.Abbreviation, documentOwner.Abbreviation, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
