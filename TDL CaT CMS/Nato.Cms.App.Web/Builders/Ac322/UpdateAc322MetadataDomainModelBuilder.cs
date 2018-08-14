using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Ac322;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Builders.Ac322
{
    /// <summary>
    /// Builder for building an <see cref="Ac322Document"/>.
    /// </summary>
    public class UpdateAc322MetadataDomainModelBuilder
    {
        /// <summary>
        /// The pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        private readonly IClassificationService _classificationService;

        /// <summary>
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Helper for determining the <see cref="Releasability"/> from the view model.
        /// </summary>
        private ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// The view model to build the domain model with.
        /// </summary>
        private UpdateAc322MetadataViewModel _viewModel;

        /// <summary>
        /// The document to build and return.
        /// </summary>
        private Ac322Document _documentToUpdate;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322MetadataDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        public UpdateAc322MetadataDomainModelBuilder(
            UnitOfWork unitOfWork,
            IClassificationService classificationService,
            IReleasabilityService releasabilityService)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null.");
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null.");
            _releasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService), "Cannot be null.");
        }

        /// <summary>
        /// Method for setting the view model to build the domain model with.
        /// </summary>
        /// <param name="viewModel">The view model to set.</param>
        /// <returns>This builder.</returns>
        public UpdateAc322MetadataDomainModelBuilder WithViewModel(UpdateAc322MetadataViewModel viewModel)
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
            GetDocumentToUpdate();
            var revision = _documentToUpdate.Revisions.Single();
            _documentToUpdate.Title = _viewModel.Title;
            revision.Classification = _classificationService.Get(_viewModel.Classification.ClassificationId.Value);
            if (_documentToUpdate.Classification.Name == Classification.PublicName)
            {
                revision.Releasability = _releasabilityService.GetNoneReleasability();
            }
            else
            {
                revision.Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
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

            if (!_viewModel.ActionOfficers.SelectedValuesString.IsNullOrWhiteSpace())
            {
                var updatedActionOfficers = _unitOfWork.GetRepository<User>().Get(user => _viewModel.ActionOfficers.SelectedValues.Contains(user.Id)).ToList();
                ResolveActionOfficers(updatedActionOfficers);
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
        /// Resolves the action officers in the <see cref="Ac322Document"/>.
        /// </summary>
        /// <param name="updatedActionOfficers">The updated list of action officers.</param>
        private void ResolveActionOfficers(List<User> updatedActionOfficers)
        {
            _documentToUpdate.ActionOfficers = new List<User>();
            _documentToUpdate.ActionOfficers.Clear();

            for (int i = 0; i < updatedActionOfficers.Count; i++)
            {
                if (!_documentToUpdate.ActionOfficers.Contains(updatedActionOfficers.ElementAt(i)))
                {
                    _documentToUpdate.ActionOfficers.Add((updatedActionOfficers.ElementAt(i)));
                }
            }
        }

        /// <summary>
        /// Method for getting and returning the <see cref="Ac322Document"/> to update.
        /// </summary>
        private void GetDocumentToUpdate()
        {
            _documentToUpdate = _unitOfWork.GetRepository<Ac322Document>()
                .UnderlyingDbSet()
                .Single(ac322Document => ac322Document.Id == _viewModel.DocumentId);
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