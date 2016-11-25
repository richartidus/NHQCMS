using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Configures the mapping between the <see cref="RecordActionComment"/> domain object and the database.
    /// </summary>
    internal class RecordActionCommentMap : EntityTypeConfiguration<RecordActionComment>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionCommentMap"/> class.
        /// </summary>
        public RecordActionCommentMap()
        {
            ToTable(nameof(RecordActionComment));

            HasRequired(recordActionComment => recordActionComment.RecordAction);
        }
    }
}
