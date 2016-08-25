using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Configures the mapping between the <see cref="RecordActionItem"/> domain object and the database.
    /// </summary>
    internal class RecordActionItemMap : EntityTypeConfiguration<RecordActionItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItemMap"/> class.
        /// </summary>
        public RecordActionItemMap()
        {
            ToTable("RecordActionItem");

            HasRequired(actionItem => actionItem.ReportAgendaItem);

            Property(actionItem => actionItem.Status)
                .IsRequired();
        }
    }
}
