using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Ac322
{
    /// <summary>
    /// Builder for building a <see cref="UpdateAc322DetailsViewModel"/>.
    /// </summary>
    public class UpdateAc322DetailsViewModelBuilder : BaseUpdateImsDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// The view model being built.
        /// </summary>
        private UpdateAc322DetailsViewModel _modelBeingBuilt;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322DetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="currentUser">The current user.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for building a <see cref="ReleasabilityEditorModel"/>.</param>
        public UpdateAc322DetailsViewModelBuilder(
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
        /// <param name="ac322Document">The domain model to build the view model with.</param>
        /// <returns>This builder.</returns>
        public UpdateAc322DetailsViewModelBuilder WithAc322Document(Ac322Document ac322Document)
        {
            BaseDocument = ac322Document as Ac322Document;
            return this;
        }

        /// <summary>
        /// Method for setting the view model to get selected values from.
        /// </summary>
        /// <param name="viewModel">The view model to get the selected values from</param>
        /// <returns>This builder.</returns>
        public UpdateAc322DetailsViewModelBuilder WithViewModel(UpdateAc322DetailsViewModel viewModel)
        {
            BaseViewModel = viewModel as UpdateAc322DetailsViewModel;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>The view model.</returns>
        public UpdateAc322DetailsViewModel Build()
        {
            if (BaseDocument == null
                && BaseViewModel != null)
            {
                var viewModel = BaseViewModel as UpdateAc322DetailsViewModel;
                _modelBeingBuilt = new UpdateAc322DetailsViewModel(viewModel);
            }
            else
            {
                _modelBeingBuilt = new UpdateAc322DetailsViewModel(BaseDocument as Ac322Document);
            }

            PopulateImsProperties(_modelBeingBuilt);

            return _modelBeingBuilt;
        }
    }
}