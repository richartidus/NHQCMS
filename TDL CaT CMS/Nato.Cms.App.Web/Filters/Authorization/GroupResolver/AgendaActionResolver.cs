using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from an agenda action.
    /// </summary>
    internal class AgendaActionResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from an agenda action.
        /// </summary>
        public AgendaActionResolver(UnitOfWork unitOfWork)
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
            var agendaAction = UnitOfWork.GetRepository<AgendaAction>().Get(sourceObjectId);
            return agendaAction.Agenda_Item.Section_Header.Meeting.Group;
        }
    }
}
