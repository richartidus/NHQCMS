using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ReportSectionHeaderMap : EntityTypeConfiguration<ReportSectionHeader>
    {
        public ReportSectionHeaderMap()
        {
            ToTable("ReportSectionHeader");
            HasKey(reportSectionHeader => reportSectionHeader.Id);

            Property(reportSectonHeader => reportSectonHeader.Name)
                .IsRequired()
                .HasMaxLength(MeetingManagementConstants.MaximumLength);

            Property(reportSectionHeader => reportSectionHeader.Position)
                .IsRequired();

            Property(reportSectionHeader => reportSectionHeader.IsDeleted)
                .IsRequired();
        }
    }
}
