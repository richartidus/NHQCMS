using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Responsible for converting Single Link documents into Multi-link documents.
    /// </summary>
    public class ChangeProposalConverterController : CmsController
    {
        private readonly ILogger _logger;
        private readonly UnitOfWork _unitOfWork;
        private readonly IMembershipService _membershipService;
        private readonly IProfileService _profileService;

        protected ChangeProposalConverterController(
            ILogger logger, 
            UnitOfWork unitOfWork, 
            IMembershipService membershipService, 
            IProfileService profileService) 
                : base(logger, unitOfWork, membershipService, profileService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _membershipService = membershipService;
            _profileService = profileService;
        }

        public PartialViewResult GetConverterPartialView()
        {
            var viewModel = new SingleDocumentConverterViewModel();
            return View("_ChangeProposalConverterPartialView", viewModel);
        }
    }
}