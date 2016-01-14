using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Models.Domain;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    public class AgendaItemMap : EntityTypeConfiguration<AgendaItem>
    {
        public AgendaItemMap()
        {
            ToTable("AgendaItem");
            HasKey(agenda => agenda.Id);

            Property(agenda => agenda.Name)
                .IsRequired()
                .HasMaxLength(MeetingManagementConstants.MaximumLength);

            Property(agenda => agenda.Position)
                .IsRequired();

            this.Ignore(reportAgendaItem => reportAgendaItem.AgendActionItems);
        }
    }
}
