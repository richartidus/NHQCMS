using System;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels
{
    /// <summary>
    /// The base builder for updating a <see cref="CapabilityTeamDocument"/>.
    /// </summary>
    public abstract class BaseUpdateCapabilityTeamDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// The current user.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// Builder to create <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        private readonly IClassificationService _classificationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseUpdateCapabilityTeamDocumentDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">The current user that is building the view model.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder to create <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder to build a <see cref="ClassificationEditorModel"/>.</param>
        public BaseUpdateCapabilityTeamDocumentDetailsViewModelBuilder(
            UnitOfWork unitOfWork,
            User currentUser,
            IClassificationService classificationService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            if (currentUser == null)
            {
                throw new ArgumentNullException(nameof(currentUser), "Current user cannot be null.");
            }

            _currentUser = currentUser;
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null.");
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder));
            _classificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder));
            UnitOfWork = unitOfWork;
        }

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
        protected BaseUpdateCapabilityTeamDocumentViewModel BaseViewModel { get; set; }

        /// <summary>
        /// Append properties to an existing view model.
        /// </summary>
        /// <param name="viewModel">View model to append properties to.</param>
        protected void ConstructViewModel(BaseUpdateCapabilityTeamDocumentViewModel viewModel)
        {
            if (BaseViewModel == null)
            {
                viewModel.Title = BaseDocument.Title;
            }

            viewModel.DocumentId = BaseDocument.Id;
            viewModel.RevisionId = BaseDocument.GetLatestCreatedRevision().Id;
            viewModel.IsFirstRevision = BaseDocument.Revisions.Count == 1;
            viewModel.Classification = _classificationEditorModelBuilder
                .SetSelectedClassification(BaseDocument.Classification.Id)
                .Build();
            if (BaseDocument.Releasability.Name == Releasability.NoneName)
            {
                viewModel.Releasability = _releasabilityEditorModelBuilder
                    .SetEditorUser(_currentUser)
                    .SetModelBuilding(viewModel.Releasability)
                    .Build();
            }
            else if (BaseDocument.Releasability.Name != Releasability.NoneName)
            {
                viewModel.Releasability = _releasabilityEditorModelBuilder
                    .SetEditorUser(_currentUser)
                    .SetModelBuilding(viewModel.Releasability)
                    .SetSelectedReleasability(BaseDocument.Releasability)
                    .Build();
            }
        }
    }
}