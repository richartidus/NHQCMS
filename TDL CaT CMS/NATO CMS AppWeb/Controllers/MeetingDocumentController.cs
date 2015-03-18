using Nato.Cms.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class MeetingDocumentController : Controller
    {
        private readonly RepositoryFacade repository = default(RepositoryFacade);

        public MeetingDocumentController(RepositoryFacade repository)
        {
            this.repository = repository;
        }

        /// <summary>
        /// Returns an Agenda HTML view.
        /// </summary>
        /// <param name="meetingId">The Meeting pertaining to the Agenda.</param>
        /// <returns>Responsible for returning a partial view with the converted domain to view model.</returns>
        public ActionResult GetAgendaMeetingDocument(int meetingId)
        {
            GetAgendaMeeting(meetingId);
        }

        /// <summary>
        /// Returns a Record of Meeting HTML view.
        /// </summary>
        /// <param name="meetingId">The Meeting pertaining to the Agenda.</param>
        /// <returns>Responsible for returning a partial view with the converted domain to view model.</returns>
        public ActionResult GetRecordOfMeetingDocument(int meetingId)
        {
            GetRecordOfMeeting(meetingId);
        }

        /// <summary>
        /// Gets an Agenda from the database where the Agenda is for the given Meeting.
        /// </summary>
        /// <param name="meetingId"></param>
        private void GetAgendaMeeting(int meetingId)
        {
            var agendaMeeting = repository.SectionHeaderRepository
                .Get(sh => sh.MeetingId == meetingId);
        }

        /// <summary>
        /// Gets a Record of Meeting from the database where the ROM is for a given Meeting.
        /// </summary>
        /// <param name="meetingId"></param>
        private void GetRecordOfMeeting(int meetingId)
        {
            var recordOfMeeting = repository.ReportRepository
                .Get(r => r.MeetingId == meetingId);
        }
	}
}