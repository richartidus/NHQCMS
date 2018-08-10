using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.GeneralDocuments
{
    /// <summary>
    /// Builder for creating a <see cref="UpdateGeneralDocumentDetailsViewModel"/>.
    /// </summary>
    public class UpdateGeneralDocumentDetailsViewModelBuilder : BaseUpdateCapabilityTeamDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateGeneralDocumentDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="user">User that is creating the view model.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder to create <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder to build a <see cref="ClassificationEditorModel"/>.</param>
        public UpdateGeneralDocumentDetailsViewModelBuilder(
            UnitOfWork unitOfWork,
            User user,
            IClassificationService classificationService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, user, classificationService, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
        }

        /// <summary>
        /// Gets the General Document currently being constructed.
        /// </summary>
        private GeneralDocument Document => BaseDocument as GeneralDocument;

        /// <summary>
        /// Gets the existing view model to construct with.
        /// </summary>
        private UpdateGeneralDocumentDetailsViewModel ViewModel => BaseViewModel as UpdateGeneralDocumentDetailsViewModel;

        /// <summary>
        /// Set the <see cref="UpdateGeneralDocumentDetailsViewModel"/> to construct the view model from.
        /// </summary>
        /// <param name="viewModel">View model to construct the view model form.</param>
        /// <returns>Builder with the <see cref="UpdateGeneralDocumentDetailsViewModel"/> set to construct from. </returns>
        public UpdateGeneralDocumentDetailsViewModelBuilder WithViewModel(UpdateGeneralDocumentDetailsViewModel viewModel)
        {
            BaseViewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Set the <see cref="GeneralDocument"/> to construct the view model from.
        /// </summary>
        /// <param name="generalDocument">General Document to construct the view model from.</param>
        /// <returns>Builder with the <see cref="GeneralDocument"/> set to construct from.</returns>
        public UpdateGeneralDocumentDetailsViewModelBuilder WithGeneralDocument(GeneralDocument generalDocument)
        {
            BaseDocument = generalDocument;
            return this;
        }

        /// <summary>
        /// Build the <see cref="UpdateGeneralDocumentDetailsViewModel"/>.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        /// <exception cref="BuilderException">Thrown if an incorrect build has occured.</exception>
        public UpdateGeneralDocumentDetailsViewModel Build()
        {
            Validate();

            return ConstructViewModel();
        }

        /// <summary>
        /// Validates that the builder is in a correct state to build.
        /// </summary>
        /// <exception cref="BuilderException">Thrown if the builder is not in a correct state.</exception>
        private void Validate()
        {
            if (Document == null)
            {
                throw new BuilderException($"{nameof(WithGeneralDocument)} not called. General Document is null.", nameof(WithGeneralDocument));
            }
        }

        /// <summary>
        /// Construct the view model.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        private UpdateGeneralDocumentDetailsViewModel ConstructViewModel()
        {
            var viewModel = (ViewModel == null) ? new UpdateGeneralDocumentDetailsViewModel() : ViewModel;
            ConstructViewModel(viewModel);

            return viewModel;
        }
    }
}