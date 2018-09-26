using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Mcm
{
    /// <summary>
    /// Builder for building a <see cref="McmDocument"/>.
    /// </summary>
    public class UpdateMcmDetailsDomainModelBuilder : BaseUpdateImsDocumentDomainModelBuilder
    {
        /// <summary>
        /// The view model to build the domain model with.
        /// </summary>
        private UpdateMcmDetailsViewModel _viewModel;

        /// <summary>
        /// The document to build and return.
        /// </summary>
        private McmDocument _documentToUpdate;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMcmDetailsDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        public UpdateMcmDetailsDomainModelBuilder(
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
        public UpdateMcmDetailsDomainModelBuilder WithViewModel(UpdateMcmDetailsViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Method for building and returning an <see cref="McmDocument"/>.
        /// </summary>
        /// <returns>An <see cref="McmDocument"/>.</returns>
        public McmDocument Build()
        {
            Validate();
            _documentToUpdate = GetDocumentToUpdate(_viewModel.DocumentId) as McmDocument;
            var revision = _documentToUpdate.Revisions.Single();
            _documentToUpdate.Title = _viewModel.Title;
            revision.Classification = ClassificationService.Get(_viewModel.Classification.ClassificationId.Value);
            if (_documentToUpdate.Classification.Name == Classification.PublicName)
            {
                revision.Releasability = ReleasabilityService.GetNoneReleasability();
            }
            else
            {
                revision.Releasability = ReleasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                    _viewModel.Releasability.ReleasabilityId, _viewModel.Releasability.OriginatorsChoiceMembers);
            }

            _documentToUpdate.FrenchTranslationRequired = _viewModel.FrenchTranslationRequired;

            if (string.IsNullOrWhiteSpace(_viewModel.ActionOfficers.SelectedValuesString) == false)
            {
                var updatedActionOfficers = UnitOfWork.GetRepository<User>().Get(user => _viewModel.ActionOfficers.SelectedValues.Contains(user.Id)).ToList();
                ResolveActionOfficers(_documentToUpdate, updatedActionOfficers);
            }
            else
            {
                throw new ArgumentNullException(nameof(_viewModel.ActionOfficers), "Cannot be null.");
            }

            _documentToUpdate.Remarks = _viewModel.Remarks;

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