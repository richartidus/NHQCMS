using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MeetingServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Generates a <see cref="Meeting"/> zip file.
    /// </summary>
    public class MeetingFileController : CmsController
    {
        /// <summary>
        /// Service to use when working with <see cref="Meeting"/> archives.
        /// </summary>
        private readonly MeetingArchiveService _meetingArchiveService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingFileController"/> class.
        /// </summary>
        /// <param name="meetingArchiveService">Service to use when archiving <see cref="Meeting"/>s.</param>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for working with DB data.</param>
        public MeetingFileController(MeetingArchiveService meetingArchiveService, ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _meetingArchiveService = meetingArchiveService;
        }

        /// <summary>
        /// Generates the <see cref="Meeting"/> zip file.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> identifier to use.</param>
        /// <returns>The <see cref="FileStreamResult"/> of the <see cref="Meeting"/> zip file.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult GenerateMeetingZipFolder(int id)
        {
            var meeting = UnitOfWork.GetRepository<Meeting>().Get(id);

            // Configure the Response variable to be ready to receive data.
            PrepareResponseHeadersForStreamingDownload(
                "application/x-zip-compressed",
                $"{meeting.Group.Name} Meeting {meeting.Number} Archive.zip");

            // Generate and write the archive directly to the output stream.
            _meetingArchiveService.WriteArchiveToStream(GetCurrentUser(), meeting, Response.OutputStream);

            // At this point data has already been sent, so do nothing by returning empty.
            return new EmptyResult();
        }

        /// <summary>
        /// Configures the Response header variables to be ready to stream data via Response.OutputStream to the client.
        /// </summary>
        /// <param name="contentType">MIME type of file to be streamed to the client.</param>
        /// <param name="fileName">Name to download the file with.</param>
        private void PrepareResponseHeadersForStreamingDownload(string contentType, string fileName)
        {
            // Disable output buffering so ZIP is immediatley streamed to the client.
            Response.BufferOutput = false;

            // Configure headers for file download.
            Response.ContentType = contentType;
            Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
        }
    }
}
