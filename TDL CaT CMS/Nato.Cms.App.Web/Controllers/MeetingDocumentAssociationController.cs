using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.MeetingDocumentAssociation;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.App.Web.Models.NewDocument.NewNumberJsonRequests;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.App.Web.ViewConfigurationFactories;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for the association of <see cref="Document"/> entities that have not been assigned
    /// to previous <see cref="Meeting"/>s.
    /// </summary>
    public class MeetingDocumentAssociationController : DocumentGenerationController
    {
        /// <summary>
        /// Permission checker for checking permissions.
        /// </summary>
        private IPermissionChecker _permissionChecker;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDocumentAssociationController"/> class.
        /// </summary>
        /// <param name="unitOfWork">UnitOfWork to use for accessing database data.</param>
        /// <param name="logger">Logger to write event messages to.</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        /// <param name="groupLogoService">Service to use when working with group logos.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public MeetingDocumentAssociationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IImsHeaderLogoFileService imsHeaderLogoService,
            IGroupLogoService groupLogoService,
            IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork, imsHeaderLogoService, groupLogoService, documentRevisionService)
        {
            _permissionChecker = new PermissionChecker(GetRepository<GlobalPermission>(), GetRepository<AccountPermission>());
        }

        /// <summary>
        /// Returns the index page for associating a <see cref="Document"/> to a previous <see cref="Meeting"/>.
        /// </summary>
        /// <returns>Index page for associating a <see cref="Document"/> to a previous <see cref="Meeting"/>.</returns>
        [HttpGet]
        public new ActionResult Index()
        {
            var currentUser = GetCurrentUser();
            var activeGroups = currentUser.GetActiveGroups()
                .Where(group => _permissionChecker.HasPermission(
                    group.Accounts.FirstOrDefault(account => account.User.Id == currentUser.Id),
                    Permission.DocumentsUploadLegacyDocuments))
                .OrderBy(group => group.Name);

            var releasabilityMembersViewModel = _releasabilityMembersHelper.PopulateCommunityNations(
                new ReleasabilityMembersViewModel(),
                    GetRepository<Community>().GetNatoCommunity(),
                    GetCurrentUser().Nationality);

            var model = new DocumentGenerationIndexViewModel(activeGroups, releasabilityMembersViewModel);

            return View("Index", model);
        }

        /// <summary>
        /// Document types supported by the group matching the supplied id.
        /// </summary>
        /// <param name="id">Database ID of the group to get document types for.</param>
        /// <returns>JSON of supported document types for a group and user.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsUploadLegacyDocuments, "id", ResolverIdSource.GroupId)]
        [HttpGet]
        public JsonResult GetSupportedDocumentAssociationTypesForGroup(int id)
        {
            var supportedTypes = GetDocumentTypesSupportedByGroup()
                .Select(type => new { typeName = type.Name, id = type.Id });

            return Json(supportedTypes);
        }

        /// <summary>
        /// Retrieve the partial view for associating a <see cref="DocumentType"/> to a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="request">The request for associating a <see cref="DocumentType"/>.</param>
        /// <returns>Partial view for associating a <see cref="DocumentType"/> to a <see cref="Meeting"/>.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsUploadLegacyDocuments, "GroupId", ResolverIdSource.GroupId)]
        [HttpGet]
        public ActionResult AssociateDocumentPartial(NewDocumentPartialViewRequest request)
        {
            var documentType = GetRepository<DocumentType>().Get(request.DocumentTypeId);
            var group = GetRepository<Group>().Get(request.GroupId);

            var partialViewFactory = new MeetingDocumentAssociationPartialViewFactory(UnitOfWork, GetCurrentUser());
            var viewConfiguration = partialViewFactory.GetPartialViewForDocumentType(documentType, group);

            return PartialView(viewConfiguration.ViewName, viewConfiguration.Model);
        }

        /// <summary>
        /// Retrieve the <see cref="Paper"/> number, using the values provided.
        /// </summary>
        /// <param name="newNumberRequest">The request for the new <see cref="Paper"/> number.</param>
        /// <returns>Json result with the success of the request.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.DocumentsUploadLegacyDocuments, "MeetingId", ResolverIdSource.MeetingId)]
        [RequireMeetingInState("MeetingId", MeetingStatus.Closed)]
        public JsonResult GetPaperNumber(NewPaperNumberJsonRequest newNumberRequest)
        {
            var paperType = GetRepository<PaperDocumentType>().Get(newNumberRequest.PaperDocumentTypeId);
            var meeting = GetRepository<Meeting>().Get(newNumberRequest.MeetingId);

            var paperNumberGenerator = new PaperNumberGenerator(UnitOfWork)
                .SetPaperType(paperType)
                .SetOriginator(GetCurrentUser().GetParticipatingEntity()) // Current User's Participating entity.
                .SetMeeting(meeting);

            var json = new JsonContainer()
            {
                Success = true,
                Values = paperNumberGenerator.GetNumber()
            };

            return Json(json, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Processes a request for associating a Information Paper.
        /// </summary>
        /// <param name="viewModel">View model for requesting the association of a Information Paper.</param>
        /// <returns>View containing the success of the operation.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.DocumentsUploadLegacyDocuments, "MeetingId", ResolverIdSource.MeetingId)]
        [RequireMeetingInState("MeetingId", MeetingStatus.Closed)]
        public ActionResult NewPaper(PaperMeetingAssociationViewModel viewModel)
        {
            throw new NotImplementedException();
        }
    }
}