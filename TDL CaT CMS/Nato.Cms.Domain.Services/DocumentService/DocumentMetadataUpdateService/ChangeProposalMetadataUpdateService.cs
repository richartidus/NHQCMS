using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService
{
    /// <summary>
    /// Service for updating the metadata for a <see cref="ChangeProposal"/>.
    /// </summary>
    public class ChangeProposalMetadataUpdateService : CapabilityTeamMetadataUpdateService<ChangeProposal>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalMetadataUpdateService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentRevisionService">Service for interacting with SharePoint Revision files.</param>
        /// <param name="permissionChecker">Permission checker for checking permissions.</param>
        public ChangeProposalMetadataUpdateService(UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService, IPermissionChecker permissionChecker)
            : base(unitOfWork, documentRevisionService, permissionChecker)
        {
        }

        /// <summary>
        /// Validate that the provided change proposal is in a valid state.
        /// </summary>
        /// <param name="changeProposal">Change Proposal to validate.</param>
        /// <param name="user">User performing the operation.</param>
        /// <exception cref="ModelInvalidException">Exception thrown when provided model is invalid.</exception>
        protected override void Validate(ChangeProposal changeProposal, User user)
        {
            base.Validate(changeProposal, user);

            var modelErrors = new Dictionary<string, string>();

            ValidateSelectedConfigurationItem(changeProposal, modelErrors);
            ValidateConfigurationItemEdition(changeProposal, modelErrors);
            ValidateCirNed(changeProposal, modelErrors);

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Validates that the selected <see cref="ConfigurationItem"/> is valid for the provided <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="changeProposal"><see cref="ChangeProposal"/> to validate.</param>
        /// <param name="modelErrors">Model errors to add to if the model is invalid.</param>
        private void ValidateSelectedConfigurationItem(ChangeProposal changeProposal, Dictionary<string, string> modelErrors)
        {
            var selectableConfigurationItems = UnitOfWork.GetRepository<ConfigurationItem>()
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
            if (changeProposal.TargetEdition != null)
            {
                if (changeProposal.ConfigurationItem.Editions.Contains(changeProposal.TargetEdition) == false)
                {
                    modelErrors.Add(nameof(changeProposal.TargetEdition), "Invalid Configuration Item Edition selected.");
                }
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
