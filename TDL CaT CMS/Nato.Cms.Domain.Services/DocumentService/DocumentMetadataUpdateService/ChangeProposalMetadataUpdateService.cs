using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;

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
        /// Service for handling the permissions of a document.
        /// </summary>
        private readonly IPermissionChecker _permissionChecker;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalMetadataUpdateService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentRevisionService">Service for interacting with SharePoint Revision files.</param>
        /// <param name="permissionChecker">Permission checker for checking permissions.</param>
        public ChangeProposalMetadataUpdateService(UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService, IPermissionChecker permissionChecker)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            if (documentRevisionService == null)
            {
                throw new ArgumentNullException(nameof(documentRevisionService), "Document Revision Service cannot be null.");
            }

            if (permissionChecker == null)
            {
                throw new ArgumentNullException(nameof(permissionChecker), "Permission Checker cannot be null.");
            }

            _unitOfWork = unitOfWork;
            _sharePointRevisionService = documentRevisionService;
            _permissionChecker = permissionChecker;
        }

        /// <summary>
        /// Update the metadata for a <see cref="ChangeProposal"/> document.
        /// </summary>
        /// <param name="newChangeProposal">Change Proposal entity.</param>
        /// <param name="currentUser">The current user updating the metadata.</param>
        /// <exception cref="ModelInvalidException">Thrown if the provided model for the new details is invalid.</exception>
        public void UpdateMetadata(ChangeProposal newChangeProposal, User currentUser)
        {
            ValidateChangeProposal(newChangeProposal, currentUser);

            var revisionToUpdate = newChangeProposal.GetUnpublishedRevision();

            _sharePointRevisionService.DraftCheckOut(revisionToUpdate, currentUser);
            var fileStream = _sharePointRevisionService.DraftFileStream(revisionToUpdate, currentUser);
            _sharePointRevisionService.DraftCheckIn(revisionToUpdate, fileStream, revisionToUpdate.DraftFile.Type, currentUser, "Updated Metadata", true);

            // If there is only one revision, rename it.
            if (newChangeProposal.Revisions.Count == 1)
            {
                _sharePointRevisionService.UpdateRevisionFileName(revisionToUpdate, currentUser);
            }

            _unitOfWork.GetRepository<ChangeProposal>().Save(newChangeProposal);
        }

        /// <summary>
        /// Validate that the provided change proposal is in a valid state.
        /// </summary>
        /// <param name="changeProposal">Change Proposal to validate.</param>
        /// <param name="user">User performing the operation.</param>
        /// <exception cref="ModelInvalidException">Exception thrown when provided model is invalid.</exception>
        private void ValidateChangeProposal(ChangeProposal changeProposal, User user)
        {
            var modelErrors = new Dictionary<string, string>();

            ValidateCanEditMetadata(changeProposal, user);
            ValidateSelectedConfigurationItem(changeProposal, modelErrors);
            ValidateConfigurationItemEdition(changeProposal, modelErrors);
            ValidateCirNed(changeProposal, modelErrors);

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Validate that the provided <see cref="User"/> has the permissions
        /// </summary>
        /// <param name="changeProposal">Change Proposal to determine if the user can edit metadata for.</param>
        /// <param name="user">User performing the operation.</param>
        /// <exception cref="UpdateMetadataPermissionException">Thrown when the user does not have the permission to update the metadata.</exception>
        private void ValidateCanEditMetadata(ChangeProposal changeProposal, User user)
        {
            var documentFactory = new DocumentPermissionServiceFactory(_unitOfWork, _permissionChecker, _sharePointRevisionService);
            var service = documentFactory.GetServiceForDocument(changeProposal, user);
            var canEditMetadata = service.CanEditMetadata(changeProposal);

            if (canEditMetadata == false)
            {
                throw new UpdateMetadataPermissionException("User does not have the required permissions to update document metadata.");
            }
        }

        /// <summary>
        /// Validates that the selected <see cref="ConfigurationItem"/> is valid for the provided <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="changeProposal"><see cref="ChangeProposal"/> to validate.</param>
        /// <param name="modelErrors">Model errors to add to if the model is invalid.</param>
        private void ValidateSelectedConfigurationItem(ChangeProposal changeProposal, Dictionary<string, string> modelErrors)
        {
            var selectableConfigurationItems = _unitOfWork.GetRepository<ConfigurationItem>()
                .Get()
                .Where(configurationItem => configurationItem.Group.Id == changeProposal.SubmittedTo().Id);

            if (selectableConfigurationItems.Contains(changeProposal.ConfigurationItem) == false)
            {
                modelErrors.Add(nameof(changeProposal.ConfigurationItem), "Invalid Configuration Item selected.");
            }
        }

        /// <summary>
        /// Validates that the <see cref="ConfigurationItemEdition"/>, if applicable, is valid for the provided <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="changeProposal"><see cref="ChangeProposal"/> to validate.</param>
        /// <param name="modelErrors">Model errors to add to.</param>
        private void ValidateConfigurationItemEdition(ChangeProposal changeProposal, Dictionary<string, string> modelErrors)
        {
            if (changeProposal.EditionIncorporatedIn != null)
            {
                if (changeProposal.ConfigurationItem.Editions.Contains(changeProposal.EditionIncorporatedIn) == false)
                {
                    modelErrors.Add(nameof(changeProposal.EditionIncorporatedIn), "Invalid Configuration Item Edition selected.");
                }
            }
        }

        /// <summary>
        /// Validates that the <see cref="ChangeProposal"/> contains a <see cref="Revision"/> that is in the draft state.
        /// </summary>
        /// <param name="changeProposal">Change proposal to validate.</param>
        /// <param name="modelErrors">Model errors to add to.</param>
        private void ValidateRevisionDraftState(ChangeProposal changeProposal, Dictionary<string, string> modelErrors)
        {
            var latestDraftRevision = changeProposal.GetUnpublishedRevision();
            if (latestDraftRevision == null)
            {
                modelErrors.Add("noDraftRevision", "Change Proposal must contain a draft revision.");
            }

            if (latestDraftRevision != null && _sharePointRevisionService.DraftCheckedOut(latestDraftRevision))
            {
                var checkedOutTo = _sharePointRevisionService.DraftCheckedOutTo(latestDraftRevision);
                modelErrors.Add("draftCheckedOut", $"Draft Revision is currently checked out by {checkedOutTo.DisplayName}.");
            }
        }

        /// <summary>
        /// Validates that the <see cref="ChangeProposal.CoordinatedImplementationRequired"/> and <see cref="ChangeProposal.NatoEffectiveDate"/>
        /// values are correct.
        /// </summary>
        /// <param name="changeProposal"><see cref="ChangeProposal"/> to validate.</param>
        /// <param name="modelErrors">Model errors to add to.</param>
        private void ValidateCirNed(ChangeProposal changeProposal, Dictionary<string, string> modelErrors)
        {
            if (changeProposal.NatoEffectiveDate.HasValue && changeProposal.CoordinatedImplementationRequired == false)
            {
                modelErrors.Add(nameof(changeProposal.NatoEffectiveDate), "NED cannot be set without selecting CIR.");
            }

            if (changeProposal.CoordinatedImplementationRequired && changeProposal.NatoEffectiveDate.HasValue == false)
            {
                modelErrors.Add(nameof(changeProposal.NatoEffectiveDate), "NED is required when CIR is selected.");
            }
        }
    }
}
