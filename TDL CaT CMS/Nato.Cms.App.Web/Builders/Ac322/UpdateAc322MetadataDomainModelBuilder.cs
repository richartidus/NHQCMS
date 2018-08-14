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
        /// The document to build and return.
        /// </summary>
        private Ac322Document _documentToUpdate;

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
            GetDocumentToUpdate();
            _documentToUpdate.Title = _viewModel.Title;
            _documentToUpdate.Revisions.First().Classification = _unitOfWork.GetRepository<Classification>()
                .UnderlyingDbSet()
                .Single(x => x.Id == _viewModel.Classification.ClassificationId.Value);
            if (_documentToUpdate.Classification.Name == Classification.PublicName)
            {
                _documentToUpdate.Revisions.First().Releasability = _unitOfWork.GetRepository<Releasability>()
                    .UnderlyingDbSet()
                    .Single(x => x.Name == Releasability.NoneName);
            }
            else
            {
                _documentToUpdate.Revisions.First().Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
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
            }
            else
            {
                _documentToUpdate.EndOfCommentOrSilence = null;
            }

            if (_viewModel.ActionOfficers.SelectedValuesString != null)
            {
                var updatedActionOfficers = _unitOfWork.GetRepository<User>().Get(user => _viewModel.ActionOfficers.SelectedValues.Contains(user.Id)).ToList();
                ResolveActionOfficers(updatedActionOfficers);
            }

            _documentToUpdate.Addressee = _viewModel.Addressee;
            _documentToUpdate.Remarks = _viewModel.Remarks;

            return _documentToUpdate;
        }

        /// <summary>
        /// Resolves the action officers in the <see cref="Ac322Document"/>.
        /// </summary>
        /// <param name="updatedActionOfficers">The updated list of action officers.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// TODO: Will need refactoring as this is a temporary fix to an issue with EF.
        /// </remarks>
        private UpdateAc322MetadataDomainModelBuilder ResolveActionOfficers(List<User> updatedActionOfficers)
        {
            // Buffer to temporarily store the users to remove from action officers.
            var removeBuffer = new List<User>();

            // Adds all the action officers to remove into the buffer.
            for (int i = 0; i < _documentToUpdate.ActionOfficers.Count; i++)
            {
                if (!updatedActionOfficers.Contains(_documentToUpdate.ActionOfficers.ElementAt(i)))
                {
                    removeBuffer.Add(_documentToUpdate.ActionOfficers.ElementAt(i));
                }
            }

            // Removes action officers from the document
            foreach (var itemToRemove in removeBuffer)
            {
                _documentToUpdate.ActionOfficers.Remove(itemToRemove);
            }

            // Adds actionOfficers to list.
            for (int i = 0; i < updatedActionOfficers.Count; i++)
            {
                if (!_documentToUpdate.ActionOfficers.Contains(updatedActionOfficers.ElementAt(i)))
                {
                    _documentToUpdate.ActionOfficers.Add((updatedActionOfficers.ElementAt(i)));
                }
            }

            return this;
        }

        /// <summary>
        /// Method for getting and returning the <see cref="Ac322Document"/> to update.
        /// </summary>
        /// <returns>This Builder.</returns>
        private UpdateAc322MetadataDomainModelBuilder GetDocumentToUpdate()
        {
            _documentToUpdate = _unitOfWork.GetRepository<Ac322Document>()
                .UnderlyingDbSet()
                .Single(ac322Document => ac322Document.Id == _viewModel.DocumentId);

            return this;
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