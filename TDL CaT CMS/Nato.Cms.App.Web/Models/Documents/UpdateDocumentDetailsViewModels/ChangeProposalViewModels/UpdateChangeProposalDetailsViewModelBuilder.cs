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

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposalViewModels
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
            return new UpdateChangeProposalDetailsViewModel()
            {
                ChangeProposalId = _changeProposal.Id,
                Title = _changeProposal.Title,
                Cir = _changeProposal.CoordinatedImplementationRequired,
                Ned = _changeProposal.NatoEffectiveDate,
                IsFirstRevision = _changeProposal.Revisions.Count == 1,
                ReleasabilityId = _changeProposal.Releasability.Id,
                ClassificationId = _changeProposal.Classification.Id,
                ConfigurationItemId = _changeProposal.ConfigurationItem.Id,
                ConfigurationItemEditionId = _changeProposal.TargetEdition?.Id,
                Releasabilities = _releasabilityHelper.GetReleasabilitiesSelectList(),
                Classifications = GetClassificationsSelectList(),
                ConfigurationItems = GetConfigurationItemsSelectList(),
                ConfigurationItemEditions = GetConfigurationItemEditionsSelectList(),
                OriginatorsChoiceReleasability = _unitOfwork.GetRepository<Releasability>().GetOriginatorsChoice(),
                OriginatorsChoice = GetOriginatorsChoiceModal()
            };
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
        /// Retrieve the modal for the Originators Choice.
        /// </summary>
        /// <returns>Modal for the Originators Choice.</returns>
        private ReleasabilityMembersViewModelModal GetOriginatorsChoiceModal()
        {
            return new ReleasabilityMembersViewModelModal()
            {
                Members = _releasabilityMembersHelper.PopulateCommunityNations(
                    new ReleasabilityMembersViewModel(),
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
        /// <returns>Select list containing <see cref="ConfigurationItemEdition"/> entities.</returns>
        private SelectList GetConfigurationItemEditionsSelectList()
        {
            var configurationItemEditions = _unitOfwork.GetRepository<ConfigurationItemEdition>()
                .Get()
                .Where(edition => edition.ConfigurationItem.Id == _changeProposal.ConfigurationItem.Id);

            return new SelectList(configurationItemEditions.OrderBy(edition => edition.Name), "Id", "Name");
        }
    }
}