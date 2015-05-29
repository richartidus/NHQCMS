using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.ModelMapping
{
    class PlatformMap:EntityTypeConfiguration<Platform>
    {
        public PlatformMap()
        {
            ToTable("Platform");
            HasKey(p => p.Id);
            Property(p => p.LastModifiedById).IsRequired();
            Property(p => p.Name).IsRequired();
            Property(p => p.OwnerId).IsRequired();
            Property(p => p.ServiceId).IsRequired();
            Property(p => p.PlatformRoleId).IsOptional();
            Property(p => p.RetirementDate).IsOptional();
            Property(p => p.ReviewDate).IsOptional();
            Property(p => p.StartDate).IsOptional();
            Property(p => p.EndDate).IsOptional();
        }
    }
}
