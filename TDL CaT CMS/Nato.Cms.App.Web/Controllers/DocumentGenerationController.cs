using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.DocumentGeneration;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.App.Web.Models.NewDocument.Builder;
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
using Nato.Cms.Domain.Services.DocumentService.Models;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint.Exceptions;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller with actions to generate new documents.
    /// </summary>
    public class DocumentGenerationController : CmsController
    {
        /// <summary>
        /// Helper to use when resolving <see cref="Releasability"/>'s and originators choice.
        /// </summary>
        protected readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// Service to use when working with documents.
        /// </summary>
        private readonly DocumentsService _documentsService;

        /// <summary>
        /// Service to use when working with <see cref="Group"/>s.
        /// </summary>
        private readonly GroupService _groupService;

        /// <summary>
        /// Service for accessing IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoService;

        /// <summary>
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocumentViewConfiguration"/> entities.
        /// </summary>
        private readonly IImsDocumentViewConfigurationService _imsDocumentViewConfigurationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentGenerationController"/> class.
        /// </summary>
        /// <param name="unitOfWork">UnitOfWork to use for accessing database data.</param>
        /// <param name="logger">Logger to write event messages to.</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        /// <param name="groupLogoService">Service to use when working with group logos.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="imsDocumentViewConfigurationService">Service for interaction with <see cref="ImsDocumentViewConfiguration"/> entities.</param>
        public DocumentGenerationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IImsHeaderLogoFileService imsHeaderLogoService,
            IGroupLogoService groupLogoService,
            IDocumentRevisionService documentRevisionService,
            IReleasabilityService releasabilityService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder,
            IImsDocumentViewConfigurationService imsDocumentViewConfigurationService)
            : base(logger, unitOfWork)
        {
            _imsHeaderLogoService = imsHeaderLogoService;
            _documentsService = new DocumentsService(
                unitOfWork,
                logger,
                _imsHeaderLogoService,
                groupLogoService,
                documentRevisionService,
                releasabilityService,
                imsDocumentViewConfigurationService);
            _groupService = new GroupService(unitOfWork);
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
            ReleasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder));
            ClassificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder));
            _releasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService), "Cannot be null.");
            _imsDocumentViewConfigurationService = imsDocumentViewConfigurationService
                ?? throw new ArgumentNullException(nameof(imsDocumentViewConfigurationService), "Cannot be null.");
        }

        /// <summary>
        /// Gets the builder for <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        protected ReleasabilityEditorModelBuilder ReleasabilityEditorModelBuilder { get; }

        /// <summary>
        /// Gets the builder for <see cref="ClassificationEditorModel"/>.
        /// </summary>
        protected ClassificationEditorModelBuilder ClassificationEditorModelBuilder { get; }

        /// <summary>
        /// Index for document generation, gets user to select the group they wish to generate a document for.
        /// </summary>
        /// <returns>View to generate a document.</returns>
        public ActionResult Index()
        {
            var currentUser = GetCurrentUser();
            var activeGroups = currentUser.GetActiveGroups().OrderBy(group => group.Name);

            var natoDocumentTypes = new List<DocumentType>();

            if (CurrentUserNatoHqStaff())
            {
                natoDocumentTypes.AddRange(GetImsDocumentTypes());
            }

            var model = new IndexViewModel(activeGroups, natoDocumentTypes, CurrentUserNatoHqStaff());

            return View("Index", model);
        }

        /// <summary>
        /// Document types supported by the group matching the supplied id.
        /// </summary>
        /// <param name="id">Database ID of the group to get document types for.</param>
        /// <returns>JSON of supported document types for a group and user.</returns>
        [RequireInGroup("id")]
        public JsonResult GetSupportedDocumentTypesForGroup(int id)
        {
            var supportedTypes = new List<DocumentType>();
            var groupAccount = GetCurrentUser().Accounts.Single(account => account.Group.Id == id);

            supportedTypes.AddRange(GetDocumentTypesSupportedByGroup(groupAccount));

            var supportedTypesPropertiesToReturn = supportedTypes
                .Select(type => new { typeName = type.Name, id = type.Id });

            return Json(supportedTypesPropertiesToReturn);
        }

        /// <summary>
        /// Handles a request to create a new working paper document.
        /// </summary>
        /// <param name="model">Data to use to create the document.</param>
        /// <returns>FileStream containing the generated document or a view on error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewWorkingPaper(NewCapabilityTeamDocumentViewModel model)
        {
            var targetGroup = GetRepository<Group>().Get(model.GroupId);
            RequireCurrentUserHasGroupPermission(targetGroup, Permission.DocumentsCreateDraftDocuments);

            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUser = GetCurrentUser();
                    var group = GetRepository<Group>().Get(model.GroupId);
                    var currentMeeting = group.CurrentMeeting;

                    var workingPaperModel = new DocumentModel
                    {
                        Classification = GetRepository<Classification>().Get(model.Classification.ClassificationId.Value),
                        Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                        model.Releasability.ReleasabilityId, model.Releasability.OriginatorsChoiceMembers),
                        Author = currentUser,
                        Meeting = currentMeeting,
                        Title = model.Title,
                        TemplateType = model.TemplateType
                    };

                    var newDocumentId = default(int);
                    if (model.CreateTemplate)
                    {
                        newDocumentId = _documentsService.GenerateNewWorkingPaper(
                            workingPaperModel,
                            GetSharePointContext());
                    }
                    else
                    {
                        newDocumentId = _documentsService.CreateNewWorkingPaper(workingPaperModel);
                    }

                    result = PartialView("_RedirectToDocumentPartial", newDocumentId);
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                    Response.StatusCode = 400;
                    result =
                    GetNewDocumentPartial(
                        new NewDocumentPartialViewRequest()
                        {
                            DocumentTypeId = GetRepository<PaperDocumentType>().GetWorkingPaperType().Id,
                            GroupId = model.GroupId
                        });
                }
            }
            else
            {
                result =
                    GetNewDocumentPartial(
                        new NewDocumentPartialViewRequest()
                        {
                            DocumentTypeId = GetRepository<PaperDocumentType>().GetWorkingPaperType().Id,
                            GroupId = model.GroupId
                        });
            }

            return result;
        }

        /// <summary>
        /// Generates a document number for a new Change Proposal.
        /// </summary>
        /// <param name="request">The details of the new Change Proposal being generated.</param>
        /// <returns>JSON containing the number for a new Change Proposal.</returns>
        [RequireInGroupWithPermission(
            Permission.ChangeProposalCreate,
            "ConfigurationItemId",
            ResolverIdSource.ConfigurationItemId)]
        public JsonResult GetNewChangeProposalNumber(NewChangeProposalJsonDocumentNumberRequest request)
        {
            var result = new JsonContainer();

            var currentUser = GetCurrentUser();
            var configurationItem = GetRepository<ConfigurationItem>().Get(request.ConfigurationItemId);
            var currentMeeting = configurationItem.Group.CurrentMeeting;

            var existingMultiDocumentGroup = default(MultiDocumentGroup);
            if (request.MultiLinkId != null)
            {
                existingMultiDocumentGroup = GetRepository<MultiDocumentGroup>().Get((int)request.MultiLinkId);
            }

            var documentNumberGenerator = new ChangeProposalNumberGenerator(UnitOfWork)
                .SetChangeProposalType(request.Type)
                .SetConfigurationItem(configurationItem)
                .SetMeeting(currentMeeting)
                .SetOriginator(currentUser.GetDocumentOwner(configurationItem.Group))
                .SetMultiDocumentGroup(existingMultiDocumentGroup);

            var newCpNumber = documentNumberGenerator.GetNumber();

            newCpNumber = string.Format("{0}-R0", newCpNumber);
            result.Success = true;
            result.Values = newCpNumber;

            return Json(result);
        }

        /// <summary>
        /// Processes a request to generate a new Information Paper.
        /// </summary>
        /// <param name="model">Details to use when generating the new paper.</param>
        /// <returns>Redirect to generated document on success. Form with errors on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewInformationPaper(NewCapabilityTeamDocumentViewModel model)
        {
            var targetGroup = GetRepository<Group>().Get(model.GroupId);
            RequireCurrentUserHasGroupPermission(targetGroup, Permission.DocumentsCreateDraftDocuments);

            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUser = GetCurrentUser();
                    var group = GetRepository<Group>().Get(model.GroupId);
                    var currentMeeting = group.CurrentMeeting;

                    var informationPaperModel = new DocumentModel
                    {
                        Classification = GetRepository<Classification>().Get(model.Classification.ClassificationId.Value),
                        Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                            model.Releasability.ReleasabilityId, model.Releasability.OriginatorsChoiceMembers),
                        Author = currentUser,
                        Meeting = currentMeeting,
                        Title = model.Title,
                        TemplateType = model.TemplateType
                    };

                    var newDocumentId = default(int);
                    if (model.CreateTemplate)
                    {
                        newDocumentId = _documentsService.GenerateNewInformationPaper(
                            informationPaperModel,
                            GetSharePointContext());
                    }
                    else
                    {
                        newDocumentId = _documentsService.CreateNewInformationPaper(informationPaperModel);
                    }

                    result = PartialView("_RedirectToDocumentPartial", newDocumentId);
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                    Response.StatusCode = 400;
                    result =
                    GetNewDocumentPartial(
                        new NewDocumentPartialViewRequest()
                        {
                            DocumentTypeId = GetRepository<PaperDocumentType>().GetInformationPaperType().Id,
                            GroupId = model.GroupId
                        });
                }
            }
            else
            {
                result =
                    GetNewDocumentPartial(
                        new NewDocumentPartialViewRequest()
                        {
                            DocumentTypeId = GetRepository<PaperDocumentType>().GetInformationPaperType().Id,
                            GroupId = model.GroupId
                        });
            }

            return result;
        }

        /// <summary>
        /// Processes a request for creating a new General Document.
        /// </summary>
        /// <param name="viewModel">View model containing document details.</param>
        /// <returns>Success of operation to create a new General Document.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.DocumentsCreateDraftDocuments, "groupId")]
        public ActionResult NewGeneralDocument(NewGeneralDocumentViewModel viewModel)
        {
            var result = default(ActionResult);
            result = GetNewDocumentPartial(
                new NewDocumentPartialViewRequest
                {
                    DocumentTypeId = GetRepository<GeneralDocumentType>().GetGeneralDocumentType().Id,
                    GroupId = viewModel.GroupId
                });
            Response.StatusCode = 400;
            viewModel.AddModelStateErrors(ModelState);

            if (ModelState.IsValid)
            {
                var generalDocumentModel = new NewGeneralDocumentModel
                {
                    Classification = GetRepository<Classification>().Get(viewModel.Classification.ClassificationId.Value),
                    Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                        viewModel.Releasability.ReleasabilityId, viewModel.Releasability.OriginatorsChoiceMembers),
                    Author = GetCurrentUser(),
                    Title = viewModel.Title,
                    TemplateType = viewModel.TemplateType,
                    DocumentDate = viewModel.DateOfDocument.Value,
                    Group = GetRepository<Group>().Get(viewModel.GroupId),
                    AutoGenerateDocumentNumber = viewModel.AutoGenerateDocumentNumber,
                    CustomDocumentNumber = viewModel.DocumentNumber
                };

                try
                {
                    var documentId = default(int);

                    if (viewModel.CreateTemplate)
                    {
                        documentId = _documentsService.GenerateNewGeneralDocument(generalDocumentModel, GetSharePointContext());
                    }
                    else
                    {
                        documentId = _documentsService.CreateNewGeneralDocument(generalDocumentModel);
                    }

                    result = PartialView("_RedirectToDocumentPartial", documentId);
                    Response.StatusCode = 200;
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return result;
        }

        /// <summary>
        /// Gets a view to create a new change proposal document.
        /// </summary>
        /// <param name="model">Details to use when generating the change proposal.</param>
        /// <returns>View containing a form to generate a new change proposal.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(
            Permission.ChangeProposalCreate,
            "ConfigurationItemId",
            ResolverIdSource.ConfigurationItemId)]
        [ValidateAntiForgeryToken]
        public ActionResult NewChangeProposal(NewChangeProposalViewModel model)
        {
            var targetConfigurationItem = GetRepository<ConfigurationItem>().Get(model.ConfigurationItemId);
            RequireCurrentUserHasGroupPermission(targetConfigurationItem.Group, Permission.ChangeProposalCreate);

            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                if (model.Type == null)
                {
                    throw new NullReferenceException("Type is required.");
                }

                try
                {
                    var currentUser = GetCurrentUser();
                    var configurationItem = GetRepository<ConfigurationItem>().Get(model.ConfigurationItemId);
                    var currentMeeting = configurationItem.Group.CurrentMeeting;
                    var existingMultiLink = default(MultiDocumentGroup);
                    if (model.ExistingMultilinkId != null)
                    {
                        existingMultiLink = GetRepository<MultiDocumentGroup>().Get((int)model.ExistingMultilinkId);
                    }

                    var changeProposalModel = new ChangeProposalModel
                    {
                        Classification = GetRepository<Classification>().Get(model.Classification.ClassificationId.Value),
                        Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                            model.Releasability.ReleasabilityId, model.Releasability.OriginatorsChoiceMembers),
                        Meeting = currentMeeting,
                        Author = currentUser,
                        Title = model.Title,
                        ConfigurationItem = configurationItem,
                        CoordinatedImplementation = model.Cir,
                        Ned = model.Ned,
                        NationalCode = model.NationalCode,
                        MultiDocumentGroup = existingMultiLink,
                        ChangeProposalType = model.Type.Value,
                        TargetEdition = GetRepository<ConfigurationItemEdition>().Get(model.ConfigurationItemEditionId)
                    };

                    var newDocumentId = default(int);
                    if (model.CreateTemplate)
                    {
                        newDocumentId =
                            _documentsService.GenerateNewChangeProposal(
                                changeProposalModel,
                                GetSharePointContext()).Id;
                    }
                    else
                    {
                        newDocumentId = _documentsService.GenerateChangeProposal(changeProposalModel).Id;
                    }

                    result = PartialView("_RedirectToDocumentPartial", newDocumentId);
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                    Response.StatusCode = 400;
                    result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest()
                    {
                        DocumentTypeId = GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType().Id,
                        GroupId = model.GroupId
                    });
                }
            }
            else
            {
                result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest()
                    {
                        DocumentTypeId = GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType().Id,
                        GroupId = model.GroupId
                    });
            }

            return result;
        }

        /// <summary>
        /// Creates a new AC322 Extension document with the supplied view model.
        /// </summary>
        /// <param name="model">Model to create the document with.</param>
        /// <returns>Document details view or create document view.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewAc322Extension(NewAc322ExtensionViewModel model)
        {
            var result = default(ActionResult);
            AdditionalImsValidationChecks(model);
            try
            {
                var document = GetRepository<Ac322Document>().Get(model.Ac322DocumentId);
                if (ModelState.IsValid)
                {
                    var details = CreateNewExtendedDocumentDetailsFromModel(model, document);
                    var newExtension = default(Ac322Document);
                    if (model.CreateTemplate)
                    {
                        newExtension = _documentsService.GenerateNewAc322Extension(
                            details,
                            GetSharePointContext(),
                            GetCurrentUser());
                    }
                    else
                    {
                        newExtension = _documentsService.GenerateNewAc322Extension(details);
                    }

                    result = RedirectToAction("Document", "Documents", new { id = newExtension.Id });
                }
                else
                {
                    result = RedirectToAction("Extension", "Documents", new { id = model.Ac322DocumentId });
                }
            }
            catch (EntityNotFoundException ex)
            {
                Logger.Error(ex.Message);
                ViewData["ErrorTitle"] = "AC/322 Document not found";
                ViewData["ErrorMessage"] = "The requested AC/322 Document could not be found.";
                result = View("ErrorAlert");
            }
            catch (UnPublishedRevisionException ex)
            {
                Logger.Error(ex.Message);
                ViewData["ErrorTitle"] = "AC/322 Document Unpublished";
                ViewData["ErrorMessage"] = ex.Message;
                result = View("ErrorAlert");
            }
            catch (ModelInvalidException ex)
            {
                ModelState.AddModelErrors(ex.ModelErrors);
                Response.StatusCode = 400;
            }

            return result;
        }

        /// <summary>
        /// Creates a new AC322 document with the supplied view model.
        /// </summary>
        /// <param name="model">Details to use when generating the document.</param>
        /// <returns>Redirect to generated document details on success. Form with errors on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewAc322Document(NewAc322DocumentViewModel model)
        {
            var result = default(ActionResult);
            AdditionalImsValidationChecks(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var details = CreateNewAc322DocumentDetailsFromModel(model);

                    var newDocument = default(Ac322Document);
                    if (model.CreateTemplate)
                    {
                        newDocument = _documentsService.GenerateNewAc322Document(details, GetSharePointContext());
                    }
                    else
                    {
                        newDocument = _documentsService.GenerateNewAc322Document(details);
                    }

                    // create the document and create redirect action
                    result = PartialView("_RedirectToDocumentPartial", newDocument.Id);
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                    Response.StatusCode = 400;
                    result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest()
                    {
                        DocumentTypeId = GetRepository<ImsDocumentType>().GetAc322DocumentType().Id,
                        GroupId = model.SourceSubstructureId
                    });
                }
            }
            else
            {
                result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest()
                    {
                        DocumentTypeId = GetRepository<ImsDocumentType>().GetAc322DocumentType().Id,
                        GroupId = model.SourceSubstructureId
                    });
            }

            return result;
        }

        /// <summary>
        /// Creates a new IMSTAM document with the supplied view model.
        /// </summary>
        /// <param name="model">Details for the new IMSTAM document.</param>
        /// <returns>Redirect to generated document on success. Form with errors on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewImstamDocument(NewImsDocumentViewModel model)
        {
            var result = default(ActionResult);
            AdditionalImsValidationChecks(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var details = CreateNewImsDetailsFromModel<NewImsDetails>(model);

                    var newDocument = default(ImstamDocument);
                    if (model.CreateTemplate)
                    {
                        newDocument = _documentsService.GenerateNewImstamDocument(details, GetSharePointContext());
                    }
                    else
                    {
                        newDocument = _documentsService.GenerateNewImstamDocument(details);
                    }

                    // create the document and create redirect action
                    result = PartialView("_RedirectToDocumentPartial", newDocument.Id);
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                    Response.StatusCode = 400;
                    result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest()
                    {
                        DocumentTypeId = GetRepository<ImsDocumentType>().GetImstamDocumentType().Id,
                        GroupId = model.SourceSubstructureId
                    });
                }
            }
            else
            {
                result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest()
                    {
                        DocumentTypeId = GetRepository<ImsDocumentType>().GetImstamDocumentType().Id,
                        GroupId = model.SourceSubstructureId
                    });
            }

            return result;
        }

        /// <summary>
        /// Creates a new NHQC3S document with the supplied view model.
        /// </summary>
        /// <param name="model">Model to generate document with.</param>
        /// <returns>Result of action.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewNhqc3sDocument(NewNhqc3sDocumentViewModel model)
        {
            var result = default(ActionResult);
            AdditionalImsValidationChecks(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var details = CreateNewNhqc3sDetailsFromModel(model);

                    var newDocument = default(Nhqc3sDocument);
                    if (model.CreateTemplate)
                    {
                        newDocument = _documentsService.GenerateNewNhqc3sDocument(details, GetSharePointContext());
                    }
                    else
                    {
                        newDocument = _documentsService.GenerateNewNhqc3sDocument(details);
                    }

                    // create the document and create redirect action
                    result = PartialView("_RedirectToDocumentPartial", newDocument.Id);
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                    Response.StatusCode = 400;
                    result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest()
                    {
                        DocumentTypeId = GetRepository<ImsDocumentType>().GetNhqc3sDocumentType().Id,
                        GroupId = model.SourceSubstructureId
                    });
                }
            }
            else
            {
                result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest()
                    {
                        DocumentTypeId = GetRepository<ImsDocumentType>().GetNhqc3sDocumentType().Id,
                        GroupId = model.SourceSubstructureId
                    });
            }

            return result;
        }

        /// <summary>
        /// Creates a new IMS Supplementary document with the supplied view model.
        /// </summary>
        /// <param name="model">Model to create the document with.</param>
        /// <returns>Document details view or create document view.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImsSupplement(ImsSupplementViewModel model)
        {
            var result = default(ActionResult);
            var parent = default(ImsDocument);
            var supplementaryDocument = default(ImsDocument);

            try
            {
                parent = GetRepository<ImsDocument>().Get(model.ParentDocumentId);

                if (ModelState.IsValid)
                {
                    var details = CreateImsSupplementaryDocumentDetails(model, parent);

                    supplementaryDocument = default(ImsDocument);

                    if (model.CreateTemplate)
                    {
                        supplementaryDocument = _documentsService.GenerateNewExternalImsDocument(details, GetSharePointContext());
                    }
                    else
                    {
                        supplementaryDocument = _documentsService.GenerateNewExternalImsDocument(details);
                    }

                    result = RedirectToAction("Document", "Documents", new { id = supplementaryDocument.Id });
                }
                else
                {
                    result = RedirectToAction("ImsSupplement", "Documents", new { id = model.ParentDocumentId });
                }
            }
            catch (EntityNotFoundException ex)
            {
                Logger.Error(ex.Message);
                ViewData["ErrorTitle"] = $"{parent.Type.Name} Document not found";
                ViewData["ErrorMessage"] = $"The requested {parent.Type.Name} Document could not be found.";
                result = View("ErrorAlert");
            }
            catch (UnPublishedRevisionException ex)
            {
                Logger.Error(ex.Message);
                ViewData["ErrorTitle"] = $"{supplementaryDocument.Type.Name} Document Unpublished";
                ViewData["ErrorMessage"] = ex.Message;
                result = View("ErrorAlert");
            }
            catch (ModelInvalidException ex)
            {
                ModelState.AddModelErrors(ex.ModelErrors);
                Response.StatusCode = 400;
            }

            return result;
        }

        /// <summary>
        /// Gets a information about an existing Multi Document group.
        /// </summary>
        /// <param name="id">The database ID of the Multi Document group.</param>
        /// <returns>JSON container containing information about the Multi Document group.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.ChangeProposalCreate, "id", ResolverIdSource.ChangeProposalGroupId)]
        public JsonResult GetMultiDocumentGroupDetails(int id)
        {
            var multiDocumentGroup = GetRepository<MultiDocumentGroup>().Get(id);

            var latestTitle = multiDocumentGroup.LatestTitle;
            var existingConfigurationItems = multiDocumentGroup.ConfigurationItems
                .Select(configurationItem => configurationItem.Id);

            var jsonContainer = new JsonContainer
            {
                Success = true,
                Values = new { LatestTitle = latestTitle, ExistingConfigurationItems = existingConfigurationItems }
            };

            return Json(jsonContainer);
        }

        /// <summary>
        /// Gets a JSON object of configuration item editions for the passed configuration item.
        /// </summary>
        /// <param name="configurationItemId">The database ID of the configuration item the editions belong to.</param>
        /// <returns>JSON object with results stored in the Values parameter.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.ChangeProposalCreate,
            "configurationItemId",
            ResolverIdSource.ConfigurationItemId)]
        public JsonResult GetConfigurationItemEditions(int configurationItemId)
        {
            var jsonContainer = new JsonContainer
            {
                Success = true,
                Values = GetRepository<ConfigurationItemEdition>()
                    .Get(edition => edition.ConfigurationItem.Id == configurationItemId)
                    .Select(edition => new { edition.Id, edition.Name })
            };

            return Json(jsonContainer);
        }

        /// <summary>
        /// Gets the partial to use for a document generation.
        /// </summary>
        /// <param name="request">Details of the type of document to generate.</param>
        /// <returns>Partial view containing for to generate a document.</returns>
        [RequireInGroup("GroupId")]
        public ActionResult NewDocumentPartial(NewDocumentPartialViewRequest request)
        {
            var result = default(ActionResult);

            try
            {
                result = GetNewDocumentPartial(request);
            }
            catch (NoCurrentMeetingException)
            {
                var error = new ErrorAlertView
                {
                    Title = "No Current Meeting",
                    Message = "There is no active meeting for the selected group."
                };
                result = error.ErrorPartialViewResult;
            }

            return result;
        }

        /// <summary>
        /// Returns document number for an AC/322 Extension.
        /// </summary>
        /// <param name="request">Request data.</param>
        /// <returns>New number, derived from the data provided.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public JsonResult GetNewAc322ExtendedNumber(NewAc322ExtensionNumberJsonRequest request)
        {
            var result = new JsonContainer();
            try
            {
                var baseDocument = GetRepository<Ac322Document>().Get(request.RelatedDocumentId);
                var numberGenerator = new Ac322ExtensionNumberGenerator(UnitOfWork)
                {
                    BaseDocument = baseDocument,
                    DocumentType = request.Type
                };
                var newDocumentNumber = numberGenerator.GetNumber();
                result.Success = true;
                result.Values = newDocumentNumber;
            }
            catch (EntityNotFoundException ex)
            {
                Logger.Error(ex.Message);
                result.Success = false;
            }
            catch (UnPublishedRevisionException ex)
            {
                Logger.Error(ex.Message);
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return Json(result);
        }

        /// <summary>
        /// Returns document number for a new AC/322 document.
        /// </summary>
        /// <param name="request">Request data.</param>
        /// <returns>New number.</returns>
        public JsonResult GetNewAc322Number(NewAc322NumberJsonRequest request)
        {
            var result = new JsonContainer();

            var numberGenerator = new Ac322DocumentNumberGenerator(UnitOfWork)
            {
                Year = request.Year,
                DocumentType = request.Type,
                TargetSubStructure = GetRepository<Group>().Get(request.TargetSubStructureId),
                Caveat = GetRepository<Community>().Get(request.CaveatId)
            };

            var newDocumentNumber = numberGenerator.GetNumber();

            result.Success = true;
            result.Values = newDocumentNumber;

            return Json(result);
        }

        /// <summary>
        /// Returns document number for a new IMSTAM document.
        /// </summary>
        /// <param name="year">The year the document is for.</param>
        /// <returns>New number.</returns>
        public JsonResult GetNewImstamNumber(int year)
        {
            var result = new JsonContainer();

            var numberGenerator = new ImstamDocumentNumberGenerator(UnitOfWork) { Year = year };

            result.Success = true;
            result.Values = numberGenerator.GetNumber();

            return Json(result);
        }

        /// <summary>
        /// Returns document number for a new NHQC3S document.
        /// </summary>
        /// <param name="data">Request data.</param>
        /// <returns>New number.</returns>
        public JsonResult GetNewNhqc3sNumber(NewNhqc3sNumberJsonRequest data)
        {
            var result = new JsonContainer();

            var branch = GetRepository<Branch>().Get(data.BranchId);

            var numberGenerator = new Nhqc3sDocumentNumberGenerator(UnitOfWork)
            {
                Year = data.Year,
                Branch = branch
            };

            result.Success = true;
            result.Values = numberGenerator.GetNumber();

            return Json(result);
        }

        /// <summary>
        /// Retrieve a new General Document Number.
        /// </summary>
        /// <param name="request">The request containing details of the </param>
        /// <returns>New General Document Number.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.DocumentsCreateDraftDocuments, nameof(NewGeneralDocumentNumberJsonRequest.GroupId))]
        public ActionResult GetNewGeneralDocumentNumber(NewGeneralDocumentNumberJsonRequest request)
        {
            var group = GetRepository<Group>().Get(request.GroupId);

            var number = new GeneralDocumentNumberGenerator()
                .SetDocumentOwner(GetCurrentUser().GetDocumentOwner(group))
                .SetDate(request.DateOfDocument)
                .SetGroup(group)
                .GetNumber();

            var jsonContainer = new JsonContainer
            {
                Success = true,
                Values = number
            };

            return Json(jsonContainer);
        }

        /// <summary>
        /// Action used to generated either an IMSWM, IMSM or MCM document with the supplied view model.
        /// </summary>
        /// <param name="model">Details to generate the document using.</param>
        /// <returns>Redirect to created document on success. Form with errors on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewExternalImsDocument(NewExternalImsDocumentViewModel model)
        {
            var result = default(ActionResult);
            AdditionalImsValidationChecks(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var details = CreateNewExternalImsDocumentDetails(model);

                    var newDocument = default(ImsDocument);
                    if (model.CreateTemplate)
                    {
                        newDocument = _documentsService.GenerateNewExternalImsDocument(details, GetSharePointContext());
                    }
                    else
                    {
                        newDocument = _documentsService.GenerateNewExternalImsDocument(details);
                    }

                    // create the document and create redirect action
                    result = PartialView("_RedirectToDocumentPartial", newDocument.Id);
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                    Response.StatusCode = 400;
                    result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest()
                    {
                        DocumentTypeId = DetermineDocumentTypeIdFromEnum(model),
                        GroupId = model.SourceSubstructureId
                    });
                }
            }
            else
            {
                result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest()
                    {
                        DocumentTypeId = DetermineDocumentTypeIdFromEnum(model),
                        GroupId = model.SourceSubstructureId
                    });
            }

            return result;
        }

        /// <summary>
        /// Creates a new MCM document using the supplied details.
        /// </summary>
        /// <param name="model">Details to use when creating the new document.</param>
        /// <returns>Redirect to created document on success. Form with errors on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewMcmDocument(NewMcmDocumentViewModel model)
        {
            var result = GetNewDocumentPartial(new NewDocumentPartialViewRequest
            {
                DocumentTypeId = GetRepository<ImsDocumentType>().GetMcmDocumentType().Id,
                GroupId = model.GroupId
            });

            try
            {
                if (!ModelState.IsValid)
                {
                    throw new ModelStateException();
                }

                var builder = new NewMcmDocumentViewModelToDetailsModelBuilder(UnitOfWork, _releasabilityService, _releasabilityMembersHelper)
                    .SetCreatedBy(GetCurrentUser())
                    .SetViewModel(model)
                    .Build();

                var newDocument = default(ImsDocument);
                if (model.CreateTemplate)
                {
                    newDocument = _documentsService.GenerateNewMcmDocument(builder, GetSharePointContext());
                }
                else
                {
                    newDocument = _documentsService.GenerateNewMcmDocument(builder);
                }

                result = PartialView("_RedirectToDocumentPartial", newDocument.Id);
            }
            catch (ModelInvalidException ex)
            {
                ModelState.AddModelErrors(ex.ModelErrors);
                Response.StatusCode = 400;
            }
            catch (Exception exception)
            {
                HandleNewMcmDocumentException(exception);
            }

            return result;
        }

        /// <summary>
        /// Creates a new presentation document.
        /// </summary>
        /// <param name="model">Details to use when making the new presentation.</param>
        /// <returns>Redirect to details for new presentation on success, same form on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewPresentation(NewCapabilityTeamDocumentViewModel model)
        {
            var targetGroup = GetRepository<Group>().Get(model.GroupId);
            RequireCurrentUserHasGroupPermission(targetGroup, Permission.DocumentsCreateDraftDocuments);

            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUser = GetCurrentUser();
                    var group = GetRepository<Group>().Get(model.GroupId);
                    var currentMeeting = group.CurrentMeeting;

                    var presentationModel = new PresentationModel
                    {
                        Classification = GetRepository<Classification>().Get(model.Classification.ClassificationId.Value),
                        Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                            model.Releasability.ReleasabilityId, model.Releasability.OriginatorsChoiceMembers),
                        Author = currentUser,
                        Meeting = currentMeeting,
                        Title = model.Title
                    };

                    var newDocumentId = default(int);
                    if (model.CreateTemplate)
                    {
                        newDocumentId = _documentsService.GenerateNewPresentation(
                            presentationModel,
                            GetSharePointContext());
                    }
                    else
                    {
                        newDocumentId = _documentsService.CreateNewPresentation(presentationModel);
                    }

                    result = PartialView("_RedirectToDocumentPartial", newDocumentId);
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                    Response.StatusCode = 400;
                    result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest
                    {
                        DocumentTypeId = GetRepository<PaperDocumentType>().GetPresentationType().Id,
                        GroupId = model.GroupId
                    });
                }
            }
            else
            {
                result = GetNewDocumentPartial(
                    new NewDocumentPartialViewRequest
                    {
                        DocumentTypeId = GetRepository<PaperDocumentType>().GetPresentationType().Id,
                        GroupId = model.GroupId
                    });
            }

            return result;
        }

        /// <summary>
        /// Gets a list of child capability teams for a <see cref="Group"/>.
        /// </summary>
        /// <param name="id">Data store ID of the <see cref="Group"/> to get the children of.</param>
        /// <returns>JSON of child capability teams.</returns>
        [HttpGet]
        [RequireNatoUser]
        public JsonResult ChildCapabilityTeams(int id)
        {
            var parentGroup = _groupService.Get(id);
            var childCapabilityTeams = _groupService.GetChildCapabilityTeams(parentGroup);

            return Json(
                childCapabilityTeams
                    .Select(childGroup => new CapabilityTeamOptionViewModel(childGroup))
                    .OrderBy(childGroup => childGroup.Name),
                JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the document types supported by the supplied group.
        /// </summary>
        /// <returns>Document types that are supported by the passed group.</returns>
        protected IEnumerable<DocumentType> GetDocumentTypesSupportedByGroup(Account account)
        {
            var documentTypes = GetRepository<DocumentType>().UnderlyingDbSet().
                Where(documentType =>
                    documentType.IsDeprecated == false
                    && documentType.CanCreate
                    && documentType.GroupTypeSubmissibleTo == GroupType.CATLevel)
                .ToList() // ToList because PermissionChecker on following line cannot be converted to SQL.
                .Where(documentType => PermissionChecker.HasPermission(account, documentType.CreatePermission));

            // Limit to allow all document types for multinational organisations.
            if (GetCurrentUser().Status == Statuses.MultinationalOrganisation)
            {
                documentTypes = documentTypes.Where(documentType => documentType.AllowAllCreate);
            }

            return documentTypes.OrderBy(type => type.Name);
        }

        /// <summary>
        /// Handles exceptions thrown in <see cref="NewMcmDocument"/>.
        /// </summary>
        /// <param name="exceptionThrown">Exception that was thrown.</param>
        private void HandleNewMcmDocumentException(Exception exceptionThrown)
        {
            if (exceptionThrown is DocumentAlreadyExistsException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "The document number is already in use. " +
                    "Ensure that the combination of Sequence Number and Year is unique.");
            }

            // Don't handle ModelStateException. Errors are already added for ModelState by MVC.
            else if (!(exceptionThrown is ModelStateException))
            {
                // Unknown exception, log it and show generic error message.
                LogExceptionAndAddToModelStateError(exceptionThrown);
            }
        }

        /// <summary>
        /// Determines whether the current user is from NATO HQ Staff.
        /// </summary>
        /// <returns>True if current user is NATO HQ Staff. False otherwise.</returns>
        private bool CurrentUserNatoHqStaff()
        {
            return GetCurrentUser().GetUserOwner() is SupportStaff;
        }

        /// <summary>
        /// Gets the IMS document types from the database
        /// </summary>
        /// <returns>Enumerable of IMS document types.</returns>
        private IEnumerable<DocumentType> GetImsDocumentTypes()
        {
            var repository = GetRepository<ImsDocumentType>();
            return repository.Get(type => type.CanCreate && !type.Archived && !type.IsDeprecated);
        }

        /// <summary>
        /// Creates object with the details of the new AC/322 document that needs to be generated.
        /// </summary>
        /// <param name="model">View model to generate details from.</param>
        /// <returns>Details object to use when generating new AC/322 documents.</returns>
        private NewAc322Details CreateNewAc322DocumentDetailsFromModel(NewAc322DocumentViewModel model)
        {
            var details = CreateNewImsDetailsFromModel<NewAc322Details>(model);

            details.TargetSubstructure = GetRepository<Group>().Get(model.PanelId.Value);

            if (model.CapabilityTeamId.HasValue)
            {
                details.CapabilityTeam = GetRepository<Group>().Get(model.CapabilityTeamId.Value);
            }

            if (model.SubordinateGroupId.HasValue)
            {
                details.SubordinateGroup = GetRepository<Group>().Get(model.SubordinateGroupId.Value);
            }

            if (model.MultiRefs.SelectedValues != null)
            {
                foreach (var id in model.MultiRefs.SelectedValues)
                {
                    ((NewAc322Details)details).MultiRefs.Add(GetRepository<Group>().Get(id));
                }
            }

            details.SubType = model.SubType.Value;
            details.Community = GetRepository<Community>().Get(model.CommunityId.Value);
            details.TemplateType = model.TemplateType;
            details.Invited = model.Invited.Value;
            return details;
        }

        /// <summary>
        /// Creates a new IMS details object of the specified type using the supplied model. Most properties will be populated.
        /// </summary>
        /// <typeparam name="T">The type of new IMS document being created.</typeparam>
        /// <param name="model">Details to use when generating the new IMS document.</param>
        /// <returns>Details model for use when generating IMS documents.</returns>
        private T CreateNewImsDetailsFromModel<T>(NewImsDocumentViewModel model)
            where T : NewImsDetails, new()
        {
            var details = new T()
            {
                Year = model.Year,
                Classification = GetRepository<Classification>().Get(model.Classification.ClassificationId.Value),
                Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                        model.Releasability.ReleasabilityId, model.Releasability.OriginatorsChoiceMembers),
                Title = model.Title,
                ActionOfficers = GetRepository<User>().Get(user => model.ActionOfficers.SelectedValues.Contains(user.Id)).ToList(),
                EndOfCommentOrSilence = GetEndTimeForSilenceFromModel(model),
                ActionSheetRequired = model.ActionSheetRequired,
                FrenchTranslationRequired = model.FrenchTranslationRequired,
                Remarks = model.Remarks,
                ActionType = model.ActionType,
                Addressee = model.Addressee,
                DocumentCreator = GetCurrentUser(),
                ImsHeaderLogo =
                    GetRepository<ImsHeaderLogo>().Get().FirstOrDefault(logo => logo.Id == model.ImsHeaderLogoId)
            };
            return details;
        }

        /// <summary>
        /// Creates object with the details of the new AC/322 Extension Document that needs to be generated.
        /// </summary>
        /// <param name="model">View model to generate details from.</param>
        /// <param name="document">Ac322 Document to add document details to.</param>
        /// <returns>New object with the details of the new AC/322 Extension Document.</returns>
        private NewAc322ExtensionDetails CreateNewExtendedDocumentDetailsFromModel(
            NewAc322ExtensionViewModel model,
            Ac322Document document)
        {
            var details = new NewAc322ExtensionDetails
            {
                BaseDocumentId = model.Ac322DocumentId,
                Year = document.Year,
                Classification = document.Classification,
                Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                    model.Releasability.ReleasabilityId, model.Releasability.OriginatorsChoiceMembers),
                Title = model.Title,
                TargetSubstructure = document.Group,
                CapabilityTeam = document.CapabilityTeam,
                SubordinateGroup = document.SubordinateGroup,
                SubType = model.SubType.Value,
                Community = document.Owner,
                ActionOfficers = GetRepository<User>().Get(user => model.ActionOfficers.SelectedValues.Contains(user.Id)).ToList(),
                EndOfCommentOrSilence = GetEndTimeForSilenceFromModel(model),
                ActionSheetRequired = model.ActionSheetRequired,
                FrenchTranslationRequired = model.FrenchTranslationRequired,
                Remarks = model.Remarks,
                ActionType = model.ActionType,
                Addressee = model.Addressee,
                DocumentCreator = GetCurrentUser(),
                ImsHeaderLogo =
                    GetRepository<ImsHeaderLogo>().Get().FirstOrDefault(logo => logo.Id == model.ImsHeaderLogoId)
            };
            return details;
        }

        /// <summary>
        /// Gets the time that silence is due to end.
        /// </summary>
        /// <param name="model">Model to retrieve time from.</param>
        /// <returns>The end time.</returns>
        /// <remarks>Returns null if an end time for the silence is not required.</remarks>
        private DateTimeOffset? GetEndTimeForSilenceFromModel(NewImsDocumentViewModel model)
        {
            DateTimeOffset? endOfSilence = null;

            if (model.ActionType != ImsDocumentActionType.None)
            {
                var endDate = model.EndOfCommentOrSilence.Value;
                var endTime = TimeSpan.Parse(model.Time);
                endDate = endDate.Add(endTime);
                endOfSilence = endDate;
            }

            return endOfSilence;
        }

        /// <summary>
        /// Makes additional checks against the model to ensure it is valid.
        /// </summary>
        /// <param name="model">Model to check.</param>
        private void AdditionalImsValidationChecks(NewImsDocumentViewModel model)
        {
            ValidateActionTypeProperties(model);
            ValidateLogoProperty(model);
        }

        /// <summary>
        /// Checks that the logo property has been set correctly.
        /// </summary>
        /// <param name="model">Model to check.</param>
        private void ValidateLogoProperty(NewImsDocumentViewModel model)
        {
            var viewModel = model as NewAc322DocumentBaseViewModel;
            if (viewModel != null)
            {
                var ac322ViewModel = viewModel;
                if (ac322ViewModel.SubType != Ac322DocumentSubType.ActionSheet &&
                    ac322ViewModel.ImsHeaderLogoId == default(int))
                {
                    AddErrorToModelState<NewAc322DocumentViewModel, int?>(
                        m => m.ImsHeaderLogoId,
                        "Header logo is required");
                }
            }
        }

        /// <summary>
        /// Checks the action type properties have been set correctly.
        /// </summary>
        /// <param name="model">Model to check.</param>
        private void ValidateActionTypeProperties(NewImsDocumentViewModel model)
        {
            if (model.ActionType != ImsDocumentActionType.None)
            {
                if (model.EndOfCommentOrSilence == DateTimeOffset.MinValue)
                {
                    AddErrorToModelState<NewAc322DocumentViewModel>(
                        m => m.EndOfCommentOrSilence,
                        "End of comment/silence must be specified");
                }
                else if (model.EndOfCommentOrSilence < DateTimeOffset.UtcNow.Date)
                {
                    AddErrorToModelState<NewAc322DocumentViewModel>(
                        m => m.EndOfCommentOrSilence,
                        "End of comment/silence cannot be before today's date");
                }

                if (string.IsNullOrWhiteSpace(model.Time))
                {
                    AddErrorToModelState<NewAc322DocumentViewModel>(
                        m => m.Time,
                        "End time for comment/Silence must be specified");
                }
            }
        }

        /// <summary>
        /// Creates a NewNhqcs3Details object from the view model.
        /// </summary>
        /// <param name="model">Model to generate details from.</param>
        /// <returns>New document details.</returns>
        private NewNhqc3sDetails CreateNewNhqc3sDetailsFromModel(NewNhqc3sDocumentViewModel model)
        {
            var details = CreateNewImsDetailsFromModel<NewNhqc3sDetails>(model);
            details.Branch = GetRepository<Branch>().Get(model.BranchId.Value);
            details.TemplateType = model.TemplateType;
            return details;
        }

        /// <summary>
        /// Gets appropriate partial view for request.
        /// </summary>
        /// <param name="request">View request data.</param>
        /// <returns>Correct document partial view for supplied request details.</returns>
        private ActionResult GetNewDocumentPartial(NewDocumentPartialViewRequest request)
        {
            // #7503 PermissionChecker throws MissingPermissionException if non-superuser
            // DLSS user tries to create a NATO document.  Need to catch this and return
            // and access denied ErrorAlertView.
            try
            {
                var documentType = GetRepository<DocumentType>().Get(request.DocumentTypeId);
                var group = GetRepository<Group>().Get(request.GroupId);
                var viewConfigurator = new DocumentGenerationPartialViewConfigurationFactory(
                    UnitOfWork,
                    GetCurrentUser(),
                    _imsHeaderLogoService,
                    group,
                    ReleasabilityEditorModelBuilder,
                    ClassificationEditorModelBuilder);
                var viewConfiguration = viewConfigurator.GetDocumentGenerationPartialViewConfiguration(documentType);
                RequireCurrentUserHasGroupPermission(group, viewConfiguration.Permission);

                return PartialView(viewConfiguration.ViewName, viewConfiguration.Model);
            }
            catch (MissingPermissionException exception)
            {
                ViewBag.ErrorTitle = "Access Denied";
                ViewBag.ErrorDescription = exception.Message;
                return PartialView("ErrorAlert");
            }
        }

        /// <summary>
        /// Gets the document type database ID based on the document type enum.
        /// </summary>
        /// <param name="model">Model containing document type enum.</param>
        /// <returns>Database ID for the selected document type.</returns>
        private int DetermineDocumentTypeIdFromEnum(NewExternalImsDocumentViewModel model)
        {
            int documentTypeId = default(int);
            var documentTypeRepo = GetRepository<ImsDocumentType>();
            switch (model.NewDocumentType)
            {
                case NewExternalImsDocumentType.IMSM:
                    documentTypeId = documentTypeRepo.GetImsmDocumentType().Id;
                    break;
                case NewExternalImsDocumentType.IMSWM:
                    documentTypeId = documentTypeRepo.GetImswmDocumentType().Id;
                    break;
                case NewExternalImsDocumentType.MCM:
                    documentTypeId = documentTypeRepo.GetMcmDocumentType().Id;
                    break;
            }

            return documentTypeId;
        }

        /// <summary>
        /// Creates object containing details of the new external IMS document.
        /// </summary>
        /// <param name="model">Model to generate.</param>
        /// <returns>New document details.</returns>
        private NewExternalImsDocumentDetails CreateNewExternalImsDocumentDetails(NewExternalImsDocumentViewModel model)
        {
            var details = CreateNewImsDetailsFromModel<NewExternalImsDocumentDetails>(model);
            details.NewDocumentType = model.NewDocumentType;
            details.DocumentNumber = model.DocumentNumber;

            return details;
        }

        /// <summary>
        /// Creates object containing details of the IMS Supplementary Document.
        /// </summary>
        /// <param name="model">Model to generate.</param>
        /// <param name="parent">Parent document.</param>
        /// <returns>New document details.</returns>
        private NewExternalImsDocumentDetails CreateImsSupplementaryDocumentDetails(ImsSupplementViewModel model, ImsDocument parent)
        {
            var details = CreateNewExternalImsDocumentDetails((NewExternalImsDocumentViewModel)model);
            details.ParentDocument = parent;

            return details;
        }
    }
}
