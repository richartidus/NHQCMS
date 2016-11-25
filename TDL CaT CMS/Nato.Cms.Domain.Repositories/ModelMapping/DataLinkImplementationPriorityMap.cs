using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DataLinkImplementationPriorityMap : EntityTypeConfiguration<DataLinkImplementationPriority>
    {
        public DataLinkImplementationPriorityMap()
        {
            ToTable(nameof(DataLinkImplementationPriority));

            HasKey(p => p.Id);
            Property(p => p.Name).IsRequired();
        }
    }
}
