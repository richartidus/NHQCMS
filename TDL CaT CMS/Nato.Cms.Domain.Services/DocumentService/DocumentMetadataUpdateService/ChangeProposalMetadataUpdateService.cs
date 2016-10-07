using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;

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
        /// Service for interacting with SharePoint Revision files.
        /// </summary>
        private readonly IDocumentRevisionService _sharePointRevisionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalMetadataUpdateService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="sharePointRevisionService">Service for interacting with SharePoint Revision files</param>
        public ChangeProposalMetadataUpdateService(UnitOfWork unitOfWork, IDocumentRevisionService sharePointRevisionService)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            if (sharePointRevisionService == null)
            {
                throw new ArgumentNullException(nameof(sharePointRevisionService), "Share Point Revision Service cannot be null.");
            }

            _unitOfWork = unitOfWork;
            _sharePointRevisionService = sharePointRevisionService;
        }

        /// <summary>
        /// Update the metadata for a <see cref="ChangeProposal"/> document.
        /// </summary>
        /// <param name="existingChangeProposal">Change Proposal to update.</param>
        /// <param name="newChangeProposal">Change Proposal entity.</param>
        /// <param name="currentUser">The current user updating the metadata.</param>
        /// <exception cref="ModelInvalidException">Thrown if the provided model for the new details is invalid.</exception>
        public void UpdateMetadata(ChangeProposal newChangeProposal, User currentUser)
        {
            var revisionToUpdate = newChangeProposal.GetLatestCreatedRevision();
            if (revisionToUpdate.Status == RevisionStatus.Draft)
            {
                _sharePointRevisionService.DraftCheckOut(revisionToUpdate, currentUser);
                var fileStream = _sharePointRevisionService.DraftFileStream(revisionToUpdate, currentUser);

                // TODO: Add boolean to take all CMS properties.
                _sharePointRevisionService.DraftCheckIn(revisionToUpdate, fileStream, revisionToUpdate.DraftFile.Type, currentUser, "Updated Metadata");

                // TODO : Implement file rename if title has changed.
            }
        }
    }
}
