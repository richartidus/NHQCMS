using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Repositories.Constants;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// Configures the mapping between the <see cref="RecordSectionHeader"/> domain object and the database.
    /// </summary>
    internal class RecordSectionHeaderMap : EntityTypeConfiguration<RecordSectionHeader>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeaderMap"/> class.
        /// </summary>
        public RecordSectionHeaderMap()
        {
            ToTable("RecordSectionHeader");

            HasKey(recordSectionHeader => recordSectionHeader.Id);

            Property(recordSectionHeader => recordSectionHeader.Position)
                .IsRequired();

            Property(recordSectionHeader => recordSectionHeader.Name)
                .IsRequired()
                .HasMaxLength(MeetingManagementConstants.MaximumLength);

            HasRequired(recordSectionHeader => recordSectionHeader.Report);

            Property(recordSectionHeader => recordSectionHeader.IsDeleted)
                .IsRequired();
        }
    }
}
