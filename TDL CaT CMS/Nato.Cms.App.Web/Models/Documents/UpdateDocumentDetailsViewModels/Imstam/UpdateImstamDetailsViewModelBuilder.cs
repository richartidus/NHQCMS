using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Imstam
{
    /// <summary>
    /// Builder for building a <see cref="UpdateImstamDetailsViewModel"/>.
    /// </summary>
    public class UpdateImstamDetailsViewModelBuilder : BaseUpdateImsDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// The view model being built.
        /// </summary>
        private UpdateImstamDetailsViewModel _modelBeingBuilt;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateImstamDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="currentUser">The current user.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for building a <see cref="ReleasabilityEditorModel"/>.</param>
        public UpdateImstamDetailsViewModelBuilder(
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
        /// <param name="imstamDocument">The domain model to build the view model with.</param>
        /// <returns>This builder.</returns>
        public UpdateImstamDetailsViewModelBuilder WithImstamDocument(ImstamDocument imstamDocument)
        {
            BaseDocument = imstamDocument;
            return this;
        }

        /// <summary>
        /// Method for setting the view model to get selected values from.
        /// </summary>
        /// <param name="viewModel">The view model to get the selected values from</param>
        /// <returns>This builder.</returns>
        public UpdateImstamDetailsViewModelBuilder WithViewModel(UpdateImstamDetailsViewModel viewModel)
        {
            BaseViewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>The view model.</returns>
        public UpdateImstamDetailsViewModel Build()
        {
            if (BaseDocument == null
                && BaseViewModel != null)
            {
                var viewModel = BaseViewModel as UpdateImstamDetailsViewModel;
                _modelBeingBuilt = new UpdateImstamDetailsViewModel(viewModel);
            }
            else
            {
                _modelBeingBuilt = new UpdateImstamDetailsViewModel(BaseDocument as ImstamDocument);
            }

            PopulateImsProperties(_modelBeingBuilt);

            return _modelBeingBuilt;
        }
    }
}