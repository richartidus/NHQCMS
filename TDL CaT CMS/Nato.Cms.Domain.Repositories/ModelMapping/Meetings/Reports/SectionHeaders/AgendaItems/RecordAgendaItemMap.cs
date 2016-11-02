using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories.Constants;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Configures the mapping between the <see cref="RecordAgendaItem"/> domain object and the database.
    /// </summary>
    internal class RecordAgendaItemMap : EntityTypeConfiguration<RecordAgendaItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAgendaItemMap"/> class.
        /// </summary>
        public RecordAgendaItemMap()
        {
            ToTable("ReportAgendaItem");

            HasKey(recordAgendaItem => recordAgendaItem.Id);

            Property(recordAgendaItem => recordAgendaItem.Position)
                .IsRequired();

            Property(recordAgendaItem => recordAgendaItem.Name)
                .IsRequired()
                .HasMaxLength(MeetingManagementConstants.MaximumLength);

            HasRequired(recordAgendaItem => recordAgendaItem.Report_Section_Header);

            Property(recordAgendaItem => recordAgendaItem.IsDeleted)
                .IsRequired();
        }
    }
}
