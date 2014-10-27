using System.Net;
using Microsoft.SharePoint.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class HomeController : Controller
    {
        //[SharePointContextFilter]
        public ActionResult Index()
        {
            return View();
        }   
    }
}
