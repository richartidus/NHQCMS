using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Configures the mapping between the <see cref="BaseAction"/> domain object and the database.
    /// </summary>
    internal class BaseActionMap : EntityTypeConfiguration<BaseAction>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionMap"/> class.
        /// </summary>
        public BaseActionMap()
        {
            ToTable(nameof(BaseAction));

            Property(action => action.Position)
                .IsRequired();

            Property(action => action.Description)
                .IsRequired()
                .HasMaxLength(BaseAction.DescriptionMaxLength);
        }
    }
}
