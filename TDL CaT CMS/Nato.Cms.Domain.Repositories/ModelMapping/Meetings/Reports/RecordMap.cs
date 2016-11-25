using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports
{
    /// <summary>
    /// Configures the mapping between the <see cref="Record"/> domain object and the database.
    /// </summary>
    public class RecordMap : EntityTypeConfiguration<Record>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordMap"/> class.
        /// </summary>
        public RecordMap()
        {
            ToTable(nameof(Record));

            HasKey(record => record.Id);

            HasRequired(record => record.Meeting);
        }
    }
}
