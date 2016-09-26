using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class AgendaMap : EntityTypeConfiguration<Agenda>
    {
        public AgendaMap()
        {
            ToTable("Agenda");
            HasKey(fr => fr.Id);

            HasRequired(agenda => agenda.Meeting);

            Ignore(a => a.SectionHeaders);
        }
    }
}
