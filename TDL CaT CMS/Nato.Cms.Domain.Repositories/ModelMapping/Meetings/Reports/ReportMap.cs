using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports
{
    /// <summary>
    /// Configures the mapping between the <see cref="Report"/> domain object and the database.
    /// </summary>
    public class ReportMap : EntityTypeConfiguration<Report>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportMap"/> class.
        /// </summary>
        public ReportMap()
        {
            ToTable("Report");

            HasKey(record => record.Id);

            HasRequired(record => record.Meeting);
        }
    }
}
