using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;

namespace Nato.Cms.App.Web.Models.CloseMeeting
{
    public class DocumentNumberChangeViewModelBuilder
    {
        private readonly UnitOfWork _unitOfWork;

        private Revision _revisionChanging;

        public DocumentNumberChangeViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public DocumentNumberChangeViewModelBuilder SetRevisionChanging(Revision revisionChanging)
        {
            _revisionChanging = revisionChanging;
            return this;
        }

        public DocumentNumberChangeViewModel Build()
        {
            if (_revisionChanging == null)
            {
                throw new ArgumentNullException(nameof(SetRevisionChanging));
            }

            var newDocumentNumberGeneratorFactory = new DocumentNumberGeneratorFactory(_unitOfWork);
            var newDocumentNumberGenerator = newDocumentNumberGeneratorFactory.GetGenerator(_revisionChanging.Document);

            return new DocumentNumberChangeViewModel
            {
                Id = _revisionChanging.Id,
                CurrentDocumentNumber = _revisionChanging.DocumentNumberForRevision,
                NewDocumentNumber = newDocumentNumberGenerator.GetNumber(),
                DocumentType = _revisionChanging.Document.Type.Name
            };
        }
    }
}