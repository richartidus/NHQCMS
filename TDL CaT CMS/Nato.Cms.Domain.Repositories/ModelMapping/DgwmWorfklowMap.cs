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
            HasOptional(workflow => workflow.PreviousReview).WithRequired(previous => previous.Workflow)
                .Map(m =>
                {
                    m.MapKey("Workflow_Id");
                });
        }
    }
}
