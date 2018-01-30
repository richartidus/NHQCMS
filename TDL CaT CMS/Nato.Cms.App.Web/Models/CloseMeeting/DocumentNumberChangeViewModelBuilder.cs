using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;

namespace Nato.Cms.App.Web.Models.CloseMeeting
{
    /// <summary>
    /// Builder to populate a <see cref="DocumentNumberChangeViewModel"/>.
    /// </summary>
    public class DocumentNumberChangeViewModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// The revision that needs its document number changing.
        /// </summary>
        private Revision _revisionChanging;

        /// <summary>
        /// The meeting the document will be submitted / migrated to.
        /// </summary>
        private Meeting _meeting;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentNumberChangeViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public DocumentNumberChangeViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the revision that needs its document number regenerating.
        /// </summary>
        /// <param name="revisionChanging">Revision to build model for.</param>
        /// <returns>Updated builder.</returns>
        public DocumentNumberChangeViewModelBuilder SetRevisionChanging(Revision revisionChanging)
        {
            _revisionChanging = revisionChanging;
            return this;
        }

        /// <summary>
        /// Sets the meeting the revision will be submitted / migrated to.
        /// </summary>
        /// <param name="meeting">Meeting the revision will be submitted to.</param>
        /// <returns>Updated builder.</returns>
        public DocumentNumberChangeViewModelBuilder SetMeeting(Meeting meeting)
        {
            _meeting = meeting;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Built view model.</returns>
        public DocumentNumberChangeViewModel Build()
        {
            if (_revisionChanging == null)
            {
                throw new ArgumentNullException(nameof(SetRevisionChanging));
            }

            if (_meeting == null)
            {
                throw new ArgumentNullException(nameof(SetMeeting));
            }

            return new DocumentNumberChangeViewModel
            {
                DocumentId = _revisionChanging.Document.Id,
                CurrentDocumentNumber = _revisionChanging.DocumentNumber,
                NewDocumentNumber = GetNewDocumentNumber(),
                DocumentType = _revisionChanging.Document.Type.Name
            };
        }

        /// <summary>
        /// Generates the new document number for the revision.
        /// </summary>
        /// <returns>New document number to use for the revision.</returns>
        private string GetNewDocumentNumber()
        {
            var newDocumentNumber = default(string);

            var newDocumentNumberGeneratorFactory = new DocumentNumberGeneratorFactory(_unitOfWork);

            if (_revisionChanging.Document is Paper)
            {
                _revisionChanging.Document.SequenceNumber = 0;
            }

            var newDocumentNumberGenerator =
                newDocumentNumberGeneratorFactory.GetGenerator(_revisionChanging.Document, _meeting);

            // Document number only changes if this is revision 0.
            if (_revisionChanging.RevisionNumber == 0)
            {
                newDocumentNumber = newDocumentNumberGenerator.GetDocumentNumberForRevision();
            }
            else
            {
                newDocumentNumber = _revisionChanging.DocumentNumber;
            }

            return newDocumentNumber;
        }
    }
}