using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class SubmissionsController : CmsController
    {


        public SubmissionsController(UnitOfWork unitOfWork) : base(unitOfWork) { }
        
        /// <summary>
        /// Returns a view containing list of meetings from which users can select to view document submissions
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [GroupSideBar("id")]
        public ActionResult MeetingList(int id)
        {
            var model = new SubmissionMeetingListViewModel();
            var view = default (ActionResult);

            try
            {
                var group = GetRepository<Group>().Get(id);
                model.Group = group.Name;
                var meetings = GetRepository<Meeting>().Get(m => m.Group.Id == id && m.End > new DateTime(1993, 07, 01)).OrderByDescending(m=>m.Start);
                var modelConverter = new MeetingModelConverter();
                model.Meetings = meetings.Select(m => modelConverter.ConvertToViewModel(m));
                view = View(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);            
            }
           
            return view;
        }
    }
}