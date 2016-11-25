using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class BranchModelMap : EntityTypeConfiguration<Branch>
    {
        public BranchModelMap()
        {
            ToTable(nameof(Branch));

            Property(branch => branch.Name)
                .IsRequired();
        }
    }
}
