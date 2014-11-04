using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class MultiDocumentsDocumentFileLinkMap:EntityTypeConfiguration<MultiDocumentsDocumentFileLink>
    {
        public MultiDocumentsDocumentFileLinkMap()
        {
            ToTable("MultiDocumentsDocumentFileLink");
            HasKey(mlddf => mlddf.Id);
            Property(mlddf => mlddf.MultiDocNumberId).IsRequired();
            Property(mlddf => mlddf.DocFileId).IsRequired();
        }
    }
}
