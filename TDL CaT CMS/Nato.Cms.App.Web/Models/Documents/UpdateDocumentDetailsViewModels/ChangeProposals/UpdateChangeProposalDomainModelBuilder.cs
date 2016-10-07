using System;
using System.Linq;
using Nato.Cms.App.Web.Helpers;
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
        /// Releasability Members Helper for retrieving the correct <see cref="Releasability"/>.
        /// </summary>
        private ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateChangeProposalDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="releasabilityHelper">Releasability Helper to retrieve a <see cref="Releasability"/> from the view model.</param>
        public UpdateChangeProposalDomainModelBuilder(UnitOfWork unitOfWork, ReleasabilityMembersHelper releasabilityHelper)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            if (releasabilityHelper == null)
            {
                throw new ArgumentNullException(nameof(releasabilityHelper), "Releasability Helper cannot be null.");
            }

            _unitOfWork = unitOfWork;
            _releasabilityMembersHelper = releasabilityHelper;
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
        public ChangeProposal Build()
        {
            Validate();
            var constructedChangeProposal = default(ChangeProposal);

            var existingChangeProposal = _unitOfWork.GetRepository<ChangeProposal>().Get(_changeProposalViewModel.ChangeProposalId);
            var revision = existingChangeProposal.Revisions.FirstOrDefault(changeProposalRevision => changeProposalRevision.Id == _changeProposalViewModel.RevisionId);
            if (_changeProposalViewModel.ConfigurationItemId == existingChangeProposal.ConfigurationItem.Id)
            {
                constructedChangeProposal = existingChangeProposal;
            }
            else
            {
                // Create a new Change Proposal with a new document number.
                constructedChangeProposal = GetNewChangeProposal(existingChangeProposal, revision);
            }

            constructedChangeProposal.CoordinatedImplementationRequired = _changeProposalViewModel.Cir;
            constructedChangeProposal.NatoEffectiveDate = _changeProposalViewModel.Ned;
            constructedChangeProposal.Title = _changeProposalViewModel.Title;
            revision.Releasability = _releasabilityMembersHelper
                .DetermineReleasabilityFromViewModel(_changeProposalViewModel.ReleasabilityId, _changeProposalViewModel.OriginatorsChoice.Members);
            revision.Classification = _unitOfWork.GetRepository<Classification>().Get(_changeProposalViewModel.ClassificationId);

            return constructedChangeProposal;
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
        /// <param name="existingRevision">The existing revision for the <see cref="ChangeProposal"/>.</param>
        /// <returns>A new Change Proposal object, with a new Document Number.</returns>
        private ChangeProposal GetNewChangeProposal(ChangeProposal existingChangeProposal, Revision existingRevision)
        {
            var documentNumberGenerator = new ChangeProposalNumberGenerator(_unitOfWork);
            var changeProposalType = _unitOfWork.GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType();
            var proposalType = existingChangeProposal.IsMultiDocumentChangeProposal ? ChangeProposalType.MultiLink : ChangeProposalType.SingleLink;
            var configurationItem = _unitOfWork.GetRepository<ConfigurationItem>().Get(_changeProposalViewModel.ConfigurationItemId);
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

            changeProposal.Revisions.Add(existingRevision);

            return changeProposal;
        }
    }
}