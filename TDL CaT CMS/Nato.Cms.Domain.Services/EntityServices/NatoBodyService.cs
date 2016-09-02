using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for <see cref="NatoBody"/> entities.
    /// </summary>
    public class NatoBodyService : BaseDbEntityService<NatoBody>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBodyService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public NatoBodyService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Ensures that a <see cref="NatoBody"/> is in a valid state to be committed to a data store.
        /// </summary>
        /// <param name="natoBody">The <see cref="NatoBody"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(NatoBody natoBody, Dictionary<string, string> modelErrors)
        {
            if (AbbreviationExists(natoBody))
            {
                modelErrors.Add(
                    nameof(natoBody.Abbreviation),
                    $"The {nameof(natoBody.Abbreviation)} '{natoBody.Abbreviation}' already exists.");
            }

            if (NameExists(natoBody))
            {
                modelErrors.Add(
                    nameof(natoBody.Name),
                    $"The {nameof(natoBody.Name)} '{natoBody.Name}' already exists.");
            }
        }

        /// <summary>
        /// Checks if a <see cref="DocumentOwner.Abbreviation"/> is unique within the data store.
        /// </summary>
        /// <param name="natoBody"><see cref="NatoBody"/> to check for.</param>
        /// <returns>
        /// True if there is already a use of the <see cref="DocumentOwner.Abbreviation"/> value, false otherwise.
        /// </returns>
        private bool AbbreviationExists(NatoBody natoBody)
        {
            return UnitOfWork.GetRepository<DocumentOwner>()
                .Get(repoNatoBody => repoNatoBody.Id != natoBody.Id, true)
                .Any(repoNatoBody =>
                    string.Equals(
                        repoNatoBody.Abbreviation,
                        natoBody.Abbreviation,
                        System.StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Checks if the <see cref="DocumentOwner.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="natoBody"><see cref="NatoBody"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="DocumentOwner.Name"/> value, false otherwise.</returns>
        private bool NameExists(NatoBody natoBody)
        {
            return UnitOfWork.GetRepository<DocumentOwner>()
                .Get(repoNatoBody => repoNatoBody.Id != natoBody.Id, true)
                .Any(repoNatoBody =>
                    string.Equals(
                        repoNatoBody.Name,
                        natoBody.Name,
                        System.StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
