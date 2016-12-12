using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.GeneralDocuments
{
    /// <summary>
    /// Builder for creating a <see cref="UpdateGeneralDocumentViewModel"/>.
    /// </summary>
    public class UpdateGeneralDocumentDetailsViewModelBuilder : BaseUpdateCapabilityTeamDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateGeneralDocumentDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="user">User that is creating the view model.</param>
        public UpdateGeneralDocumentDetailsViewModelBuilder (UnitOfWork unitOfWork, User user)
            : base(unitOfWork, user)
        {
        }

        /// <summary>
        /// Gets the General Document currently being constructed.
        /// </summary>
        private GeneralDocument Document => BaseDocument as GeneralDocument;

        /// <summary>
        /// Gets the existing view model to construct with.
        /// </summary>
        private UpdateGeneralDocumentViewModel ViewModel => BaseViewModel as UpdateGeneralDocumentViewModel;

        public UpdateGeneralDocumentDetailsViewModelBuilder WithViewModel(UpdateGeneralDocumentViewModel viewModel)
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
        /// Build the <see cref="UpdateGeneralDocumentViewModel"/>.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        /// <exception cref="BuilderException">Thrown if an incorrect build has occured.</exception>
        public UpdateGeneralDocumentViewModel Build()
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
                throw new BuilderException($"{nameof(WithGeneralDocument)} not called. Paper is null.", nameof(WithGeneralDocument));
            }
        }

        /// <summary>
        /// Construct the view model.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        private UpdateGeneralDocumentViewModel ConstructViewModel()
        {
            var viewModel = (ViewModel == null) ? new UpdateGeneralDocumentViewModel() : ViewModel;
            ConstructViewModel(viewModel);

            return viewModel;
        }

    }
}