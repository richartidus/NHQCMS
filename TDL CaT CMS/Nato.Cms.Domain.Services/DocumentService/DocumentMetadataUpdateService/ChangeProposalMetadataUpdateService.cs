using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService
{
    /// <summary>
    /// Service for updating the metadata for a <see cref="ChangeProposal"/>.
    /// </summary>
    public class ChangeProposalMetadataUpdateService
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalMetadataUpdateService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ChangeProposalMetadataUpdateService(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Update the metadata for a <see cref="ChangeProposal"/> document.
        /// </summary>
        /// <param name="existingChangeProposal">Change Proposal to update.</param>
        /// <param name="newChangeProposal">Change Proposal entity.</param>
        /// <exception cref="ModelInvalidException">Thrown if the provided model for the new details is invalid.</exception>
        public void UpdateMetadata(ChangeProposal existingChangeProposal, ChangeProposal newChangeProposal)
        {
            throw new NotImplementedException();
        }
    }
}
