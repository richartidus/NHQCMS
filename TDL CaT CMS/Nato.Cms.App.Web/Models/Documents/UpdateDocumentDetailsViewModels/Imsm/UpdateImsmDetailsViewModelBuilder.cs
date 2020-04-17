using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Imsm
{
    /// <summary>
    /// Builder for building an <see cref="UpdateImsmDetailsViewModel"/>.
    /// </summary>
    public class UpdateImsmDetailsViewModelBuilder : BaseUpdateImsDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// The view model being built.
        /// </summary>
        private UpdateImsmDetailsViewModel _modelBeingBuilt;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateImsmDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="currentUser">The current user.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for building a <see cref="ReleasabilityEditorModel"/>.</param>
        public UpdateImsmDetailsViewModelBuilder(
            UnitOfWork unitOfWork,
            User currentUser,
            ClassificationEditorModelBuilder classificationEditorModelBuilder,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder)
            : base(unitOfWork, currentUser, classificationEditorModelBuilder, releasabilityEditorModelBuilder)
        {
        }

        /// <summary>
        /// Method for setting the domain model to build the view model with.
        /// </summary>
        /// <param name="imsmDocument">The domain model to build the view model with.</param>
        /// <returns>This builder.</returns>
        public UpdateImsmDetailsViewModelBuilder WithImsmDocument(ImsmDocument imsmDocument)
        {
            BaseDocument = imsmDocument;
            return this;
        }

        /// <summary>
        /// Method for setting the view model to get selected values from.
        /// </summary>
        /// <param name="viewModel">The view model to get the selected values from</param>
        /// <returns>This builder.</returns>
        public UpdateImsmDetailsViewModelBuilder WithViewModel(UpdateImsmDetailsViewModel viewModel)
        {
            BaseViewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>The view model.</returns>
        public UpdateImsmDetailsViewModel Build()
        {
            if (BaseDocument == null
                && BaseViewModel != null)
            {
                _modelBeingBuilt = BaseViewModel as UpdateImsmDetailsViewModel;
                _modelBeingBuilt.BuildSelectListOptions();
            }
            else
            {
                _modelBeingBuilt = new UpdateImsmDetailsViewModel(BaseDocument as ImsmDocument);
            }

            PopulateImsProperties(_modelBeingBuilt);

            return _modelBeingBuilt;
        }
    }
}