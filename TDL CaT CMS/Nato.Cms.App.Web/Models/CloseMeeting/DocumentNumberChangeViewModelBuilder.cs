using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;

namespace Nato.Cms.App.Web.Models.CloseMeeting
{
    public class DocumentNumberChangeViewModelBuilder
    {
        private readonly UnitOfWork _unitOfWork;

        private Revision _revisionChanging;

        private Meeting _meeting;

        public DocumentNumberChangeViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public DocumentNumberChangeViewModelBuilder SetRevisionChanging(Revision revisionChanging)
        {
            _revisionChanging = revisionChanging;
            return this;
        }

        public DocumentNumberChangeViewModelBuilder SetMeeting(Meeting meeting)
        {
            _meeting = meeting;
            return this;
        }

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
                CurrentDocumentNumber = _revisionChanging.DocumentNumberForRevision,
                NewDocumentNumber = GetNewDocumentNumber(),
                DocumentType = _revisionChanging.Document.Type.Name
            };
        }

        private string GetNewDocumentNumber()
        {
            var newDocumentNumber = default(string);

            var newDocumentNumberGeneratorFactory = new DocumentNumberGeneratorFactory(_unitOfWork);
            var newDocumentNumberGenerator =
                newDocumentNumberGeneratorFactory.GetGenerator(_revisionChanging.Document, _meeting);

            if (_revisionChanging.RevisionNumber == 0)
            {
                newDocumentNumber = newDocumentNumberGenerator.GetDocumentNumberForRevision();
            }
            else
            {
                newDocumentNumber = _revisionChanging.DocumentNumberForRevision;
            }

            return newDocumentNumber;
        }
    }
}