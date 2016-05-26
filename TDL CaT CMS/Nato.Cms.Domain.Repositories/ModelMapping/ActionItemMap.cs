using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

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
