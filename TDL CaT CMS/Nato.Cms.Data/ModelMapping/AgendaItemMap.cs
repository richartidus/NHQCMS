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
                .HasMaxLength(100);

            Property(agenda => agenda.Position)
                .IsRequired();

            Property(agenda => agenda.Use_Next_Agenda)
                .IsRequired();
        }
    }
}
