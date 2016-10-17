using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals
{
    /// <summary>
    /// Builder for constructing a <see cref="UpdateChangeProposalDetailsViewModel"/>.
    /// </summary>
    public class UpdateChangeProposalDetailsViewModelBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfwork;

        /// <summary>
        /// Helper for interacting with <see cref="Releasabilities"/>.
        /// </summary>
        private readonly ReleasabilityHelper _releasabilityHelper;

        /// <summary>
        /// Helper for constructing a <see cref="ReleasabilityMembersViewModel"/> model.
        /// </summary>
        private readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// The current user.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// Revision to construct the view model with.
        /// </summary>
        private ChangeProposal _changeProposal;

        /// <summary>
        /// Existing view model to construct with.
        /// </summary>
        private UpdateChangeProposalDetailsViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateChangeProposalDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">Current user that is building the view model.</param>
        public UpdateChangeProposalDetailsViewModelBuilder(UnitOfWork unitOfWork, User currentUser)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            if (currentUser == null)
            {
                throw new ArgumentNullException(nameof(currentUser), "Current user cannot be null.");
            }

            _unitOfwork = unitOfWork;
            _currentUser = currentUser;
            _releasabilityHelper = new ReleasabilityHelper(currentUser, unitOfWork.GetRepository<Releasability>());
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
        }

        /// <summary>
        /// Set the <see cref="ChangeProposal"/> to construct the view model from.
        /// </summary>
        /// <param name="changeProposal">Change Proposal to construct the view model from.</param>
        /// <returns>Builder with the <see cref="ChangeProposal"/> set to construct from.</returns>
        public UpdateChangeProposalDetailsViewModelBuilder WithChangeProposal(ChangeProposal changeProposal)
        {
            _changeProposal = changeProposal;
            return this;
        }

        /// <summary>
        /// Set the <see cref="UpdateChangeProposalDetailsViewModel"/> to construct the view model from.
        /// </summary>
        /// <param name="viewModel">View model to construct the view model form.</param>
        /// <returns>Builder with the <see cref="UpdateChangeProposalDetailsViewModel"/> set to construct from. </returns>
        public UpdateChangeProposalDetailsViewModelBuilder WithViewModel (UpdateChangeProposalDetailsViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Build the <see cref="UpdateChangeProposalDetailsViewModel"/>.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        public UpdateChangeProposalDetailsViewModel Build()
        {
            Validate();

            return ConstructViewModel();
        }

        /// <summary>
        /// Construct the view model.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        private UpdateChangeProposalDetailsViewModel ConstructViewModel()
        {
            var viewModel = (_viewModel == null) ? new UpdateChangeProposalDetailsViewModel() : _viewModel;

            if (_viewModel == null)
            {
                viewModel.Title = _changeProposal.Title;
                viewModel.Cir = _changeProposal.CoordinatedImplementationRequired;
                viewModel.Ned = _changeProposal.NatoEffectiveDate;
                viewModel.ReleasabilityId = GetReleasabilityId();
                viewModel.ClassificationId = _changeProposal.Classification.Id;
                viewModel.ConfigurationItemId = _changeProposal.ConfigurationItem.Id;
                viewModel.ConfigurationItemEditionId = _changeProposal.TargetEdition?.Id;
                viewModel.ConfigurationItemEditions = GetConfigurationItemEditionsSelectList(_changeProposal.ConfigurationItem.Id);
            }
            else
            {
                viewModel.ConfigurationItemEditions = GetConfigurationItemEditionsSelectList(_viewModel.ConfigurationItemId);
            }

            viewModel.ChangeProposalId = _changeProposal.Id;
            viewModel.RevisionId = _changeProposal.GetLatestCreatedRevision().Id;
            viewModel.IsFirstRevision = _changeProposal.Revisions.Count == 1;
            viewModel.Releasabilities = _releasabilityHelper.GetReleasabilitiesSelectList();
            viewModel.Classifications = GetClassificationsSelectList();
            viewModel.ConfigurationItems = GetConfigurationItemsSelectList();
            viewModel.OriginatorsChoiceReleasability = _unitOfwork.GetRepository<Releasability>().GetOriginatorsChoice();
            viewModel.OriginatorsChoice = GetOriginatorsChoiceModal();

            return viewModel;
        }

        /// <summary>
        /// Validates that the builder is in a correct state to build.
        /// </summary>
        /// <exception cref="BuilderException">Thrown if the builder is not in a correct state.</exception>
        private void Validate()
        {
            if (_changeProposal == null)
            {
                throw new BuilderException($"{nameof(WithChangeProposal)} not called. Change Proposal is null.", nameof(WithChangeProposal));
            }

            if (_changeProposal.PaperType != PaperType.ChangeProposal)
            {
                throw new BuilderException(
                    $"The document is of type {_changeProposal.PaperType}. " +
                    $"Only document types of type {nameof(PaperType.ChangeProposal)} are accepted.", nameof(Document.PaperType));
            }
        }

        /// <summary>
        /// Retrieve the Id of the <see cref="Releasability"/> for the <see cref="ChangeProposal"/>.
        /// </summary>
        /// <returns>Id of the <see cref="Releasability"/> for the <see cref="ChangeProposal"/>.</returns>
        /// <remarks>
        /// If the previously selected <see cref="Releasability"/> was an Originators Choice, the ID returned is
        /// set to the original Originators Choice selection.
        /// </remarks>
        private int GetReleasabilityId()
        {
            var releasabiiltyId = _changeProposal.Releasability.Id;

            if (_changeProposal.Releasability.OriginatorsChoice)
            {
                releasabiiltyId = _unitOfwork.GetRepository<Releasability>().GetOriginatorsChoice().Id;
            }

            return releasabiiltyId;
        }

        /// <summary>
        /// Retrieve the modal for the Originators Choice.
        /// </summary>
        /// <returns>Modal for the Originators Choice.</returns>
        private ReleasabilityMembersViewModelModal GetOriginatorsChoiceModal()
        {
            return new ReleasabilityMembersViewModelModal()
            {
                Members = _releasabilityMembersHelper.PopulateCommunityNations(
                    _changeProposal.Releasability,
                    _unitOfwork.GetRepository<Community>().GetNatoCommunity(),
                    _currentUser.Nationality)
            };
        }

        /// <summary>
        /// Gets a SelectList of classifications ordered by name.
        /// </summary>
        /// <returns>SelectList of classifications ordered by name.</returns>
        private SelectList GetClassificationsSelectList()
        {
            var classificationsList = new SelectList(
                _unitOfwork.GetRepository<Classification>().Get()
                    .OrderBy(classification => classification.Name),
                "Id",
                "Name");
            return classificationsList;
        }

        /// <summary>
        /// Gets a SelectList of configuration items ordered by name.
        /// </summary>
        /// <returns>SelectList of configuration items ordered by name.</returns>
        private SelectList GetConfigurationItemsSelectList()
        {
            var configurationItems = _unitOfwork.GetRepository<ConfigurationItem>()
                .Get()
                .Where(configurationItem => configurationItem.Group.Id == _changeProposal.SubmittedTo().Id);

            var configurationItemsList = new SelectList(
                configurationItems.OrderBy(configurationItem => configurationItem.Name),
                "Id",
                "Name");
            return configurationItemsList;
        }

        /// <summary>
        /// Retrieve the <see cref="SelectList"/> for <see cref="ConfigurationItemEdition"/> items.
        /// </summary>
        /// <param name="configurationItemId">
        /// The Id of the <see cref="ConfigurationItem"/> to retrieve <see cref="ConfigurationItemEdition"/> entities for.
        /// </param>
        /// <returns>Select list containing <see cref="ConfigurationItemEdition"/> entities.</returns>
        private SelectList GetConfigurationItemEditionsSelectList(int configurationItemId)
        {
            var configurationItemEditions = _unitOfwork.GetRepository<ConfigurationItemEdition>()
                .Get()
                .Where(edition => edition.ConfigurationItem.Id == configurationItemId);

            return new SelectList(configurationItemEditions.OrderBy(edition => edition.Name), "Id", "Name");
        }
    }
}