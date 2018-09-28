using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.DGWMWorkflow;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DgwmWorfklowMap : EntityTypeConfiguration<DgwmWorkflow>
    {
        public DgwmWorfklowMap()
        {
            ToTable(nameof(DgwmWorkflow));

            HasKey(worfklow => worfklow.Id);
            HasMany(workflow => workflow.ReviewerLines)
                .WithRequired(line => line.Workflow)
                .WillCascadeOnDelete(true);
        }
    }
}
