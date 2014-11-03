using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class MultiLinkDocumentsMap:EntityTypeConfiguration<MultiLinkDocuments>
    {
        public MultiLinkDocumentsMap()
        {
            ToTable("MultiLinkDocuments");
            HasKey(mld => mld.Id);
            Property(mld => mld.ChangeProposalId).IsRequired();
        }
    }
}
