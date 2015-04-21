using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.WordDocumentGeneration;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class MeetingZipFileController : CmsController
    {
        /// <summary>
        /// Constructor with simple repository pattern.
        /// </summary>
        /// <param name="repository"></param>
        public MeetingZipFileController(UnitOfWork unitofWork)
            : base(unitofWork)
        {

        }

        /// <summary>
        /// Generates the .zip containing all the documents for a Meeting.
        /// </summary>
        /// <param name="id">A Meeting Id.</param>
        /// <returns>The MemoryStream zip file which is directly downloaded to the user.</returns>
        public ActionResult GenerateMeetingZipFolder(int id)
        {
            var memoryStream = new MemoryStream();
            using (var zipFile = new DotNetZipWrapper())
            {
                GenerateFolderTree(zipFile);
                PopulateFolders(id, zipFile);
                zipFile.Save(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
            }
            return new FileStreamResult(memoryStream, "application/zip")
            {
                FileDownloadName = GenerateDownloadName(id)
            };
        }

        private void PopulateFolders(int id, DotNetZipWrapper zipFile)
        {
            PopulateAgendaFolder(id, zipFile);
        }

        private void PopulateAgendaFolder(int id, DotNetZipWrapper zipFile)
        {
            var document = GetAgenda(id);
            document.SectionHeaders = GetAgendaSectionHeaders(id).ToList();
            AgendaWordDocument wordDoc = AgendaDocumentFactory.CreateStandardAgendaDocument(document);
            string agendaLocationInZip = string.Format(@"{0}\{1}.docx", MeetingZipDirectoryStructure.AgendaDirectory_Agenda, wordDoc.DocumentName);
            zipFile.AddFile(wordDoc.GetStream(), agendaLocationInZip);
        }

        private void PopulateActionItemStatusListFolder()
        {

        }

        /// <summary>
        /// Gets the Agenda for a Meeting.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private Agenda GetAgenda(int id)
        {
            return GetRepository<Agenda>()
                .Get(a => a.MeetingId == id).FirstOrDefault();
        }

        /// <summary>
        /// Gets an Agenda from the database where the Agenda is for the given Meeting.
        /// </summary>
        private IEnumerable<SectionHeader> GetAgendaSectionHeaders(int meetingId)
        {
            return GetRepository<SectionHeader>()
                .Get(sh => sh.MeetingId == meetingId);
        }

        /// <summary>
        /// Generate the name of the .zip based on the Meeting.
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns>The full name of the .zip file including the .zip file type.</returns>
        private string GenerateDownloadName(int meetingId)
        {
            var meeting = GetRepository<Meeting>()
                .Get(m => m.Id == meetingId)
                .FirstOrDefault();
            return NumberOrdinal.Ordinal(meeting.Number) + " " + meeting.Group.Name + " Meeting " + ".zip";
        }

        /// <summary>
        /// Creates the file structure for the meeting .zip download first so that documents can be 
        /// placed into the folders via the <see cref="DotNetZipWrapper"/>.
        /// </summary>
        /// <param name="zipFile">Passed by reference.</param>
        private void GenerateFolderTree(DotNetZipWrapper zipFile)
        {
            // Create Agenda directory(s).
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectory);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectory_Agenda);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectory_ActionItemList);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectory_MovementRecord);

            // Create Reference Directory.
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.ReferenceDirectory);

            // Create Submission Directory(s).
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_SlDlcps);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_MLDlcps);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Dcs);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Wps);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Ips);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Presentations);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Documents);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_DLCPsNoRevisions);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_OldCommentSheets);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Default);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.DLCPsNoRevisions_SL);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.DLCPsNoRevisions_ML);
        }
    }
}