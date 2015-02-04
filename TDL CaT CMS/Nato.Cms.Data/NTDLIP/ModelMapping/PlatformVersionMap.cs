using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.NTDLIP.ModelMapping
{
    class PlatformVersionMap : EntityTypeConfiguration<PlatformVersion>
    {
        public PlatformVersionMap()
        {
            ToTable("PlatformVersion");
            HasKey(pv => pv.Id);
            Property(pv => pv.Name).IsOptional();
            Property(pv => pv.Comment).IsOptional();
            Property(pv => pv.StartDate).IsOptional();
            Property(pv => pv.EndDate).IsOptional();
        }
    }
}
