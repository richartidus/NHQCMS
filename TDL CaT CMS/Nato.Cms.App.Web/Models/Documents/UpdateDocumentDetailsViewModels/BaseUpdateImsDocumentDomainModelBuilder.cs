using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels
{
    /// <summary>
    /// Builder for building a the domain model fo the document being updated.
    /// </summary>
    public abstract class BaseUpdateImsDocumentDomainModelBuilder : BaseUpdateDocumentDomainModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseUpdateImsDocumentDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        public BaseUpdateImsDocumentDomainModelBuilder(
            UnitOfWork unitOfWork,
            IClassificationService classificationService,
            IReleasabilityService releasabilityService,
            IImsDocumentService imsDocumentService)
            : base(unitOfWork, new ReleasabilityMembersHelper(unitOfWork))
        {
            ClassificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null");
            ReleasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService), "Cannot be null");
            ImsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
        }

        /// <summary>
        /// Gets the service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        protected IClassificationService ClassificationService { get; private set; }

        /// <summary>
        /// Gets the service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        protected IReleasabilityService ReleasabilityService { get; private set; }

        /// <summary>
        /// Gets the service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        protected IImsDocumentService ImsDocumentService { get; private set; }

        /// <summary>
        /// Resolves the action officers in the <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The document to resolve the action officers for.</param>
        /// <param name="viewModel">The view model to populate the common properties with.</param>
        /// <returns>The document to update.</returns>
        protected ImsDocument PopulateCommonProperties(
            ImsDocument imsDocument,
            BaseUpdateImsDocumentViewModel viewModel)
        {
            var revision = imsDocument.Revisions.Single();
            imsDocument.Title = viewModel.Title;
            revision.Classification = ClassificationService.Get(viewModel.Classification.ClassificationId.Value);
            if (imsDocument.Classification.Name == Classification.PublicName)
            {
                revision.Releasability = ReleasabilityService.GetNoneReleasability();
            }
            else
            {
                revision.Releasability = ReleasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                    viewModel.Releasability.ReleasabilityId, viewModel.Releasability.OriginatorsChoiceMembers);
            }

            if (imsDocument.PaperType != PaperType.MCM)
            {
                imsDocument.ActionSheetRequired = viewModel.ActionSheetRequired;
                imsDocument.ActionType = viewModel.ActionType;
                imsDocument.Addressee = viewModel.Addressee;
                PopulateActionType(imsDocument, viewModel);
            }

            if (string.IsNullOrWhiteSpace(viewModel.ActionOfficers.SelectedValuesString) == false)
            {
                var updatedActionOfficers = UnitOfWork.GetRepository<User>().Get(user => viewModel.ActionOfficers.SelectedValues.Contains(user.Id)).ToList();
                imsDocument.ActionOfficers = new List<User>();
                imsDocument.ActionOfficers.Clear();

                for (int i = 0; i < updatedActionOfficers.Count; i++)
                {
                    if (!imsDocument.ActionOfficers.Contains(updatedActionOfficers.ElementAt(i)))
                    {
                        imsDocument.ActionOfficers.Add((updatedActionOfficers.ElementAt(i)));
                    }
                }
            }
            else
            {
                throw new ArgumentNullException(nameof(viewModel.ActionOfficers), "Cannot be null.");
            }

            imsDocument.FrenchTranslationRequired = viewModel.FrenchTranslationRequired;
            imsDocument.Remarks = viewModel.Remarks;

            return imsDocument;
        }

        /// <summary>
        /// Gets the document to update.
        /// </summary>
        /// <param name="id">The Id of the document to get.</param>
        /// <returns>The document to update.</returns>
        protected ImsDocument GetDocumentToUpdate(int id)
        {
            return ImsDocumentService.Get(id);
        }

        /// <summary>
        /// Method for populating the action type of the document if it is not an <see cref="McmDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The document to populate the action type and date fields for.</param>
        /// <param name="viewModel">The view model to get the action type details and end date from.</param>
        /// <returns>The document.</returns>
        private ImsDocument PopulateActionType(
            ImsDocument imsDocument,
            BaseUpdateImsDocumentViewModel viewModel)
        {
            if (viewModel.ActionType != ImsDocumentActionType.None)
            {
                if (viewModel.EndOfCommentOrSilence != null
                && viewModel.Time != null)
                {
                    var endDate = viewModel.EndOfCommentOrSilence.Value;
                    var endTime = TimeSpan.Parse(viewModel.Time);
                    endDate = endDate.Add(endTime);
                    imsDocument.EndOfCommentOrSilence = endDate;
                }
                else
                {
                    throw new ArgumentNullException("End Date & Time", "You must specify an End Date and Time for Comment Periods / Silence Procedures.");
                }
            }
            else
            {
                imsDocument.EndOfCommentOrSilence = null;
            }

            return imsDocument;
        }
    }
}