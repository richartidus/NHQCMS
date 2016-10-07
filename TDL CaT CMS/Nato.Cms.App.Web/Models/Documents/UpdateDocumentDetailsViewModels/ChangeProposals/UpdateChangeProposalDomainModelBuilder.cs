using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals
{
    /// <summary>
    /// Builder for a <see cref="ChangeProposal"/> entity, from a <see cref="UpdateChangeProposalDetailsViewModel"/>.
    /// </summary>
    public class UpdateChangeProposalDomainModelBuilder
    {
        /// <summary>
        /// View model to construct the domain model with.
        /// </summary>
        private UpdateChangeProposalDetailsViewModel _changeProposalViewModel;

        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateChangeProposalDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public UpdateChangeProposalDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Set the view model to use to construct the domain model.
        /// </summary>
        /// <param name="viewModel">View model to construct the domain model with.</param>
        /// <returns>Builder with the view model set.</returns>
        public UpdateChangeProposalDomainModelBuilder WithViewModel(UpdateChangeProposalDetailsViewModel viewModel)
        {
            _changeProposalViewModel = viewModel;

            return this;
        }

        /// <summary>
        /// Construct the domain model from the view model set.
        /// </summary>
        /// <returns>Change Proposal, constructed from the view model set.</returns>
        public ChangeProposal ToDomainModel()
        {
            Validate();
            var constructedChangeProposal = default(ChangeProposal);
            var existingChangeProposal = _unitOfWork.GetRepository<ChangeProposal>().Get(_changeProposalViewModel.ChangeProposalId);
            var revision = existingChangeProposal.Revisions.FirstOrDefault(changeProposalRevision => changeProposalRevision.Id == _changeProposalViewModel.RevisionId);
            if (_changeProposalViewModel.ConfigurationItemId == existingChangeProposal.ConfigurationItem.Id)
            {
                constructedChangeProposal = UpdateExistingChangeProposal(existingChangeProposal);
            }
            else
            {
                // Create a new Change Proposal with a new document number.
                constructedChangeProposal = GetNewChangeProposal(existingChangeProposal);
            }

            return existingChangeProposal;
        }

        /// <summary>
        /// Validate that the builder is in a state to build.
        /// </summary>
        /// <exception cref="BuilderException">Thrown if the builder is in not in a state to build.</exception>
        private void Validate()
        {
            if (_changeProposalViewModel == null)
            {
                throw new BuilderException(
                    $"{nameof(WithViewModel)} not called or set to null.",
                    nameof(WithViewModel));
            }
        }

        /// <summary>
        /// Create a new Change Proposal object, with a new Document Number,
        /// </summary>
        /// <param name="existingChangeProposal">The existing change proposal to construct the change proposal from.</param>
        /// <returns>A new Change Proposal object, with a new Document Number.</returns>
        private ChangeProposal GetNewChangeProposal(ChangeProposal existingChangeProposal)
        {
            var documentNumberGenerator = new ChangeProposalNumberGenerator(_unitOfWork);
            var changeProposalType = _unitOfWork.GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType();
            var proposalType = existingChangeProposal.IsMultiDocumentChangeProposal ? ChangeProposalType.MultiLink : ChangeProposalType.SingleLink;
            var configurationItem = _unitOfWork.GetRepository<ConfigurationItem>().Get(existingChangeProposal.ConfigurationItem.Id);
            var changeProposalLongNumber = documentNumberGenerator.SetChangeProposalType(proposalType)
                .SetConfigurationItem(_unitOfWork.GetRepository<ConfigurationItem>().Get(_changeProposalViewModel.ConfigurationItemId))
                .SetMultiDocumentGroup(existingChangeProposal.ChangeProposalGroup as MultiDocumentGroup)
                .SetMeeting(existingChangeProposal.GetLatestCreatedRevision().Meeting)
                .SetOriginator(existingChangeProposal.Originator)
                .GetNumber();

            var changeProposalNumber = documentNumberGenerator.GetNextChangeProposalNumber();
            var changeProposal = new ChangeProposal(
                changeProposalLongNumber,
                existingChangeProposal.Originator,
                configurationItem,
                changeProposalNumber,
                changeProposalType,
                existingChangeProposal.Id);

            return changeProposal;
        }

        private ChangeProposal UpdateExistingChangeProposal(ChangeProposal existingchangeProposal)
        {

        }
    }
}