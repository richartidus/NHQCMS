using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class PlatformMap : EntityTypeConfiguration<Platform>
    {
        public PlatformMap()
        {
            ToTable(nameof(Platform));

            HasKey(p => p.Id);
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
