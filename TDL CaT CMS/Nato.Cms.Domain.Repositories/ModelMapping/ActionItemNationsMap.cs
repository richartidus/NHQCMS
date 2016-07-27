using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ActionItemNationsMap : EntityTypeConfiguration<ActionItemActionees>
    {
        public ActionItemNationsMap()
        {
            ToTable("ActionItemNations");

            Property(actionItemNations => actionItemNations.MeetingActionItemId)
                .IsRequired();

            Property(actionItemNations => actionItemNations.NationId)
                .IsRequired();

            Property(actionItemNations => actionItemNations.IsIncluded)
                .IsRequired();
        }
    }
}
