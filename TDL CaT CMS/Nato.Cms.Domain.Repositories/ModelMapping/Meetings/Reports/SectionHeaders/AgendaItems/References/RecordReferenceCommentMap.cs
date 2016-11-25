using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Configures the mapping between the <see cref="RecordReferenceComment"/> domain object and the database.
    /// </summary>
    internal class RecordReferenceCommentMap : EntityTypeConfiguration<RecordReferenceComment>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReferenceCommentMap"/> class.
        /// </summary>
        public RecordReferenceCommentMap()
        {
            ToTable(nameof(RecordReferenceComment));

            Property(recordReferenceComment => recordReferenceComment.Comment)
                .IsRequired();

            HasRequired(recordReferenceComment => recordReferenceComment.RecordReference);
        }
    }
}
