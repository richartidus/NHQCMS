using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DataLinkImplementationMap : EntityTypeConfiguration<DataLinkImplementationDetail>
    {
        public DataLinkImplementationMap()
        {
            ToTable("DataLinkImplementationDetail");
            HasKey(p => p.Id);
            Property(p => p.PlatformId).IsRequired();
            Property(p => p.DataLinkId).IsRequired();
            Property(p => p.PriorityId).IsRequired();
            Property(p => p.StartDate).IsRequired();
            Property(p => p.EndDate).IsRequired();
            Property(p => p.Status).IsRequired();
        }
    }
}
