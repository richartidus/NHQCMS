using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Models.Domain;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    class ReportSectionHeaderMap : EntityTypeConfiguration<ReportSectionHeader>
    {
        public ReportSectionHeaderMap()
        {
            ToTable("ReportSectionHeader");
            HasKey(reportSectionHeader => reportSectionHeader.Id);

            Property(reportSectonHeader => reportSectonHeader.Name)
                .IsRequired()
                .HasMaxLength(new MeetingManagementConstants().GetMaximumLength);

            Property(reportSectionHeader => reportSectionHeader.Position)
                .IsRequired();

            Property(reportSectionHeader => reportSectionHeader.IsDeleted)
                .IsRequired();

        }
    }
}
