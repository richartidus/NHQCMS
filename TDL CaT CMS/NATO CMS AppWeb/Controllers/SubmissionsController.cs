using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class SubmissionsController : CmsController
    {


        public SubmissionsController(UnitOfWork unitOfWork) : base(unitOfWork) { }
        
        // GET: Submissions
        [GroupSideBar("id")]
        public ActionResult MeetingList(int id)
        {
            var group = GetRepository<Group>().Get(id);

            var model = new SubmissionMeetingListViewModel();
            model.Group = group.Name;

            
            return View(model);
        }
    }
}