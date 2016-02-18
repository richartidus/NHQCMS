using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ImsDocumentMap : EntityTypeConfiguration<ImsDocument>
    {
        public ImsDocumentMap()
        {
            ToTable("ImsDocument");
            HasKey(cp => cp.Id);
        }
    }
}
