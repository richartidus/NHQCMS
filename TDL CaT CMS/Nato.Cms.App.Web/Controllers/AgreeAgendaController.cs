using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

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

        [RequireGroupPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingId)]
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
