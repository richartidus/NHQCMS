using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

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

        public ChangeProposalConverterController(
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

        [HttpGet]
        public PartialViewResult GetConverterPartialView(int id)
        {
            var viewModel = GetSingleDocumentConverterViewModel(id);
            return PartialView("_ChangeProposalConverterPartialView", viewModel);
        }

        /// <summary>
        /// Retrieves a <see cref="SingleDocumentConverterViewModel"/> view model for a change proposal.
        /// </summary>
        /// <param name="id">Id of the change proposal that the view model is constructed from.</param>
        /// <returns>Populated <see cref="SingleDocumentConverterViewModel"/>.</returns>
        private SingleDocumentConverterViewModel GetSingleDocumentConverterViewModel(int id)
        {
            var changeProposal = GetRepository<ChangeProposal>().Get(id);
            var viewModel = new SingleDocumentConverterViewModel()
            {
                SingleLinkChangeProposalId = id,
                ExistingMultiLinkNumbers = new SelectList(
                    GetRepository<MultiDocumentGroup>().Get()
                        .OrderByDescending(multiDocumentGroup => multiDocumentGroup.Number),
                    "Id",
                    "Number")
            };

            return viewModel;
        }
    }
}