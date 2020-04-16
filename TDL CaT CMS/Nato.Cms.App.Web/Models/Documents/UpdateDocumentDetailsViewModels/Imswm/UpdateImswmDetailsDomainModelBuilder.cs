using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Imswm
{
    /// <summary>
    /// Builder for building an <see cref="ImswmDocument"/>.
    /// </summary>
    public class UpdateImswmDetailsDomainModelBuilder : BaseUpdateImsDocumentDomainModelBuilder
    {
        /// <summary>
        /// The view model to build the domain model with.
        /// </summary>
        private UpdateImswmDetailsViewModel _viewModel;

        /// <summary>
        /// The document to build and return.
        /// </summary>
        private ImswmDocument _documentToUpdate;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateImswmDetailsDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        public UpdateImswmDetailsDomainModelBuilder(
            UnitOfWork unitOfWork,
            IClassificationService classificationService,
            IReleasabilityService releasabilityService,
            IImsDocumentService imsDocumentService)
            : base(unitOfWork, classificationService, releasabilityService, imsDocumentService)
        {
        }

        /// <summary>
        /// Method for setting the view model to build the domain model with.
        /// </summary>
        /// <param name="viewModel">The view model to set.</param>
        /// <returns>This builder.</returns>
        public UpdateImswmDetailsDomainModelBuilder WithViewModel(UpdateImswmDetailsViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Method for building and returning an <see cref="ImswmDocument"/>.
        /// </summary>
        /// <returns>An <see cref="ImswmDocument"/>.</returns>
        public ImswmDocument Build()
        {
            Validate();
            _documentToUpdate = GetDocumentToUpdate(_viewModel.DocumentId) as ImswmDocument;
            PopulateCommonProperties(_documentToUpdate, _viewModel);

            return _documentToUpdate;
        }

        /// <summary>
        /// Method for ensuring that the builder is in a valid state to build the domain model.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException("View model is null.", "_viewModel");
            }
        }
    }
}