using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.DGWM
{
    /// <summary>
    /// Service for interaction with <see cref="DgwmWorkflowReviewLine"/> entities.
    /// </summary>
    public class DgwmWorkflowReviewLineService : BaseDbEntityService<DgwmWorkflowReviewLine>, IDgwmWorkflowReviewLineService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowReviewLineService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public DgwmWorkflowReviewLineService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Method for getting all the <see cref="DgwmWorkflowReviewLine"/>(s) where the given <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get all the <see cref="DgwmWorkflowReviewLine"/>(s) for.</param>
        /// <returns>All the <see cref="DgwmWorkflowReviewLine"/>(s) where the given <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.</returns>
        public IEnumerable<DgwmWorkflowReviewLine> GetDgwmWorkflowReviewLinesForReviewer(User user)
        {
            var returnResult = new List<DgwmWorkflowReviewLine>();
            returnResult = GetAll()
            .Where(reviewLine =>
                reviewLine.Reviewer != null &&
                reviewLine.Reviewer.Id == user.Id)
            .ToList();

            return returnResult;
        }
    }
}
