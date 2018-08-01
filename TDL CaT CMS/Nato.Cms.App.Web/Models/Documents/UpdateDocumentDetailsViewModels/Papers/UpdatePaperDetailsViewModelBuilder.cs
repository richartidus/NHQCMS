using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Papers
{
    /// <summary>
    /// Builder for creating a <see cref="UpdatePaperDetailsViewModel"/>.
    /// </summary>
    public class UpdatePaperDetailsViewModelBuilder : BaseUpdateCapabilityTeamDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePaperDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="user">User that is creating the view model.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder to create <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder to create <see cref="ClassificationEditorModel"/>.</param>
        public UpdatePaperDetailsViewModelBuilder(
            UnitOfWork unitOfWork,
            User user,
            IClassificationService classificationService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, user, classificationService, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
        }

        /// <summary>
        /// Gets the Paper currently being constructed.
        /// </summary>
        private Paper Paper => BaseDocument as Paper;

        /// <summary>
        /// Gets the existing view model to construct with.
        /// </summary>
        private UpdatePaperDetailsViewModel ViewModel => BaseViewModel as UpdatePaperDetailsViewModel;

        /// <summary>
        /// Set the <see cref="UpdatePaperDetailsViewModel"/> to construct the view model from.
        /// </summary>
        /// <param name="viewModel">View model to construct the view model form.</param>
        /// <returns>Builder with the <see cref="UpdatePaperDetailsViewModel"/> set to construct from. </returns>
        public UpdatePaperDetailsViewModelBuilder WithViewModel(UpdatePaperDetailsViewModel viewModel)
        {
            BaseViewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Set the <see cref="Domain.Models.Paper"/> to construct the view model from.
        /// </summary>
        /// <param name="paper">Paper to construct the view model from.</param>
        /// <returns>Builder with the <see cref="Domain.Models.Paper"/> set to construct from.</returns>
        public UpdatePaperDetailsViewModelBuilder WithPaper(Paper paper)
        {
            BaseDocument = paper;
            return this;
        }

        /// <summary>
        /// Build the <see cref="UpdatePaperDetailsViewModel"/>.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        /// <exception cref="BuilderException">Thrown if an incorrect build has occured.</exception>
        public UpdatePaperDetailsViewModel Build()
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
            if (Paper == null)
            {
                throw new BuilderException($"{nameof(WithPaper)} not called. Paper is null.", nameof(WithPaper));
            }
        }

        /// <summary>
        /// Construct the view model.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        private UpdatePaperDetailsViewModel ConstructViewModel()
        {
            var viewModel = (ViewModel == null) ? new UpdatePaperDetailsViewModel() : ViewModel;
            ConstructViewModel(viewModel);

            return viewModel;
        }
    }
}