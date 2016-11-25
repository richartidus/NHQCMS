using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Repositories.Constants;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// Configures the mapping between the <see cref="AgendaSectionHeader"/> domain object and the database.
    /// </summary>
    public class AgendaSectionHeaderMap : EntityTypeConfiguration<AgendaSectionHeader>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaSectionHeaderMap"/> class.
        /// </summary>
        public AgendaSectionHeaderMap()
        {
            ToTable(nameof(AgendaSectionHeader));

            HasKey(agendaSectionHeader => agendaSectionHeader.Id);

            Property(agendaSectionHeader => agendaSectionHeader.Position)
                .IsRequired();

            Property(agendaSectionHeader => agendaSectionHeader.Name)
                .IsRequired()
                .HasMaxLength(MeetingManagementConstants.MaximumLength);

            HasRequired(agendaSectionHeader => agendaSectionHeader.Agenda);
        }
    }
}
