using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.ModelMapping
{
    class DataLinkMap:EntityTypeConfiguration<DataLink>
    {
        public DataLinkMap()
        {
            ToTable("DataLink");
            HasKey(d => d.Id);
            Property(d => d.Name).IsRequired();
            Property(d => d.CategoryId).IsOptional();
        }
    }
}
