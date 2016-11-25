using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// Configures the mapping between the <see cref="RecordSectionHeaderComment"/> domain object and the database.
    /// </summary>
    internal class RecordSectionHeaderCommentMap : EntityTypeConfiguration<RecordSectionHeaderComment>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeaderCommentMap"/> class.
        /// </summary>
        public RecordSectionHeaderCommentMap()
        {
            ToTable(nameof(RecordSectionHeaderComment));

            Property(recordSectionHeaderComment => recordSectionHeaderComment.Comment)
                .IsRequired();

            HasRequired(recordSectionHeaderComment => recordSectionHeaderComment.RecordSectionHeader);
        }
    }
}
