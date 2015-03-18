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

        //
        // GET: /MeetingDocuments/
        public ActionResult Index()
        {
            return View();
        }
	}
}