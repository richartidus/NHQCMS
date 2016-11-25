using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Configures the mapping between the <see cref="AgendaAction"/> domain object and the database.
    /// </summary>
    internal class AgendaActionMap : EntityTypeConfiguration<AgendaAction>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionMap"/> class.
        /// </summary>
        public AgendaActionMap()
        {
            ToTable(nameof(AgendaAction));

            HasRequired(agendaAction => agendaAction.AgendaAgendaItem);

            HasMany(agendaAction => agendaAction.AgendaActionItems)
                .WithRequired(agendaActionItem => agendaActionItem.AgendaAction);
        }
    }
}
