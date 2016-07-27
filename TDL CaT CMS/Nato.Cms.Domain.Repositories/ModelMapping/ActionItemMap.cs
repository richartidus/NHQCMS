using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ActionItemMap : EntityTypeConfiguration<ActionItem>
    {
        public ActionItemMap()
        {
            ToTable("ActionItem");

            HasRequired(actionItem => actionItem.Report);

            Property(actionItem => actionItem.ActionItemNumber)
                .IsRequired();
        }
    }
}
