using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Configures the mapping between the <see cref="RecordReference"/> domain object and the database.
    /// </summary>
    internal class RecordReferenceMap : EntityTypeConfiguration<RecordReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReferenceMap"/> class.
        /// </summary>
        public RecordReferenceMap()
        {
            ToTable(nameof(RecordReference));

            HasRequired(reference => reference.RecordAgendaItem);
        }
    }
}
