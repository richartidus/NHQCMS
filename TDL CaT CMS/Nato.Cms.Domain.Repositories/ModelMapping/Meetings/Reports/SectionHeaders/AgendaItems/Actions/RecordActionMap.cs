using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Configures the mapping between the <see cref="RecordAction"/> domain object and the database.
    /// </summary>
    internal class RecordActionMap : EntityTypeConfiguration<RecordAction>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionMap"/> class.
        /// </summary>
        public RecordActionMap()
        {
            ToTable(nameof(RecordAction));

            HasRequired(action => action.RecordAgendaItem);

            HasMany(action => action.RecordActionItems)
                .WithRequired(actionItem => actionItem.RecordAction);
        }
    }
}
