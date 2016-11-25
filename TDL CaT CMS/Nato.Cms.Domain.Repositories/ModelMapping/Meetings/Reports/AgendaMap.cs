using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports
{
    /// <summary>
    /// Configures the mapping between the <see cref="Agenda"/> domain object and the database.
    /// </summary>
    internal class AgendaMap : EntityTypeConfiguration<Agenda>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaMap"/> class.
        /// </summary>
        public AgendaMap()
        {
            ToTable(nameof(Agenda));

            HasKey(agenda => agenda.Id);

            HasRequired(agenda => agenda.Meeting);
        }
    }
}
