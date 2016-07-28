using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ActionItemActioneeMap : EntityTypeConfiguration<ActionItemActionee>
    {
        public ActionItemActioneeMap()
        {
            ToTable("ActionItemActionee");

            HasRequired(actionItemActionee => actionItemActionee.ActionItem);
            HasRequired(actionItemActionee => actionItemActionee.Actionee);

            Property(actionItemActionee => actionItemActionee.InclusionType)
                .IsRequired();
        }
    }
}
