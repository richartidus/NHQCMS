using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from an agenda reference.
    /// </summary>
    internal class AgendaReferenceResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from an agenda reference.
        /// </summary>
        public AgendaReferenceResolver(UnitOfWork unitOfWork)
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
            var agendaReference = UnitOfWork.GetRepository<AgendaReferences>().Get(sourceObjectId);
            return agendaReference.AgendaItem.Section_Header.Meeting.Group;
        }
    }
}
