using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.GroupResolver
{
    /// <summary>
    /// Gets the <see cref="Group"/> from an <see cref="AgendaReference"/>.
    /// </summary>
    internal class AgendaReferenceResolver : BaseGroupResolver
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaReferenceResolver"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use when resolving <see cref="Group"/> from database.</param>
        public AgendaReferenceResolver(UnitOfWork unitOfWork)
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
            var agendaReference = UnitOfWork.GetRepository<AgendaReference>().Get(sourceObjectId);
            return agendaReference.AgendaAgendaItem.AgendaSectionHeader.Agenda.Meeting.Group;
        }
    }
}
