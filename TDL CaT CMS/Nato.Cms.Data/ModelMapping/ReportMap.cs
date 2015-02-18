using Nato.Cms.Models.Domain;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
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
