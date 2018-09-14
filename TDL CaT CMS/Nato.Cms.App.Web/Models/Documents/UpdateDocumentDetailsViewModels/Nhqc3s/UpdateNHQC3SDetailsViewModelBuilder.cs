using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Nhqc3s
{
    /// <summary>
    /// Builder for building a <see cref="UpdateNhqc3sDetailsViewModel"/>
    /// </summary>
    public class UpdateNhqc3sDetailsViewModelBuilder : BaseUpdateImsDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// The view model being built.
        /// </summary>
        private UpdateNhqc3sDetailsViewModel _modelBeingBuilt;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateNhqc3sDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="currentUser">The current user.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for building a <see cref="ReleasabilityEditorModel"/>.</param>
        public UpdateNhqc3sDetailsViewModelBuilder(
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
        /// <param name="nhqc3sDocument">The domain model to build the view model with.</param>
        /// <returns>This builder.</returns>
        public UpdateNhqc3sDetailsViewModelBuilder WithNhqc3sDocument(Nhqc3sDocument nhqc3sDocument)
        {
            BaseDocument = nhqc3sDocument as Nhqc3sDocument;
            return this;
        }

        /// <summary>
        /// Method for setting the view model to get selected values from.
        /// </summary>
        /// <param name="viewModel">The view model to get the selected values from</param>
        /// <returns>This builder.</returns>
        public UpdateNhqc3sDetailsViewModelBuilder WithViewModel(UpdateNhqc3sDetailsViewModel viewModel)
        {
            BaseViewModel = viewModel as UpdateNhqc3sDetailsViewModel;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>The view model.</returns>
        public UpdateNhqc3sDetailsViewModel Build()
        {
            if (BaseDocument == null
                && BaseViewModel != null)
            {
                var viewModel = BaseViewModel as UpdateNhqc3sDetailsViewModel;
                _modelBeingBuilt = new UpdateNhqc3sDetailsViewModel(viewModel);
            }
            else
            {
                _modelBeingBuilt = new UpdateNhqc3sDetailsViewModel(BaseDocument as Nhqc3sDocument);
            }

            PopulateImsProperties(_modelBeingBuilt);

            return _modelBeingBuilt;
        }
    }
}