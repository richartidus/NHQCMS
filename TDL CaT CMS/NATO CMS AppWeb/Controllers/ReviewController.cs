using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using System.Web.Mvc;
using System.Linq;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Controllers
{
    public class ReviewController : CmsController
    {
        public ReviewController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

        public ActionResult Dashboard()
        {
            var dgwmWorkflows = GetRepository<DgwmWorkflow>().Get();

            var model = new List<DgwmWorkflow>();

            foreach (var workFlow in dgwmWorkflows)
            {
                foreach (var line in workFlow.ReviewerLines)
                {
                    if (line.Reviewer != null)
                    {
                        if (line.Reviewer.Email == GetCurrentUser().CmsUser.Email)
                            model.Add(workFlow);
                        break;
                    }
                }
            }

            return View(model);
        }
	}
}