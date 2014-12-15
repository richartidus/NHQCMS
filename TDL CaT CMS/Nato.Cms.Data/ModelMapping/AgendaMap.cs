using Nato.Cms.Models.Domain;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    public class AgendaMap : EntityTypeConfiguration<Agenda>
    {
        public AgendaMap()
        {
            ToTable("Agenda");
            HasKey(agenda => agenda.Id);
            HasRequired(agenda => agenda.SectionHeaderIds); // Is this right? meh. Foreign keys and the like.
        }
    }
}
