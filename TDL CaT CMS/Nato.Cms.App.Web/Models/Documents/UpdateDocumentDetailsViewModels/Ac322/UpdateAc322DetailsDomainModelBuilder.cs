using System;
using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Ac322
{
    /// <summary>
    /// Builder for building an <see cref="Ac322Document"/>.
    /// </summary>
    public class UpdateAc322DetailsDomainModelBuilder : BaseUpdateImsDocumentDomainModelBuilder
    {
        /// <summary>
        /// The view model to build the domain model with.
        /// </summary>
        private UpdateAc322DetailsViewModel _viewModel;

        /// <summary>
        /// The document to build and return.
        /// </summary>
        private Ac322Document _documentToUpdate;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322DetailsDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        public UpdateAc322DetailsDomainModelBuilder(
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
        public UpdateAc322DetailsDomainModelBuilder WithViewModel(UpdateAc322DetailsViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Method for building and returning an <see cref="Ac322Document"/>.
        /// </summary>
        /// <returns>An <see cref="Ac322Document"/>.</returns>
        public Ac322Document Build()
        {
            Validate();
            _documentToUpdate = GetDocumentToUpdate(_viewModel.DocumentId) as Ac322Document;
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

            _documentToUpdate.ActionSheetRequired = _viewModel.ActionSheetRequired;
            _documentToUpdate.FrenchTranslationRequired = _viewModel.FrenchTranslationRequired;
            _documentToUpdate.ActionType = _viewModel.ActionType;

            if (_viewModel.ActionType != ImsDocumentActionType.None)
            {
                if (_viewModel.EndOfCommentOrSilence != null
                && _viewModel.Time != null)
                {
                    var endDate = _viewModel.EndOfCommentOrSilence.Value;
                    var endTime = TimeSpan.Parse(_viewModel.Time);
                    endDate = endDate.Add(endTime);
                    _documentToUpdate.EndOfCommentOrSilence = endDate;
                }
                else
                {
                    throw new ArgumentNullException("End Date & Time", "You must specify an End Date and Time for Comment Periods / Silence Procedures.");
                }
            }
            else
            {
                _documentToUpdate.EndOfCommentOrSilence = null;
            }

            if (string.IsNullOrWhiteSpace(_viewModel.ActionOfficers.SelectedValuesString) == false)
            {
                var updatedActionOfficers = UnitOfWork.GetRepository<User>().Get(user => _viewModel.ActionOfficers.SelectedValues.Contains(user.Id)).ToList();
                ResolveActionOfficers(_documentToUpdate, updatedActionOfficers);
            }
            else
            {
                throw new ArgumentNullException(nameof(_viewModel.ActionOfficers), "Cannot be null.");
            }

            _documentToUpdate.Addressee = _viewModel.Addressee;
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