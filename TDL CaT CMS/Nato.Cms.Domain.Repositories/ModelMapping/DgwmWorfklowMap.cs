using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain.DGWMWorkflow;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DgwmWorfklowMap : EntityTypeConfiguration<DgwmWorkflow>
    {
        public DgwmWorfklowMap()
        {
            ToTable("DgwmWorkflow");
            HasKey(worfklow => worfklow.Id);
        }
    }
}
