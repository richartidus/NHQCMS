using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals
{
    /// <summary>
    /// Builder for constructing a <see cref="UpdateChangeProposalDetailsViewModel"/>.
    /// </summary>
    public class UpdateChangeProposalDetailsViewModelBuilder : BaseUpdateDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateChangeProposalDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">Current user that is building the view model.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder to create <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder to build a <see cref="ClassificationEditorModel"/></param>
        public UpdateChangeProposalDetailsViewModelBuilder(
            UnitOfWork unitOfWork,
            User currentUser,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, currentUser, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
        }

        /// <summary>
        /// Gets the Change Proposal currently being constructed.
        /// </summary>
        private ChangeProposal ChangeProposal => BaseDocument as ChangeProposal;

        /// <summary>
        /// Gets the existing view model to construct with.
        /// </summary>
        private UpdateChangeProposalDetailsViewModel ViewModel => BaseViewModel as UpdateChangeProposalDetailsViewModel;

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
        /// Set the <see cref="Domain.Models.ChangeProposal"/> to construct the view model from.
        /// </summary>
        /// <param name="changeProposal">Change Proposal to construct the view model from.</param>
        /// <returns>Builder with the <see cref="Domain.Models.ChangeProposal"/> set to construct from.</returns>
        public UpdateChangeProposalDetailsViewModelBuilder WithChangeProposal(ChangeProposal changeProposal)
        {
            BaseDocument = changeProposal;
            return this;
        }

        /// <summary>
        /// Set the <see cref="UpdateChangeProposalDetailsViewModel"/> to construct the view model from.
        /// </summary>
        /// <param name="viewModel">View model to construct the view model form.</param>
        /// <returns>Builder with the <see cref="UpdateChangeProposalDetailsViewModel"/> set to construct from. </returns>
        public UpdateChangeProposalDetailsViewModelBuilder WithViewModel(UpdateChangeProposalDetailsViewModel viewModel)
        {
            BaseViewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Construct the view model.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        private UpdateChangeProposalDetailsViewModel ConstructViewModel()
        {
            var viewModel = (ViewModel == null) ? new UpdateChangeProposalDetailsViewModel() : ViewModel;
            ConstructViewModel(viewModel);

            if (ViewModel == null)
            {
                viewModel.Cir = ChangeProposal.CoordinatedImplementationRequired;
                viewModel.Ned = ChangeProposal.NatoEffectiveDate;
                viewModel.NationalCode = ChangeProposal.NationalCode;
                viewModel.ConfigurationItemId = ChangeProposal.ConfigurationItem.Id;
                viewModel.ConfigurationItemEditionId = ChangeProposal.TargetEdition?.Id;
                viewModel.ConfigurationItemEditions = GetConfigurationItemEditionsSelectList(ChangeProposal.ConfigurationItem.Id);
                viewModel.Title = GetLatestTitle();
            }
            else
            {
                viewModel.ConfigurationItemEditions = GetConfigurationItemEditionsSelectList(ViewModel.ConfigurationItemId);
            }

            viewModel.ConfigurationItems = GetConfigurationItemsSelectList();

            return viewModel;
        }

        /// <summary>
        /// Validates that the builder is in a correct state to build.
        /// </summary>
        /// <exception cref="BuilderException">Thrown if the builder is not in a correct state.</exception>
        private void Validate()
        {
            if (ChangeProposal == null)
            {
                throw new BuilderException($"{nameof(WithChangeProposal)} not called. Change Proposal is null.", nameof(WithChangeProposal));
            }

            if (ChangeProposal.PaperType != PaperType.ChangeProposal)
            {
                throw new BuilderException(
                    $"The document is of type {ChangeProposal.PaperType}. " +
                    $"Only document types of type {nameof(PaperType.ChangeProposal)} are accepted.", nameof(BaseDocument.PaperType));
            }
        }

        /// <summary>
        /// Gets a SelectList of configuration items ordered by name.
        /// </summary>
        /// <returns>SelectList of configuration items ordered by name.</returns>
        private SelectList GetConfigurationItemsSelectList()
        {
            var configurationItems = UnitOfWork.GetRepository<ConfigurationItem>()
                .Get()
                .Where(configurationItem => configurationItem.Group.Id == ChangeProposal.Group.Id);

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
            var configurationItemEditions = UnitOfWork.GetRepository<ConfigurationItemEdition>()
                .Get()
                .Where(edition => edition.ConfigurationItem.Id == configurationItemId);

            return new SelectList(configurationItemEditions.OrderBy(edition => edition.Name), "Id", "Name");
        }

        /// <summary>
        /// Retrieve the Title of the <see cref="ChangeProposal"/> item.
        /// </summary>
        /// <returns>The Title of the <see cref="ChangeProposal"/> item.</returns>
        private string GetLatestTitle()
        {
            string output = null;
            if (ChangeProposal.GetUnpublishedRevision() != null)
            {
                var unpublishedRevision = ChangeProposal.GetUnpublishedRevision();
                output = unpublishedRevision.Title;
            }

            if (ChangeProposal.GetLatestPublishedRevision() != null && string.IsNullOrEmpty(output))
            {
                var publishedRevision = ChangeProposal.GetLatestPublishedRevision();
                output = publishedRevision.Title;
            }

            return output ?? ChangeProposal.Title;
        }
    }
}