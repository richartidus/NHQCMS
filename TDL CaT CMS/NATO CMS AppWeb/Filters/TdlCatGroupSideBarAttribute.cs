using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Ninject;
using System;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Attribute for passing the group property to the SideBar.
    /// </summary>
    public class TdlCatGroupSideBarAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// Gets the ID from the group property and stores it in TempData so navigation controller can use it later.
        /// </summary>
        /// <param name="filterContext">The context the request is executing in.</param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {            
            filterContext.Controller.TempData["SideBar_GroupId"] = 3;
        }
    }
}