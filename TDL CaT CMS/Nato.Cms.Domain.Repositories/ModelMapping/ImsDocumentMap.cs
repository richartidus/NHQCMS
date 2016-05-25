using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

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
