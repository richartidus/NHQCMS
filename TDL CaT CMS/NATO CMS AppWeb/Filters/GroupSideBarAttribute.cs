using System;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Attribute for passing the group property to the SideBar.
    /// </summary>
    public class GroupSideBarAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// The name of the property containing the database ID of the group the sidebar is for.
        /// </summary>
        public string GroupIdProperty { get; set; }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="groupIdProperty">The name of the property containing the ID of the group the sidebar is for.</param>
        public GroupSideBarAttribute(string groupIdProperty)
        {
            GroupIdProperty = groupIdProperty;
        }

        /// <summary>
        /// Gets the ID from the group property and stores it in TempData so navigation controller can use it later.
        /// </summary>
        /// <param name="filterContext">The context the request is executing in.</param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var groupIdProperty = filterContext.Controller.ValueProvider.GetValue(GroupIdProperty);

            if (groupIdProperty != null)
            {
                filterContext.Controller.TempData["SideBar_GroupId"] = Convert.ToInt32(groupIdProperty.AttemptedValue);
            }
            else
            {
                filterContext.Controller.TempData["SideBar_GroupId"] = null;
            }
        }
    }
}