using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;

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
        /// Revision to construct the view model with.
        /// </summary>
        private Revision _revision;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateChangeProposalDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">Current user that is building the view model.</param>
        public UpdateChangeProposalDetailsViewModelBuilder(UnitOfWork unitOfWork, User currentUser)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), $"Unit of Work cannot be null.");
            }

            if (currentUser == null)
            {
                throw new ArgumentNullException(nameof(currentUser), $"Current user cannot be null.");
            }

            _unitOfwork = unitOfWork;
            _releasabilityHelper = new ReleasabilityHelper(currentUser, unitOfWork.GetRepository<Releasability>());
        }

        /// <summary>
        /// Gets the change proposal to construct the view model with.
        /// </summary>
        private ChangeProposal ChangeProposal => _revision.Document as ChangeProposal;

        /// <summary>
        /// Set the <see cref="ChangeProposal"/> to construct the view model from.
        /// </summary>
        /// <param name="revision">Revision to construct the view model from.</param>
        /// <returns>Builder with the <see cref="ChangeProposal"/> set to construct from.</returns>
        public UpdateChangeProposalDetailsViewModelBuilder WithRevision(Revision revision)
        {
            _revision = revision;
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
                ChangeProposalId = ChangeProposal.Id,
                Title = ChangeProposal.Title,
                CIR = ChangeProposal.CoordinatedImplementationRequired,
                NED = ChangeProposal.NatoEffectiveDate,
                IsFirstRevision = _revision.IsInitialRevision,
                ReleasabilityId = ChangeProposal.Releasability.Id,
                ClassificationId = ChangeProposal.Classification.Id,
                ConfigurationItemId = ChangeProposal.ConfigurationItem.Id,
                ConfigurationItemEditionId = ChangeProposal.TargetEdition?.Id,
                Releasabilities = _releasabilityHelper.GetReleasabilitiesSelectList(),
                Classifications = GetClassificationsSelectList(),
                ConfigurationItems = GetConfigurationItemsSelectList()
            };
        }

        /// <summary>
        /// Validates that the builder is in a correct state to build.
        /// </summary>
        /// <exception cref="BuilderException">Thrown if the builder is not in a correct state.</exception>
        private void Validate()
        {
            if (_revision == null)
            {
                throw new BuilderException($"{nameof(WithRevision)} not called. Change Proposal is null.", nameof(WithRevision));
            }

            if (_revision.Document.PaperType != PaperType.ChangeProposal)
            {
                throw new BuilderException(
                    $"The provided revision's parent document is of type {_revision.Document.PaperType}. " +
                    $"Only document types of type {nameof(PaperType.ChangeProposal)} are accepted.", nameof(Document.PaperType));
            }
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
                .Get(configurationItem => configurationItem.Group.Id == ChangeProposal.SubmittedTo().Id);

            var configurationItemsList = new SelectList(
                configurationItems.OrderBy(configurationItem => configurationItem.Name),
                "Id",
                "Name");
            return configurationItemsList;
        }
    }
}