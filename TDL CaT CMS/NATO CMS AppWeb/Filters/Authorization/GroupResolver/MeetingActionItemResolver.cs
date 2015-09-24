using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from a meeting action item
    /// </summary>
    public class MeetingActionItemResolver:BaseGroupResolver
    {
        /// <summary>
        /// Creates a Resolver that gets the group from a meeting action item
        /// </summary>
        public MeetingActionItemResolver(UnitOfWork unitOfWork) : base(unitOfWork) { }

        /// <summary>
        /// Resolves the group from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the group from.</param>
        /// <returns>Group associated with the object.</returns>
        public override Group GetGroup(int sourceObjectId)
        {
            var meetingActionItem = UnitOfWork.GetRepository<MeetingActionItem>().Get(sourceObjectId);
            return meetingActionItem.Meeting.Group;
        }
    }
}