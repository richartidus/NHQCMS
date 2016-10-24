using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.SubmissionLog;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for displaying the Meeting Submission Log.
    /// </summary>
    public class SubmissionLogController : CmsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SubmissionLogController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Unit of Work for interaction with the database.</param>
        public SubmissionLogController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Page that displays the Meeting Log.
        /// </summary>
        /// <param name="id">Id of the Meeting that the log should be generated for.</param>
        /// <returns>Populated view-model for Meeting.</returns>
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireInGroupWithPermission(Permission.SubmissionsViewLog, "id", ResolverIdSource.MeetingId)]
        public ActionResult Log(int id)
        {
            var returnResult = default(ActionResult);

            try
            {
                var meeting = GetRepository<Meeting>().Get(id);

                var viewModel = new SubmissionLogViewModel
                {
                    MeetingId = meeting.Id,
                    MeetingNumber = meeting.Number,
                    GroupName = meeting.Group.Name,
                    AvailableMeetings = new SelectList(meeting.Group.GetAllNewOpenAndClosedMeetings(), "Id", "Number"),
                    DocumentTypes = GetRepository<DocumentType>().Get(),
                    PublishedRevisionsForDate = PopulatePublishedRevisions(meeting)
                };

                returnResult = View("Log", viewModel);
            }
            catch (EntityNotFoundException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Meeting Not Found.",
                    Message = "No Meeting could be found."
                };
                returnResult = errorView.ErrorViewResult;
            }

            return returnResult;
        }

        /// <summary>
        /// Determines the current Submission Log to show for the <see cref="Group"/>.
        /// </summary>
        /// <param name="id">The <see cref="Group"/> to lookup.</param>
        /// <returns>The current Submission Log to show for the <see cref="Group"/>.</returns>
        [RequireInGroupWithPermission(Permission.SubmissionsViewLog, "id")]
        public ActionResult Index(int id)
        {
            var group = GetRepository<Group>().Get(id);

            // Does the group have a current meeting?
            if (group.HasCurrentMeeting)
            {
                return RedirectToAction("Log", "SubmissionLog", new { id = group.CurrentMeeting.Id });
            }
            else
            {
                var errorView = new ErrorAlertView
                {
                    Title = $"No Open Meetings for {group.Name}",
                    Message = "There are no open meetings associated with this group."
                };
                return errorView.ErrorViewResult;
            }
        }

        /// <summary>
        /// Fetches the published <see cref="Revision"/>s for a <see cref="Meeting"/>, grouped by date.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to lookup.</param>
        /// <returns>The published <see cref="Revision"/>s for a <see cref="Meeting"/>, grouped by date.</returns>
        private List<SubmissionLogDateRevisionsViewModel> PopulatePublishedRevisions(Meeting meeting)
        {
            var publishedRevisionsByDate = new List<SubmissionLogDateRevisionsViewModel>();

            // Fetch the documents for the group.
            var documentsForGroup = GetRepository<CapabilityTeamDocument>().Get().Where(document => document.SubmittedTo().Id == meeting.Group.Id);

            // Fetch the published revisions from this meeting.
            var publishedRevisionsForMeeting = new List<Revision>();
            foreach (var document in documentsForGroup)
            {
                // For each published revision, add it to the date collection.
                foreach (var publishedRevision in document.GetPublishedRevisions(meeting))
                {
                    var existingSubmissionLogDate = publishedRevisionsByDate.FirstOrDefault(model => model.PublishedDate.Date == publishedRevision.ApprovedDate.Value.Date);
                    if (existingSubmissionLogDate != null)
                    {
                        existingSubmissionLogDate.PublishedRevisions.Add(publishedRevision);
                    }
                    else
                    {
                        publishedRevisionsByDate.Add(new SubmissionLogDateRevisionsViewModel(publishedRevision));
                    }
                }
            }

            return publishedRevisionsByDate;
        }
    }
}
