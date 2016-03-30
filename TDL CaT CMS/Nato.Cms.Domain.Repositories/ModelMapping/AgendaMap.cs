using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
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
