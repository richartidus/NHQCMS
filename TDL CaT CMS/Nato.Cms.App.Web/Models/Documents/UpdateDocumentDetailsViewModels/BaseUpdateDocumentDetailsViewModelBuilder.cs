using System;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels
{
    /// <summary>
    /// The base builder for updating a <see cref="CapabilityTeamDocument"/>.
    /// </summary>
    public abstract class BaseUpdateDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseUpdateDocumentDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">The current user that is building the view model.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder to create <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder to build a <see cref="ClassificationEditorModel"/>.</param>
        public BaseUpdateDocumentDetailsViewModelBuilder(
            UnitOfWork unitOfWork,
            User currentUser,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
        {
            CurrentUser = currentUser
                ?? throw new ArgumentNullException(nameof(currentUser), "Current user cannot be null.");
            ReleasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder));
            ClassificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder));
            UnitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
        }

        /// <summary>
        /// Gets the current user.
        /// </summary>
        protected User CurrentUser { get; private set; }

        /// <summary>
        /// Gets the builder to create <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        protected ReleasabilityEditorModelBuilder ReleasabilityEditorModelBuilder { get; private set; }

        /// <summary>
        /// Gets the builder for building a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        protected ClassificationEditorModelBuilder ClassificationEditorModelBuilder { get; private set; }

        /// <summary>
        /// Gets the Unit of work for interaction with the database.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Gets or sets the Document that is currently being built.
        /// </summary>
        protected Document BaseDocument { get; set; }

        /// <summary>
        /// Gets or sets the view model that is currently being built.
        /// </summary>
        protected BaseUpdateDocumentViewModel BaseViewModel { get; set; }

        /// <summary>
        /// Append properties to an existing view model.
        /// </summary>
        /// <param name="viewModel">View model to append properties to.</param>
        protected void ConstructViewModel(BaseUpdateDocumentViewModel viewModel)
        {
            if (BaseViewModel == null)
            {
                viewModel.Title = BaseDocument.GetUnpublishedRevision() != null ?
                    (BaseDocument.GetUnpublishedRevision().Title ?? BaseDocument.Title) :
                    BaseDocument.Title;
            }

            viewModel.DocumentId = BaseDocument.Id;
            viewModel.RevisionId = BaseDocument.GetLatestCreatedRevision().Id;
            viewModel.IsFirstRevision = BaseDocument.Revisions.Count == 1;
            viewModel.Classification = ClassificationEditorModelBuilder
                .SetSelectedClassification(BaseDocument.Classification.Id)
                .Build();
            viewModel.Releasability = ReleasabilityEditorModelBuilder
                .SetEditorUser(CurrentUser)
                .SetModelBuilding(viewModel.Releasability)
                .SetSelectedReleasability(BaseDocument.Releasability)
                .Build();
        }
    }
}