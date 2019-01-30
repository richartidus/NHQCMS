using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.DGWM.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DgwmWorkflowReviewLineService"/>.
    /// </summary>
    public interface IDgwmWorkflowReviewLineService : IBaseDbEntityService<DgwmWorkflowReviewLine>
    {
        /// <summary>
        /// Method for getting all the <see cref="DgwmWorkflowReviewLine"/>(s) where the given <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get all the <see cref="DgwmWorkflowReviewLine"/>(s) for.</param>
        /// <returns>All the <see cref="DgwmWorkflowReviewLine"/>(s) where the given <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.</returns>
        IEnumerable<DgwmWorkflowReviewLine> GetDgwmWorkflowReviewLinesForReviewer(User user);
    }
}
