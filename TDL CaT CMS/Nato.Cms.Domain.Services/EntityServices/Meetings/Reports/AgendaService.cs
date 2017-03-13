using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports
{
    /// <summary>
    /// Service for working with <see cref="Agenda"/>.
    /// </summary>
    public class AgendaService : BaseDbEntityService<Agenda>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public AgendaService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Gets a <see cref="Agenda"/> with eager loaded navigation properties for generating previews.
        /// </summary>
        /// <param name="id">ID of the <see cref="Agenda"/> to load.</param>
        /// <returns><see cref="Agenda"/> with eager loaded navigation properties for use in previews.</returns>
        /// <remarks>Includes are required to speed up queries when generating agenda previews.</remarks>
        public Agenda GetEagerLoadedForPreview(int id)
        {
            return Repository
                .UnderlyingDbSet()
                .Include(agenda => agenda.Meeting.Group)
                .Include(agenda => agenda.AgendaSectionHeaders.Select(sectionHeader => sectionHeader.AgendaAgendaItems.Select(agendaItem => agendaItem.AgendaReferences.Select(reference => reference.MeetingRaisedAt))))
                .Include(agenda => agenda.AgendaSectionHeaders.Select(sectionHeader => sectionHeader.AgendaAgendaItems.Select(agendaItem => agendaItem.AgendaReferences.Select(reference => reference.Revision.Document.Revisions))))
                .Include(agenda => agenda.AgendaSectionHeaders.Select(sectionHeader => sectionHeader.AgendaAgendaItems.Select(agendaItem => agendaItem.AgendaActions.Select(action => action.AgendaActionItem))))
                .Single(agenda => agenda.Id == id);
        }
    }
}
