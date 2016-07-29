using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class ActionItemResponseMap : EntityTypeConfiguration<ActionItemResponse>
    {
        public ActionItemResponseMap()
        {
            ToTable("ActionItemResponse");
            HasKey(actionItemResponse => actionItemResponse.Id);

            HasRequired(actionItemResponse => actionItemResponse.RecordActionItem);
        }
    }
}
