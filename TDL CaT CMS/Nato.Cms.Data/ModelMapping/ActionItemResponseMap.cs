using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class ActionItemResponseMap : EntityTypeConfiguration<ActionItemResponse>
    {
        public ActionItemResponseMap()
        {
            ToTable("ActionItemResponse");
            HasKey(actionItemResponse => actionItemResponse.Id);
        }
    }
}
