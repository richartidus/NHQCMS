using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from a change proposal.
    /// </summary>
    internal class ChangeProposalResolver : BaseGroupResolver
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalResolver"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to retrieve database information from.</param>
        public ChangeProposalResolver(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Resolves the group from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the group from.</param>
        /// <returns>Group associated with the object.</returns>
        public override Group GetGroup(int sourceObjectId)
        {
            var changeProposal = UnitOfWork.GetRepository<ChangeProposal>().Get(sourceObjectId);
            return changeProposal.SubmittedTo();
        }
    }
}
