using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Factory for constructing a view of an <see cref="ImsSupplementViewModel"/>.
    /// </summary>
    public class ImsSupplementViewModelFactory
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private UnitOfWork _unitOfWork;

        /// <summary>
        /// The view to be returned.
        /// </summary>
        private ImsSupplementViewModel _imsSupplementViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsSupplementViewModelFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public ImsSupplementViewModelFactory(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _imsSupplementViewModel = new ImsSupplementViewModel();
        }

        /// <summary>
        /// Returns a populated <see cref="ImsSupplementViewModel" /> view.
        /// </summary>
        /// <param name="parent">The parent <see cref="ImsDocument"/></param>
        /// <param name="viewModel">The model that will be used to construct the <see cref="ImsSupplementViewModel"/></param>
        /// <returns>An <see cref="ImsSupplementViewModel"/> of an IMS suplementary document.</returns>
        public ImsSupplementViewModel PopulateViewModel(ImsDocument parent, NewExternalImsDocumentViewModel viewModel)
        {
            _imsSupplementViewModel.NewDocumentType = (NewExternalImsDocumentType)Enum.Parse(typeof(NewExternalImsDocumentType), parent.Type.Name);
            _imsSupplementViewModel.Classification = viewModel.Classification;
            _imsSupplementViewModel.Classification.ClassificationId = parent.Classification.Id;
            _imsSupplementViewModel.Releasability = viewModel.Releasability;
            _imsSupplementViewModel.Releasability.ReleasabilityId = parent.Releasability.Id;
            _imsSupplementViewModel.Title = parent.Title;
            _imsSupplementViewModel.ParentDocumentId = parent.Id;
            _imsSupplementViewModel.Year = viewModel.Year;
            _imsSupplementViewModel.ValidYears = viewModel.ValidYears;
            _imsSupplementViewModel.ActionOfficers = viewModel.ActionOfficers;
            _imsSupplementViewModel.ActionOfficers.SelectedValuesString = string.Join(";", parent.ActionOfficers.Select(user => user.Id));
            _imsSupplementViewModel.EndOfCommentOrSilence = parent.EndOfCommentOrSilence.HasValue
                ? parent.EndOfCommentOrSilence.Value.Date
                : default(DateTime);
            _imsSupplementViewModel.Time = parent.EndOfCommentOrSilence.HasValue ? parent.EndOfCommentOrSilence.Value.ToString("HH:mm") : string.Empty;
            _imsSupplementViewModel.ActionSheetRequired = parent.ActionSheetRequired;
            _imsSupplementViewModel.FrenchTranslationRequired = parent.FrenchTranslationRequired;
            _imsSupplementViewModel.Remarks = parent.Remarks;
            _imsSupplementViewModel.Addressee = parent.Addressee;
            _imsSupplementViewModel.ActionType = parent.ActionType;
            _imsSupplementViewModel.SourceSubstructureId = parent.Group.Id;
            setDocumentNumber(parent);
            return _imsSupplementViewModel;
        }

        /// <summary>
        ///Generates a document number or a warning message if there are unpublished child documents.
        /// </summary>
        /// <param name="parent">The parent <see cref="ImsDocument"/></param>
        private void setDocumentNumber(ImsDocument parent)
        {
            var x = _unitOfWork.GetRepository<ImsDocument>()
                .Get(ims => ims.Type.Name == parent.Type.Name);

            var siblingSupplementaryDocuments = _unitOfWork.GetRepository<ImsDocument>()
                .Get(imsDocument => imsDocument.ParentDocument.Id == parent.Id
                && imsDocument.Type.Name == parent.Type.Name);

            var hasUnpublishedSiblings = siblingSupplementaryDocuments.Any(sibling => !sibling.GetPublishedRevisions().Any());

            if (!siblingSupplementaryDocuments.Any() || !hasUnpublishedSiblings)
            {
                _imsSupplementViewModel.DocumentNumber = string.Format(
                    "{0}-SD{1}",
                    parent.DocumentNumber,
                    siblingSupplementaryDocuments.Count() + 1);
            }
            else
            {
                if (hasUnpublishedSiblings)
                {
                    var unpublishedSibling =
                        siblingSupplementaryDocuments
                            .FirstOrDefault(siblings => siblings.GetUnpublishedRevision() != null);

                    _imsSupplementViewModel.WarningMessage =
                        string.Format(
                            "An {0} Supplementary Document is currently unpublished for the document '{1}'." +
                            " You must publish the document '{2}' before you can create another Supplementary Document for '{1}'.",
                            parent.Type.Name,
                            parent.DocumentNumber,
                            unpublishedSibling.DocumentNumber);
                }
            }
        }
    }
}