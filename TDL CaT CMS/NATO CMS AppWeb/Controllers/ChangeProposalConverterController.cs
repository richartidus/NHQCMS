using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Domain.Services.DocConversionService;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Responsible for converting Single Link documents into Multi-link documents.
    /// </summary>
    public class ChangeProposalConverterController : CmsController
    {
        /// <summary>
        /// Pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Document conversion service for converting a single link document into a multi link document.
        /// </summary>
        private readonly DocumentConversionService _documentConversionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalConverterController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="membershipService">Membership service to use for working with ASP.NET users.</param>
        /// <param name="profileService">Membership service to use for working with ASP.NET profiles.</param>
        public ChangeProposalConverterController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService)
                : base(logger, unitOfWork, membershipService, profileService)
        {
            _unitOfWork = unitOfWork;
            _documentConversionService = new DocumentConversionService(unitOfWork);
        }

        /// <summary>
        /// Return the view for converting a single link document to a multi link.
        /// </summary>
        /// <param name="id">Id of the change proposal to convert to a multi link.</param>
        /// <returns>Partial view for converting a single link document to a multi link.</returns>
        [RequireGroupPermission(Permission.GroupsManage, "id", GroupIdSource.ChangeProposalId)]
        [HttpGet]
        public PartialViewResult GetConverterPartialView(int id)
        {
            var viewModel = GetSingleDocumentConverterViewModel(id);
            return PartialView("_ChangeProposalConverterPartialView", viewModel);
        }

        /// <summary>
        /// Convert the Single Document into a multi-document.
        /// </summary>
        /// <param name="viewModel">Data from the view.</param>
        /// <returns>To the multi document details page.</returns>
        [ValidateAntiForgeryToken]
        [RequireGroupPermission(Permission.GroupsManage, "SingleLinkChangeProposalId", GroupIdSource.ChangeProposalId)]
        [HttpPost]
        public ActionResult Convert(SingleDocumentConverterViewModel viewModel)
        {
            // The Id of the Multi Document (the document details page that the user will be returned to).
            var returnValue = RedirectToAction("Document", "Documents", new { id = viewModel.SingleLinkChangeProposalId});

            // Get the single document from the data provided in the view model.
            var singleDocument = GetRepository<ChangeProposal>()
                .Get(viewModel.SingleLinkChangeProposalId);

            if (viewModel.ExistingMultiLinks.Value == ChangeProposalExistingMultiLink.New)
            {
                _documentConversionService.ConvertSingleChangeProposalToNewMultiGroup(singleDocument);
            }
            else
            {
                var multiGroup = GetRepository<MultiDocumentGroup>()
                    .Get(viewModel.ExistingMultilinkId.Value);
                _documentConversionService.ConvertSingleChangeProposalToExistingMultiGroup(singleDocument, multiGroup);
            }

            return returnValue;
        }

        /// <summary>
        /// Retrieves a <see cref="SingleDocumentConverterViewModel"/> view model for a change proposal.
        /// </summary>
        /// <param name="id">Id of the change proposal that the view model is constructed from.</param>
        /// <returns>Populated <see cref="SingleDocumentConverterViewModel"/>.</returns>
        private SingleDocumentConverterViewModel GetSingleDocumentConverterViewModel(int id)
        {
            var changeProposal = GetRepository<ChangeProposal>().Get(id);
            var group = changeProposal.GetLatestRevision().Meeting.Group;
            var viewModel = new SingleDocumentConverterViewModel()
            {
                SingleLinkChangeProposalId = id,
                ExistingMultiLinkNumbers = new SelectList(
                    GetRepository<MultiDocumentGroup>().Get()
                        .OrderByDescending(multiDocumentGroup => multiDocumentGroup.Number)
                        .Where(multiDocumentGroup => multiDocumentGroup.Group.Id == group.Id),
                    "Id",
                    "Number")
            };

            return viewModel;
        }
    }
}