using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    public class ActionItemController : CmsController
    {
        /// <summary>
        /// Constructor with simple repository pattern.
        /// </summary>
        public ActionItemController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Changes a Meeting Action Item's Status.
        /// </summary>
        /// <param name="id">The Id of the Meeting Action Item.</param>
        /// <returns>Whether or not the update was successful</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.ReportActionId)]
        public JsonResult UpdateActionStatus(int id, string status)
        {
            var response = new SaveResultViewModel();
            try
            {
                var meetingAction = GetRepository<RecordAction>().Get(mai => mai.Id == id).FirstOrDefault();

                switch (status)
                {
                    case "Discussed":
                        meetingAction.Status = DiscussionStatus.Discussed;
                        break;
                    case "NotDiscussed":
                        meetingAction.Status = DiscussionStatus.NotDiscussed;
                        break;
                    case "Revisited":
                        meetingAction.Status = DiscussionStatus.ToBeRevisited;
                        break;
                }

                GetRepository<RecordAction>().Save(meetingAction);
                response.Success = true;
            }
            catch (DbUpdateException ex)
            {
                response.ExceptionMessage = ex.Message;
            }

            return Json(response, JsonRequestBehavior.AllowGet);
        }
    }
}
