using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
   
    /// <summary>
    /// Gets the group from a voting period id.
    /// </summary>
    class VotingPeriodResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from a report.
        /// </summary>
        public VotingPeriodResolver(UnitOfWork unitOfWork) : base(unitOfWork) { }

        /// <summary>
        /// Resolves the group from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the group from.</param>
        /// <returns>Group associated with the object.</returns>
        public override Group GetGroup(int sourceObjectId)
        {
            var votingPeriod = UnitOfWork.GetRepository<VotingPeriod>().Get(sourceObjectId);
            return votingPeriod.Meeting.Group;
        }


    }
}
