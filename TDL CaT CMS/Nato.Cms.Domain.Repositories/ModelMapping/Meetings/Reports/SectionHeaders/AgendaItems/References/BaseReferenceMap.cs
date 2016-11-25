using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Configures the mapping between the <see cref="BaseReference"/> domain object and the database.
    /// </summary>
    internal class BaseReferenceMap : EntityTypeConfiguration<BaseReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseReferenceMap"/> class.
        /// </summary>
        public BaseReferenceMap()
        {
            ToTable(nameof(BaseReference));

            Property(reference => reference.Position)
                .IsRequired();

            HasRequired(reference => reference.Revision);
        }
    }
}
