using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Ac322;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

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
        /// Helper for determining the <see cref="Releasability"/> from the view model.
        /// </summary>
        private ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// The view model to build the domain model with.
        /// </summary>
        private UpdateAc322MetadataViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322MetadataDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public UpdateAc322MetadataDomainModelBuilder(
            UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null.");
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
        }

        /// <summary>
        /// Method for setting the view model to build the domain model with.
        /// </summary>
        /// <param name="viewModel">The view model to set.</param>
        /// <returns>This builder.</returns>
        public UpdateAc322MetadataDomainModelBuilder SetViewModel(UpdateAc322MetadataViewModel viewModel)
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
            var documentToUpdate = GetDocumentToUpdate();
            documentToUpdate.Title = _viewModel.Title;
            documentToUpdate.Revisions.First().Classification = _unitOfWork.GetRepository<Classification>()
                .UnderlyingDbSet()
                .Single(x => x.Id == _viewModel.Classification.ClassificationId.Value);
            if (documentToUpdate.Classification.Name == Classification.PublicName)
            {
                documentToUpdate.Revisions.First().Releasability = _unitOfWork.GetRepository<Releasability>()
                    .UnderlyingDbSet()
                    .Single(x => x.Name == Releasability.NoneName);
            }
            else
            {
                documentToUpdate.Revisions.First().Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                    _viewModel.Releasability.ReleasabilityId, _viewModel.Releasability.OriginatorsChoiceMembers);
            }

            documentToUpdate.ActionSheetRequired = _viewModel.ActionSheetRequired;
            documentToUpdate.FrenchTranslationRequired = _viewModel.FrenchTranslationRequired;
            documentToUpdate.ActionType = _viewModel.ActionType;

            if (_viewModel.ActionType != ImsDocumentActionType.None)
            {
                if (_viewModel.EndOfCommentOrSilence != null
                && _viewModel.Time != null)
                {
                    var endDate = _viewModel.EndOfCommentOrSilence.Value;
                    var endTime = TimeSpan.Parse(_viewModel.Time);
                    endDate = endDate.Add(endTime);
                    documentToUpdate.EndOfCommentOrSilence = endDate;
                }
            }
            else
            {
                documentToUpdate.EndOfCommentOrSilence = null;
            }

            if (_viewModel.ActionOfficers.SelectedValuesString != null)
            {
                var updatedActionOfficers = _unitOfWork.GetRepository<User>().Get(user => _viewModel.ActionOfficers.SelectedValues.Contains(user.Id)).ToList();
                documentToUpdate.ActionOfficers = updatedActionOfficers;
            }

            documentToUpdate.Addressee = _viewModel.Addressee;
            documentToUpdate.Remarks = _viewModel.Remarks;

            return documentToUpdate;
        }

        /// <summary>
        /// Method for getting and returning the <see cref="Ac322Document"/> to update.
        /// </summary>
        /// <returns>The <see cref="Ac322Document"/> to update.</returns>
        private Ac322Document GetDocumentToUpdate()
        {
            return _unitOfWork.GetRepository<Ac322Document>()
                .UnderlyingDbSet()
                .Single(x => x.Id == _viewModel.Id);
        }

        /// <summary>
        /// Method for ensuring that the builder is in a valid state to build the domain model.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException("View model is null.", "The view model has not been set.");
            }
        }
    }
}