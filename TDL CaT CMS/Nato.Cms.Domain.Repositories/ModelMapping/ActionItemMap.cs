using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ActionItemMap : EntityTypeConfiguration<ActionItem>
    {
        public ActionItemMap()
        {
            ToTable("ActionItem");

            Property(ActionItem => ActionItem.ActionItemNumber)
                .IsRequired();
        }
    }
}
