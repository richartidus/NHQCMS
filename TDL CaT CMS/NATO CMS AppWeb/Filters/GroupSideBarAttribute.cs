using Nato.Cms.Data;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Ninject;
using System;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Filters
{
    public enum GroupSource
    {
        Id,
        MeetingId
    }

    /// <summary>
    /// Attribute for passing the group property to the SideBar.
    /// </summary>
    public class GroupSideBarAttribute : ActionFilterAttribute
    {
        private IKernel m_kernel;

        /// <summary>
        /// The name of the property containing the database ID of the group the sidebar is for.
        /// </summary>
        public string IdProperty { get; set; }

        public GroupSource SourceType { get; set; }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="idProperty">The name of the property containing the ID of the group the sidebar is for.</param>
        public GroupSideBarAttribute(string idProperty, GroupSource sourceType = GroupSource.Id)
        {
            IdProperty = idProperty;
            SourceType = sourceType;
            m_kernel = NinjectHelper.GetDbResolverWithTransientScope();
        }

        /// <summary>
        /// Gets the ID from the group property and stores it in TempData so navigation controller can use it later.
        /// </summary>
        /// <param name="filterContext">The context the request is executing in.</param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var groupIdProperty = filterContext.Controller.ValueProvider.GetValue(IdProperty);

            if (groupIdProperty != null)
            {
                var entityId = Convert.ToInt32(groupIdProperty.AttemptedValue);
                var groupId = default(int);

                switch (SourceType)
                {
                    case GroupSource.Id:
                        groupId = entityId;
                        break;
                    case GroupSource.MeetingId:
                        groupId = GetGroupId_ViaMeeting(entityId);
                        break;
                }
                
                filterContext.Controller.TempData["SideBar_GroupId"] = groupId;
            }
            else
            {
                filterContext.Controller.TempData["SideBar_GroupId"] = null;
            }
        }

        private int GetGroupId_ViaMeeting(int meetingId)
        {
            var meetingRepo = m_kernel.Get<IMeetingRepository>();
            return meetingRepo.Get(meetingId).GroupId;
        }
    }
}