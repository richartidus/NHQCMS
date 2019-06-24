using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Responsible for showing draft documents that are in review
    /// </summary>
    public class ReviewController : CmsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReviewController"/> class.
        /// </summary>
        /// <param name="logger">The logger to log exceptions.</param>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public ReviewController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Display documents under review by the current logged in user
        /// </summary>
        /// <returns>A dashboard displaying all the documents for each reviewer role</returns>
        public ActionResult Dashboard()
        {
            var model = GetOpenWorkFlowsForCurrentLoggedInUser();
            var nhqc3sGlobalRoles = GetRepository<Nhqc3sGlobalRole>().Get().ToList();
            var viewModel = new ReviewViewModel(model, GetCurrentUser(), nhqc3sGlobalRoles).GetViewModel();

            return View(viewModel);
        }

        /// <summary>
        /// Get all open work flows for the current logged in user
        /// </summary>
        /// <returns>Open work flows for the current logged in user.</returns>
        private List<DgwmWorkflow> GetOpenWorkFlowsForCurrentLoggedInUser()
        {
            var returnValue = new List<DgwmWorkflow>();

            // TODO: Re-factor this into something more readable.
            var dgwmWorkflows = GetRepository<DgwmWorkflow>()
                .Get()

                // Filter all the closed ones out
                .Where(workflow => workflow.State != DgwmWorkflowState.Closed);

            foreach (var workFlow in dgwmWorkflows)
            {
                // We only care about the DgwmWorkflow object, but in order to check if the current user is included in a work-flow
                // we need to check each of the review lines.
                // Thus if any of the review lines contains the current user, return the DgwmWorkflow and break.
                foreach (var reviewLine in workFlow.ReviewerLines)
                {
                    if (reviewLine.Reviewer != null && reviewLine.Reviewer.Email == GetCurrentUser().Email)
                    {
                        returnValue.Add(workFlow);
                        break;
                    }
                }
            }

            return returnValue;
        }
    }
}
