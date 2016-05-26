using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class PlatformRoleMap : EntityTypeConfiguration<PlatformRole>
    {
        public PlatformRoleMap()
        {
            ToTable("PlatformRole");
            HasKey(pr => pr.Id);
            Property(pr => pr.Name).IsRequired();
        }
    }
}
