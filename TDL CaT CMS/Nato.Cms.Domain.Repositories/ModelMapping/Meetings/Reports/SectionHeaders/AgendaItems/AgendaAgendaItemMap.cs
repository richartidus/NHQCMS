using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories.Constants;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Configures the mapping between the <see cref="AgendaAgendaItem"/> domain object and the database.
    /// </summary>
    public class AgendaAgendaItemMap : EntityTypeConfiguration<AgendaAgendaItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaAgendaItemMap"/> class.
        /// </summary>
        public AgendaAgendaItemMap()
        {
            ToTable("AgendaItem");

            HasKey(agendaAgendaItem => agendaAgendaItem.Id);

            Property(agendaAgendaItem => agendaAgendaItem.Position)
                .IsRequired();

            Property(agendaAgendaItem => agendaAgendaItem.Name)
                .IsRequired()
                .HasMaxLength(MeetingManagementConstants.MaximumLength);

            HasRequired(agendaAgendaItem => agendaAgendaItem.Section_Header);
        }
    }
}
