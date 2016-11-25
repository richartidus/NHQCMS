using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Configures the mapping between the <see cref="AgendaReference"/> domain object and the database.
    /// </summary>
    internal class AgendaReferenceMap : EntityTypeConfiguration<AgendaReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaReferenceMap"/> class.
        /// </summary>
        public AgendaReferenceMap()
        {
            ToTable(nameof(AgendaReference));

            HasRequired(reference => reference.AgendaAgendaItem);
        }
    }
}
