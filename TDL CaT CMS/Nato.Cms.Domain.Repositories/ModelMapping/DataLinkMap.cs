using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DataLinkMap : EntityTypeConfiguration<DataLink>
    {
        public DataLinkMap()
        {
            ToTable(nameof(DataLink));

            HasKey(d => d.Id);
            Property(d => d.Name).IsRequired();
            Property(d => d.CategoryId).IsOptional();
        }
    }
}
