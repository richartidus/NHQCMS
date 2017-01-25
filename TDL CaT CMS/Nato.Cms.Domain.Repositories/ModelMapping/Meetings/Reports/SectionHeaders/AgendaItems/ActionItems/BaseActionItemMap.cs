using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Configures the mapping between the <see cref="BaseActionItem"/> domain object and the database.
    /// </summary>
    internal class BaseActionItemMap : EntityTypeConfiguration<BaseActionItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionItemMap"/> class.
        /// </summary>
        public BaseActionItemMap()
        {
            ToTable(nameof(BaseActionItem));

            Property(actionItem => actionItem.Number)
                .IsRequired();

            Property(actionItem => actionItem.Description)
                .IsRequired();

            // Set precision to 0 since milliseconds aren't used.
            Property(actionItem => actionItem.Deadline)
                .IsRequired()
                .HasPrecision(0);

            Property(actionItem => actionItem.SilenceProcedure)
                .IsRequired();

            Property(actionItem => actionItem.IncludeAllActionees)
                .IsRequired();

            HasMany(actionItem => actionItem.SelfExemptedActionees)
                .WithMany()
                .Map(mappingConfiguration => mappingConfiguration
                    .ToTable(nameof(BaseActionItem) + nameof(BaseActionItem.SelfExemptActionee)));

            HasMany(actionItem => actionItem.ExplicitlyIncludedActioneesStorage)
                .WithMany()
                .Map(mappingConfiguration => mappingConfiguration
                    .ToTable(nameof(BaseActionItem) + nameof(BaseActionItem.ExplicitlyIncludedActionees)));
        }
    }
}
