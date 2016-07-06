using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    public class AgreeAgendaController : CmsController
    {
        public AgreeAgendaController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingId)]
        public JsonResult CanAgendaBeAgreed(int id)
        {
            var returnValue = default(JsonResult);
            var meeting = GetRepository<Meeting>().Get(id);
            if (DateTime.UtcNow.Date >= meeting.Start.Date)
            {
                returnValue = Json(new { AgendaCanBeAgreed = true }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                returnValue = Json(new { AgendaCanBeAgreed = false }, JsonRequestBehavior.AllowGet);
            }

            return returnValue;
        }
    }
}
