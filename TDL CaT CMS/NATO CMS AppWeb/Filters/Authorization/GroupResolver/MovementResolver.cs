using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from a movement.
    /// </summary>
    internal class MovementResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from a movement.
        /// </summary>
        public MovementResolver(UnitOfWork unitOfWork)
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
            var movement = UnitOfWork.GetRepository<Movement>().Get(sourceObjectId);
            return movement.ChangeProposal.SubmittedTo();
        }
    }
}
