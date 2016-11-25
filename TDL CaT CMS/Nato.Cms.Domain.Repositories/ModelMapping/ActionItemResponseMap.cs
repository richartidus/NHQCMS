using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class ActionItemResponseMap : EntityTypeConfiguration<ActionItemResponse>
    {
        public ActionItemResponseMap()
        {
            ToTable(nameof(ActionItemResponse));

            HasKey(actionItemResponse => actionItemResponse.Id);

            HasRequired(actionItemResponse => actionItemResponse.ActionItem);
        }
    }
}
