using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class BranchModelMap : EntityTypeConfiguration<Branch>
    {
        public BranchModelMap()
        {
            ToTable("Branch");
            Property(branch => branch.Name)
                .IsRequired();
        }
    }
}
