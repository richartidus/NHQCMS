using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ActionItemNationsMap : EntityTypeConfiguration<ActionItemNations>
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
