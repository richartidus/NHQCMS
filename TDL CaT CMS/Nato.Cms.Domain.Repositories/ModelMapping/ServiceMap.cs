using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.ModelMapping
{
    internal class ServiceMap : EntityTypeConfiguration<Service>
    {
        public ServiceMap()
        {
            ToTable("Service");
            HasKey(s => s.Id);
            Property(s => s.Name).IsRequired();
        }
    }
}
