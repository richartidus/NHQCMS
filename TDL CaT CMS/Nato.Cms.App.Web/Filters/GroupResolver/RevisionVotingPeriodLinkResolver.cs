using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Voting;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.GroupResolver
{
    /// <summary>
    /// Gets the <see cref="Group"/> from an <see cref="RevisionVotingPeriodLink"/>.
    /// </summary>
    internal class RevisionVotingPeriodLinkResolver : BaseGroupResolver
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RevisionVotingPeriodLinkResolver"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use when resolving <see cref="Group"/> from database.</param>
        public RevisionVotingPeriodLinkResolver(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Resolves the <see cref="Group"/> from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the <see cref="Group"/> from.</param>
        /// <returns><see cref="Group"/> associated with the object.</returns>
        public override Group GetGroup(int sourceObjectId)
        {
            var revisionVotingPeriodLink = UnitOfWork.GetRepository<RevisionVotingPeriodLink>().Get(sourceObjectId);
            return revisionVotingPeriodLink.VotingPeriod.Meeting.Group;
        }
    }
}
