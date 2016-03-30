using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DataLinkImplementationPriorityMap : EntityTypeConfiguration<DataLinkImplementationPriority>
    {
        public DataLinkImplementationPriorityMap()
        {
            ToTable("DataLinkImplementationPriority");
            HasKey(p => p.Id);
            Property(p => p.Name).IsRequired();
        }
    }
}
