using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.ModelMapping
{
    class ActionItemNationsMap : EntityTypeConfiguration<ActionItemNations>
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
