using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class MultiLinkDocumentMap:EntityTypeConfiguration<MultiLinkDocument>
    {
        public MultiLinkDocumentMap()
        {
            ToTable("MultiLinkDocuments");
            HasKey(mld => mld.Id);
            Property(mld => mld.MlNumber).IsRequired();
        }
    }
}
