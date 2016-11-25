using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Configures the mapping between the <see cref="RecordAgendaItemComment"/> domain object and the database.
    /// </summary>
    internal class RecordAgendaItemCommentMap : EntityTypeConfiguration<RecordAgendaItemComment>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAgendaItemCommentMap"/> class.
        /// </summary>
        public RecordAgendaItemCommentMap()
        {
            ToTable(nameof(RecordAgendaItemComment));

            Property(recordAgendaItemComment => recordAgendaItemComment.Comment)
                .IsRequired();

            HasRequired(recordAgendaItemComment => recordAgendaItemComment.RecordAgendaItem);
        }
    }
}
