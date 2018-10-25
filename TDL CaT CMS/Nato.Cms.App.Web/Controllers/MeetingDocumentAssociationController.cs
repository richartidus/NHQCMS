using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.MeetingDocumentAssociation;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.App.Web.Models.NewDocument.NewNumberJsonRequests;
using Nato.Cms.App.Web.ViewConfigurationFactories;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.MeetingDocumentAssociation;
using Nato.Cms.Domain.Services.DocumentService.MeetingDocumentAssociation.Models;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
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
        /// Service for interaction with <see cref="DocumentOwner"/>.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _documentOwnerService;

        /// <summary>
        /// Permission checker for checking permissions.
        /// </summary>
        private IPermissionChecker _permissionChecker;

        /// <summary>
        /// Service for interaction with <see cref="Document"/> entities.
        /// </summary>
        private DocumentsService _documentService;

        /// <summary>
        /// Service for interaction with document revisions.
        /// </summary>
        private IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDocumentAssociationController"/> class.
        /// </summary>
        /// <param name="unitOfWork">UnitOfWork to use for accessing database data.</param>
        /// <param name="logger">Logger to write event messages to.</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        /// <param name="groupLogoService">Service to use when working with group logos.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="documentOwnerService">DocumentOwnerService to provide access to <see cref="DocumentOwner"/></param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="imsDocumentViewConfigurationService">Service for interaction with <see cref="ImsDocumentViewConfiguration"/> entities.</param>
        public MeetingDocumentAssociationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IImsHeaderLogoFileService imsHeaderLogoService,
            IGroupLogoService groupLogoService,
            IDocumentRevisionService documentRevisionService,
            IReleasabilityService releasabilityService,
            DocumentOwnerService<DocumentOwner> documentOwnerService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder,
            IImsDocumentViewConfigurationService imsDocumentViewConfigurationService)
            : base(logger, unitOfWork, imsHeaderLogoService, groupLogoService, documentRevisionService, releasabilityService, releasabilityEditorModelBuilder, classificationEditorModelBuilder, imsDocumentViewConfigurationService)
        {
            _permissionChecker = new PermissionChecker(GetRepository<GlobalPermission>(), GetRepository<AccountPermission>());
            _documentService = new DocumentsService(unitOfWork, logger, imsHeaderLogoService, groupLogoService, documentRevisionService, releasabilityService, imsDocumentViewConfigurationService);
            _documentRevisionService = documentRevisionService;
            _documentOwnerService = documentOwnerService;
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

            var model = new DocumentGenerationIndexViewModel(activeGroups);

            return View("Index", model);
        }

        /// <summary>
        /// Document types supported by the group matching the supplied id.
        /// </summary>
        /// <param name="id">Database ID of the group to get document types for.</param>
        /// <returns>JSON of supported document types for a group and user.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsUploadLegacyDocuments, "id", ResolverIdSource.GroupId)]
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public JsonResult GetSupportedDocumentAssociationTypesForGroup(int id)
        {
            var groupAccount = GetCurrentUser().Accounts.Single(account => account.Group.Id == id);

            var supportedTypes = GetDocumentTypesSupportedByGroup(groupAccount)
                .Where(type => type.RequiresMeeting)
                .Select(type => new { typeName = type.Name, id = type.Id });

            return Json(supportedTypes);
        }

        /// <summary>
        /// Retrieve the partial view for associating a <see cref="DocumentType"/> to a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="request">The request for associating a <see cref="DocumentType"/>.</param>
        /// <returns>Partial view for associating a <see cref="DocumentType"/> to a <see cref="Meeting"/>.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsUploadLegacyDocuments, "GroupId", ResolverIdSource.GroupId)]
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult AssociateDocumentPartial(NewDocumentPartialViewRequest request)
        {
            var documentType = GetRepository<DocumentType>().Get(request.DocumentTypeId);
            var group = GetRepository<Group>().Get(request.GroupId);

            var partialViewFactory = new MeetingDocumentAssociationPartialViewFactory(
                UnitOfWork,
                GetCurrentUser(),
                _documentOwnerService,
                ReleasabilityEditorModelBuilder,
                ClassificationEditorModelBuilder);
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
        [ValidateAjaxAntiForgeryToken]
        public JsonResult GetPaperNumber(NewPaperNumberJsonRequest newNumberRequest)
        {
            var paperType = GetRepository<PaperDocumentType>().Get(newNumberRequest.PaperDocumentTypeId);
            var meeting = GetRepository<Meeting>().Get(newNumberRequest.MeetingId);
            var documentOwner = _documentOwnerService.Get(newNumberRequest.DocumentOwnerId);

            var paperNumberGenerator = new PaperNumberGenerator(UnitOfWork)
                .SetPaperType(paperType)
                .SetOriginator(documentOwner)
                .SetMeeting(meeting);

            var json = new JsonContainer()
            {
                Success = true,
                Values = newNumberRequest.GetFullNumber
                    ? paperNumberGenerator.GetNumber()
                    : paperNumberGenerator.GetBaseNumber()
            };

            return Json(json, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Retrieve the <see cref="ChangeProposal"/> number, using the values provided.
        /// </summary>
        /// <param name="newNumberRequest">The request for the new <see cref="ChangeProposal"/> number.</param>
        /// <returns>Json result with the success of the request.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.DocumentsUploadLegacyDocuments, "MeetingId", ResolverIdSource.MeetingId)]
        [RequireMeetingInState("MeetingId", MeetingStatus.Closed)]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult GetChangeProposalNumber(NewCpDocumentAssociationJsonRequest newNumberRequest)
        {
            var configurationItem = GetRepository<ConfigurationItem>().Get(newNumberRequest.ConfigurationItemId);
            var meeting = GetRepository<Meeting>().Get(newNumberRequest.MeetingId);
            var documentOwner = _documentOwnerService.Get(newNumberRequest.DocumentOwnerId);

            var existingMultiDocumentGroup = default(MultiDocumentGroup);
            if (newNumberRequest.MultiLinkId != null)
            {
                existingMultiDocumentGroup = GetRepository<MultiDocumentGroup>().Get((int)newNumberRequest.MultiLinkId);
            }

            var changeProposalGenerator = new ChangeProposalNumberGenerator(UnitOfWork)
                .SetChangeProposalType(newNumberRequest.Type)
                .SetConfigurationItem(configurationItem)
                .SetMeeting(meeting)
                .SetOriginator(documentOwner)
                .SetMultiDocumentGroup(existingMultiDocumentGroup);

            var documentNumber = newNumberRequest.GetFullNumber
                    ? changeProposalGenerator.GetNumber()
                    : changeProposalGenerator.GetTemplatedNumber();

            var result = new JsonContainer()
            {
                Success = true,
                Values = $"{documentNumber}-R0"
            };

            return Json(result);
        }

        /// <summary>
        /// Processes a request for associating a Information Paper.
        /// </summary>
        /// <param name="viewModel">View model for requesting the association of a Information Paper.</param>
        /// <returns>View containing the success of the operation.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.DocumentsUploadLegacyDocuments, "AssociationDetails.MeetingId", ResolverIdSource.MeetingId)]
        [RequireMeetingInState("AssociationDetails.MeetingId", MeetingStatus.Closed)]
        [RequireInGroup("GroupId", ResolverIdSource.GroupId)]
        [ValidateAntiForgeryToken]
        public ActionResult AssociatePaper(PaperMeetingAssociationViewModel viewModel)
        {
            var result = default(ActionResult);
            result = AssociateDocumentPartial(new NewDocumentPartialViewRequest()
            {
                DocumentTypeId = viewModel.PaperDocumentTypeId,
                GroupId = viewModel.GroupId
            });
            Response.StatusCode = 400;

            if (ModelState.IsValid)
            {
                var service = new MeetingDocumentAssociationService(UnitOfWork, _documentService, _documentRevisionService, GetSharePointContext());
                var releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                    viewModel.Releasability.ReleasabilityId,
                    viewModel.Releasability.OriginatorsChoiceMembers);
                var documentOwner = _documentOwnerService.Get(viewModel.DocumentOwnerId);

                var paperModel = new PaperDocumentAssociationModelBuilder(UnitOfWork)
                    .WithClassificationId(viewModel.Classification.ClassificationId.Value)
                    .WithReleasability(releasability)
                    .WithAuthor(GetCurrentUser())
                    .WithDocumentOwner(documentOwner)
                    .WithMeetingId(viewModel.AssociationDetails.MeetingId.Value)
                    .WithTitle(viewModel.Title)
                    .WithFile(viewModel.UploadedFile)
                    .WithPaperDocumentTypeId(viewModel.PaperDocumentTypeId)
                    .WithAutoGenerateNumber(viewModel.AssociationDetails.AutoGenerateSequenceNumber)
                    .WithSequenceNumber(viewModel.AssociationDetails.SelectedSequenceNumber)
                    .Build();

                try
                {
                    var paper = service.AssociatePaperDocument(paperModel);
                    result = PartialView("_RedirectToDocumentPartial", paper.Id);
                    Response.StatusCode = 200;
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
                catch (InvalidFileTypeException)
                {
                    AddErrorToModelState<PaperMeetingAssociationViewModel>(
                        model => model.UploadedFile,
                        "Uploaded file is in an invalid format.");
                }
            }

            return result;
        }

        /// <summary>
        /// Processes a request for associating a Information Paper.
        /// </summary>
        /// <param name="viewModel">View model for requesting the association of a Information Paper.</param>
        /// <returns>View containing the success of the operation.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.DocumentsUploadLegacyDocuments, "AssociationDetails.MeetingId", ResolverIdSource.MeetingId)]
        [RequireMeetingInState("AssociationDetails.MeetingId", MeetingStatus.Closed)]
        [RequireInGroup("ConfigurationItemId", ResolverIdSource.ConfigurationItemId)]
        [ValidateAntiForgeryToken]
        public ActionResult AssociateChangeProposal(ChangeProposalMeetingAssociationViewModel viewModel)
        {
            var result = default(ActionResult);
            result = AssociateDocumentPartial(new NewDocumentPartialViewRequest()
            {
                DocumentTypeId = GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType().Id,
                GroupId = viewModel.GroupId
            });
            Response.StatusCode = 400;

            if (ModelState.IsValid)
            {
                var service = new MeetingDocumentAssociationService(UnitOfWork, _documentService, _documentRevisionService, GetSharePointContext());
                var releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                    viewModel.Releasability.ReleasabilityId,
                    viewModel.Releasability.OriginatorsChoiceMembers);
                var documentOwner = _documentOwnerService.Get(viewModel.DocumentOwnerId);

                var changeProposalModel = new ChangeProposalDocumentAssociationModelBuilder(UnitOfWork)
                    .WithClassificationId(viewModel.Classification.ClassificationId.Value)
                    .WithReleasability(releasability)
                    .WithMeetingId(viewModel.AssociationDetails.MeetingId.Value)
                    .WithAuthor(GetCurrentUser())
                    .WithDocumentOwner(documentOwner)
                    .WithTitle(viewModel.Title)
                    .WithConfigurationItemId(viewModel.ConfigurationItemId)
                    .WithCoordinatedImplementation(viewModel.Cir)
                    .WithNed(viewModel.Ned)
                    .WithFile(viewModel.UploadedFile)
                    .WithMultiLinkId(viewModel.ExistingMultilinkId)
                    .WithChangeProposalType(viewModel.Type.Value)
                    .WithTargetEditionId(viewModel.ConfigurationItemEditionId)
                    .WithAutoGenerateNumber(viewModel.AssociationDetails.AutoGenerateSequenceNumber)
                    .WithSequenceNumber(viewModel.AssociationDetails.SelectedSequenceNumber)
                    .Build();

                try
                {
                    var changeProposalId = service.AssociateChangeProposalDocument(changeProposalModel).Id;
                    result = PartialView("_RedirectToDocumentPartial", changeProposalId);
                    Response.StatusCode = 200;
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
                catch (InvalidFileTypeException)
                {
                    AddErrorToModelState<PaperMeetingAssociationViewModel>(
                        model => model.UploadedFile,
                        "Uploaded file is in an invalid format.");
                }
            }

            return result;
        }
    }
}