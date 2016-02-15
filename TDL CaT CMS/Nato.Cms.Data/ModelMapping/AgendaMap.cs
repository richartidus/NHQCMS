using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    internal class AgendaMap : EntityTypeConfiguration<Agenda>
    {
        public AgendaMap()
        {
            ToTable("Agenda");
            HasKey(fr => fr.Id);
            Ignore(a => a.SectionHeaders);
        }
    }
}
