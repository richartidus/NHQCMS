using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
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

            Ignore(reportAgendaItem => reportAgendaItem.AgendActionItems);
        }
    }
}
