using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Models.IMS;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.NewDocument.Builder
{
    /// <summary>
    /// Builds a <see cref="NewMcmDocumentDetails"/> from a <see cref="NewMcmDocumentViewModel"/>.
    /// </summary>
    public class NewMcmDocumentViewModelToDetailsModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// User creating the new document.
        /// </summary>
        private User _creatingUser;

        /// <summary>
        /// View model to use as the source of the document details.
        /// </summary>
        private NewMcmDocumentViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewMcmDocumentViewModelToDetailsModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        public NewMcmDocumentViewModelToDetailsModelBuilder(
            UnitOfWork unitOfWork,
            IReleasabilityService releasabilityService)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null.");
            _releasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService), "Cannot be null.");
        }

        /// <summary>
        /// Sets the view model to retrieve document details from.
        /// </summary>
        /// <param name="viewModel">View model containing document details.</param>
        /// <returns>Builder with set view model.</returns>
        public NewMcmDocumentViewModelToDetailsModelBuilder SetViewModel(NewMcmDocumentViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Sets the user creating the new document.
        /// </summary>
        /// <param name="creatingUser">User to use as the document creator.</param>
        /// <returns>Builder with set creator.</returns>
        public NewMcmDocumentViewModelToDetailsModelBuilder SetCreatedBy(User creatingUser)
        {
            _creatingUser = creatingUser;
            return this;
        }

        /// <summary>
        /// Builds the document details model.
        /// </summary>
        /// <returns>Populated <see cref="NewMcmDocumentDetails"/>.</returns>
        public NewMcmDocumentDetails Build()
        {
            Validate();

            var classification = _unitOfWork.GetRepository<Classification>().Get(_viewModel.Classification.ClassificationId.Value);
            var releasability = default(Releasability);
            if (_viewModel.Releasability.ReleasabilityId == null)
            {
                releasability = _releasabilityService.GetNoneReleasability();
            }
            else
            {
                releasability = _releasabilityService.Get(_viewModel.Releasability.ReleasabilityId.Value);
            }

            var actionOfficers = _unitOfWork.GetRepository<User>().Get(user => _viewModel.ActionOfficers.SelectedValues.Contains(user.Id)).ToList();

            return new NewMcmDocumentDetails
            {
                Classification = classification,
                Releasability = releasability,
                Year = _viewModel.Year,
                DocumentCreator = _creatingUser,
                SequenceNumber = _viewModel.SequenceNumber.Value,
                Title = _viewModel.Title,
                ActionOfficers = actionOfficers,
                FrenchTranslationRequired = _viewModel.FrenchTranslationRequired.Value,
                Remarks = _viewModel.Remarks,
                TteNumber = _viewModel.TteNumber
            };
        }

        /// <summary>
        /// Validates the current state of the builder.
        /// </summary>
        /// <exception cref="BuilderException">
        /// Thrown if the builder is not the correct state to call <see cref="Build"/>.
        /// </exception>
        private void Validate()
        {
            ValidateViewModel();

            if (_creatingUser == default(User))
            {
                throw new BuilderException($"{nameof(SetCreatedBy)} has not been called.", nameof(_creatingUser));
            }
        }

        /// <summary>
        /// Validates the view model in the builder.
        /// </summary>
        /// <exception cref="BuilderException">
        /// Thrown if the view model is invalid or contains invalid property values.
        /// </exception>
        private void ValidateViewModel()
        {
            if (_viewModel == default(NewMcmDocumentViewModel))
            {
                throw new BuilderException($"{nameof(SetViewModel)} has not been called.", nameof(_viewModel));
            }

            if (!_viewModel.ActionOfficers.SelectedValues.Any())
            {
                throw new BuilderException("View model parameter is null.", nameof(_viewModel.ActionOfficers.SelectedValues));
            }

            if (!_viewModel.SequenceNumber.HasValue)
            {
                throw new BuilderException("View model parameter is null.", nameof(_viewModel.SequenceNumber));
            }

            if (!_viewModel.FrenchTranslationRequired.HasValue)
            {
                throw new BuilderException("View model parameter is null.", nameof(_viewModel.FrenchTranslationRequired));
            }

            if (_viewModel.Releasability.ReleasabilityId == null)
            {
                var publicId = _unitOfWork.GetRepository<Classification>()
                    .UnderlyingDbSet()
                    .Single(x => x.Name == Classification.PublicName)
                    .Id;

                if (_viewModel.Classification.ClassificationId != publicId)
                {
                    throw new BuilderException("View model parameter is null.", nameof(_viewModel.Releasability.ReleasabilityId));
                }
            }
        }
    }
}
