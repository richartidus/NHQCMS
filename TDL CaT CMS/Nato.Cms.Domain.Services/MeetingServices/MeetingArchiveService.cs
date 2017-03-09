using System.IO;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Archiving;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Services.MeetingServices
{
    /// <summary>
    /// Service for working with archives of <see cref="Meeting"/> documents.
    /// </summary>
    public class MeetingArchiveService
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Factory to use when working with Movement Records.
        /// </summary>
        private readonly MovementRecordDocumentFactory _movementRecordDocumentFactory;

        /// <summary>
        /// Service to use when working with <see cref="Revision"/>s.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Logger to write messages to.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingArchiveService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="movementRecordDocumentFactory">Factory to use when working with Movement Records.</param>
        /// <param name="documentRevisionService">Service to use when working with <see cref="Revision"/>s.</param>
        /// <param name="logger">Logger to write messages to.</param>
        public MeetingArchiveService(
            UnitOfWork unitOfWork,
            MovementRecordDocumentFactory movementRecordDocumentFactory,
            IDocumentRevisionService documentRevisionService,
            ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _movementRecordDocumentFactory = movementRecordDocumentFactory;
            _documentRevisionService = documentRevisionService;
            _logger = logger;
        }

        /// <summary>
        /// Generates and writes the <see cref="Meeting"/> zip archive to a stream.
        /// </summary>
        /// <param name="buildingUser"><see cref="User"/> building the archive.</param>
        /// <param name="meeting"><see cref="Meeting"/> to create the archive for.</param>
        /// <param name="outputStream"><see cref="Stream"/> to write the zip to.</param>
        /// <remarks>The stream is written to as each file is compressed.</remarks>
        public void WriteArchiveToStream(User buildingUser, Meeting meeting, Stream outputStream)
        {
            var builder = new MeetingArchiveBuilder(_unitOfWork, _movementRecordDocumentFactory, _documentRevisionService, _logger);

            using (var zipOutputStream = new DotNetZipOutputStreamWrapper(outputStream))
            {
                builder
                .SetBuildingUser(buildingUser)
                .SetMeeting(meeting)
                .SetZipOutputStream(zipOutputStream)
                .Build();
            }
        }
    }
}
