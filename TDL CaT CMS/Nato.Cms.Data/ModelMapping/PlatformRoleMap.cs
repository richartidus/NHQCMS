using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Data.ModelMapping
{
    class PlatformRoleMap: EntityTypeConfiguration<PlatformRole>
    {
        public PlatformRoleMap()
        {
            ToTable("PlatformRole");
            HasKey(pr => pr.Id);
            Property(pr => pr.Name).IsRequired();
        }
    }
}
