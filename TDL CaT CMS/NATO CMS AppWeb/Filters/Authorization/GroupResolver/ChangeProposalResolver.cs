using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from a change proposal.
    /// </summary>
    internal class ChangeProposalResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from a change proposal.
        /// <param name="unitOfWork">Unit of work to retrieve database information from.</param>
        /// </summary>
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
