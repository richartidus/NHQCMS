using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports
{
    /// <summary>
    /// Service for working with <see cref="Record"/>.
    /// </summary>
    public class RecordService : BaseDbEntityService<Record>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public RecordService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Gets a <see cref="Record"/> with eager loaded navigation properties for generating previews.
        /// </summary>
        /// <param name="id">ID of the <see cref="Record"/> to load.</param>
        /// <returns><see cref="Record"/> with eager loaded navigation properties for use in previews.</returns>
        /// <remarks>Includes are required to speed up queries when generating record previews.</remarks>
        public Record GetEagerLoadedForPreview(int id)
        {
            return Repository
                .UnderlyingDbSet()
                .Include(record => record.Meeting.Group)
                .Include(record => record.RecordSectionHeaders.Select(sectionHeader => sectionHeader.RecordAgendaItems.Select(agendaItem => agendaItem.RecordReferences.Select(recordReference => recordReference.MeetingRaisedAt))))
                .Include(record => record.RecordSectionHeaders.Select(sectionHeader => sectionHeader.RecordAgendaItems.Select(agendaItem => agendaItem.RecordReferences.Select(recordReference => recordReference.Revision.Document.Revisions))))
                .Include(record => record.RecordSectionHeaders.Select(sectionHeader => sectionHeader.RecordAgendaItems.Select(agendaItem => agendaItem.RecordActions.Select(recordAction => recordAction.Comments.Select(recordComment => recordComment.RecordActionItem)))))
                .Include(record => record.RecordSectionHeaders.Select(sectionHeader => sectionHeader.RecordAgendaItems.Select(agendaItem => agendaItem.RecordActions.Select(recordAction => recordAction.RecordActionItem))))
                .Single(record => record.Id == id);
        }
    }
}
