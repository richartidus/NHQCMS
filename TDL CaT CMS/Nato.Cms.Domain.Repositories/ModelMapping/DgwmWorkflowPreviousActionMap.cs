using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.DGWMWorkflow;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DgwmWorkflowPreviousActionMap : EntityTypeConfiguration<DgwmWorkflowPreviousReviewAction>
    {
        public DgwmWorkflowPreviousActionMap()
        {
            ToTable(nameof(DgwmWorkflowPreviousReviewAction));
            HasKey(previous => previous.Id);
        }
    }
}
