using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;

namespace Nato.Cms.Domain.Services.MeetingServices
{
    /// <summary>
    /// Service for migrating draft documents from one meeting to another.
    /// </summary>
    public class DraftMigrationService
    {
        private readonly UnitOfWork _unitOfWork;

        private readonly SharePointDocumentRevisionService _sharePointDocumentRevisionService;

        private readonly DocumentNumberGeneratorFactory _documentNumberGeneratorFactory;


        public DraftMigrationService(UnitOfWork unitOfWork, SharePointDocumentRevisionService sharePointDocumentRevisionService)
        {
            _unitOfWork = unitOfWork;
            _sharePointDocumentRevisionService = sharePointDocumentRevisionService;
            _documentNumberGeneratorFactory = new DocumentNumberGeneratorFactory(unitOfWork);
        }

        public void MigrateDrafts(Meeting sourceMeeting, Meeting targetMeeting, User userPerformingAction)
        {
            var revisionRepository = _unitOfWork.GetRepository<Revision>();
            var draftsToMigrate = revisionRepository
                .Get(revision =>
                    revision.Meeting != null &&
                    revision.Meeting.Id == sourceMeeting.Id)
                .Where(revision => revision.Status.IsDraft());

            foreach (var draftToMigrate in draftsToMigrate)
            {
                if (draftToMigrate.RevisionNumber == 0)
                {
                    var documentNumberGenerator =
                        _documentNumberGeneratorFactory.GetGenerator(draftToMigrate.Document, targetMeeting);

                    draftToMigrate.Document.DocumentNumberBase = documentNumberGenerator.GetNumber();
                }

                _sharePointDocumentRevisionService.MoveDraftRevisionToMeeting(draftToMigrate, targetMeeting, userPerformingAction);
                revisionRepository.Save(draftToMigrate);
            }
        }
    }
}
