using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class ReportMap : EntityTypeConfiguration<Report>
    {
        public ReportMap()
        {
            ToTable("Report");
            HasKey(report => report.Id);

            Property(report => report.MeetingId)
                .IsRequired();
        }
    }
}
