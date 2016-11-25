using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Configures the mapping between the <see cref="AgendaActionItem"/> domain object and the database.
    /// </summary>
    internal class AgendaActionItemMap : EntityTypeConfiguration<AgendaActionItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionItemMap"/> class.
        /// </summary>
        public AgendaActionItemMap()
        {
            ToTable(nameof(AgendaActionItem));

            HasRequired(actionItem => actionItem.AgendaAgendaItem);

            HasRequired(actionItem => actionItem.AgendaAction);
        }
    }
}
