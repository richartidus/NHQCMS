using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Imswm
{
    /// <summary>
    /// Builder for building an <see cref="UpdateImswmDetailsViewModel"/>.
    /// </summary>
    public class UpdateImswmDetailsViewModelBuilder : BaseUpdateImsDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// The view model being built.
        /// </summary>
        private UpdateImswmDetailsViewModel _modelBeingBuilt;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateImswmDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="currentUser">The current user.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for building a <see cref="ReleasabilityEditorModel"/>.</param>
        public UpdateImswmDetailsViewModelBuilder(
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
        /// <param name="ImswmDocument">The domain model to build the view model with.</param>
        /// <returns>This builder.</returns>
        public UpdateImswmDetailsViewModelBuilder WithImswmDocument(ImswmDocument ImswmDocument)
        {
            BaseDocument = ImswmDocument;
            return this;
        }

        /// <summary>
        /// Method for setting the view model to get selected values from.
        /// </summary>
        /// <param name="viewModel">The view model to get the selected values from</param>
        /// <returns>This builder.</returns>
        public UpdateImswmDetailsViewModelBuilder WithViewModel(UpdateImswmDetailsViewModel viewModel)
        {
            BaseViewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>The view model.</returns>
        public UpdateImswmDetailsViewModel Build()
        {
            if (BaseDocument == null
                && BaseViewModel != null)
            {
                _modelBeingBuilt = BaseViewModel as UpdateImswmDetailsViewModel;
                _modelBeingBuilt.BuildSelectListOptions();
            }
            else
            {
                _modelBeingBuilt = new UpdateImswmDetailsViewModel(BaseDocument as ImswmDocument);
            }

            PopulateImsProperties(_modelBeingBuilt);

            return _modelBeingBuilt;
        }
    }
}