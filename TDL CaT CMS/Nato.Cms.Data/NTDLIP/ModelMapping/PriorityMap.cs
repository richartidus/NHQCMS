using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.ModelMapping
{
    class PriorityMap:EntityTypeConfiguration<Priority>
    {
        public PriorityMap()
        {
            ToTable("Priority");
            HasKey(p => p.Id);
            Property(p => p.Name).IsRequired();
        }
    }
}
