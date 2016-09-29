using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class SectionHeaderMap : EntityTypeConfiguration<SectionHeader>
    {
        public SectionHeaderMap()
        {
            ToTable("SectionHeader");
            HasKey(agenda => agenda.Id);

            Property(agenda => agenda.Name)
                .IsRequired()
                .HasMaxLength(MeetingManagementConstants.MaximumLength);

            Property(agenda => agenda.Position)
                .IsRequired();

            HasRequired(sectionHeader => sectionHeader.Agenda);
        }
    }
}
