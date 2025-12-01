using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;
using System.Linq;

namespace Nato.Cms.Domain.Services.MeetingServices
{
    /// <summary>
    /// Service for migrating draft documents from one meeting to another.
    /// </summary>
    public class DraftMigrationService
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service to use when working with document revisions.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Factory to use to get document number generators.
        /// </summary>
        private readonly DocumentNumberGeneratorFactory _documentNumberGeneratorFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="DraftMigrationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="documentRevisionService">Service to use when working with document revisions.</param>
        public DraftMigrationService(UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService)
        {
            _unitOfWork = unitOfWork;
            _documentRevisionService = documentRevisionService;
            _documentNumberGeneratorFactory = new DocumentNumberGeneratorFactory(unitOfWork);
        }

        /// <summary>
        /// Migrate draft documents from one meeting to another.
        /// </summary>
        /// <param name="sourceMeeting">Meeting to transfer drafts from.</param>
        /// <param name="targetMeeting">Meeting to transfer drafts to.</param>
        /// <param name="userPerformingAction">Users performing the move.</param>
        public void MigrateDrafts(Meeting sourceMeeting, Meeting targetMeeting, User userPerformingAction)
        {
            var revisionRepository = _unitOfWork.GetRepository<Revision>();

            var draftsToMigrate = revisionRepository
                .UnderlyingDbSet()
                .Where(revision =>
                    revision.Meeting != null &&
                    revision.Meeting.Id == sourceMeeting.Id)
                .ToList() // ToList because IsDraft() cannot be translated to a store expression.
                .Where(revision => revision.Status.IsDraft());

            foreach (var draftToMigrate in draftsToMigrate)
            {
                // Only revision 0 needs to have their document number regenerated.
                if (draftToMigrate.RevisionNumber == 0)
                {
                    if (draftToMigrate.Document is Paper)
                    {
                        // R0 Sequence numbers are reset for Paper documents during meeting migration.
                        // Set to null to make generator re-calculate sequence number.
                        draftToMigrate.Document.SequenceNumber = null;
                    }

                    var documentNumberGenerator =
                        _documentNumberGeneratorFactory.GetGenerator(draftToMigrate.Document, targetMeeting);

                    draftToMigrate.Document.DocumentNumberBase = documentNumberGenerator.GetNumber();
                }

                //_documentRevisionService.MoveDraftRevisionToMeeting(draftToMigrate, targetMeeting, userPerformingAction);
                revisionRepository.Save(draftToMigrate);
            }
        }
    }
}
