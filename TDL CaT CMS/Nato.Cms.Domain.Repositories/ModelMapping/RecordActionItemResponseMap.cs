using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class RecordActionItemResponseMap : EntityTypeConfiguration<RecordActionItemResponse>
    {
        public RecordActionItemResponseMap()
        {
            ToTable("RecordActionItemResponse");
            HasKey(actionItemResponse => actionItemResponse.Id);

            HasRequired(actionItemResponse => actionItemResponse.RecordActionItem);
        }
    }
}
