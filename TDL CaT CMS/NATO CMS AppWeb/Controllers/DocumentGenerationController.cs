using System;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller with actions to generate new documents.
    /// </summary>
    public class DocumentGenerationController : CmsController
    {
        /// <summary>
        /// Service to use for accessing ASP.NET Membership information.
        /// </summary>
        private readonly IMembershipService m_membershipService;

        /// <summary>
        /// Service to use for accessing ASP.NET Profile information.
        /// </summary>
        private readonly IProfileService m_profileService;

        /// <summary>
        /// Logger to write event messages to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// Creates a new DocumentGenerationController.
        /// </summary>
        /// <param name="unitOfWork">UnitOfWork to use for accessing database data.</param>
        /// <param name="membershipService">Service to use for accessing ASP.NET Membership information.</param>
        /// <param name="profileService">Service to use for accessing ASP.NET Profile information.</param>
        /// <param name="logger">Logger to write event messages to.</param>
        public DocumentGenerationController(
            UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService, ILogger logger)
            : base(unitOfWork)
        {
            m_membershipService = membershipService;
            m_profileService = profileService;
            m_logger = logger;
        }

        /// <summary>
        /// Index for document generation, gets user to select the group they wish to generate a document for
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var currentUser = SystemUser.GetCurrentUser(
                m_membershipService, m_profileService, GetRepository<User>(), GetRepository<Account>());
            var activeGroups = currentUser.GetActiveGroups().OrderBy(group => group.Name);

            var availableDocumentTypes = GetRepository<DocumentType>().Get(documentType =>
                documentType.IsDeprecated == false
                && documentType.CanCreate)
                .OrderBy(type => type.Name);

            var model = new DocumentGenerationIndexViewModel()
            {
                AvailableGroups = activeGroups,
                AvailableDocumentTypes = availableDocumentTypes
            };

            return View("Index", model);
        }

        /// <summary>
        /// Gets a view to create a new working paper document.
        /// </summary>
        /// <param name="id">The database ID of the group the working paper is for.</param>
        /// <returns>View containing a form to generate a new working paper.</returns>
        [HttpGet]
        [RequireUserInGroup("id")]
        [GroupSideBar("id")]
        public PartialViewResult NewWorkingPaper(int id)
        {
            var result = default(PartialViewResult);

            try
            {
                var model = PopulateNewWorkingInformationPaperViewModel(id, DocumentTypes.WorkingPaper);
                result = PartialView("_NewWorkingPaperPartial", model);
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
        /// Handles a request to create a new working paper document.
        /// </summary>
        /// <param name="model">Data to use to create the document.</param>
        /// <returns>FileStream containing the generated document or a view on error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireUserInGroup("GroupId")]
        [GroupSideBar("GroupId")]
        public ActionResult NewWorkingPaper(NewWorkingInformationPaperViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), m_logger);

                var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService,
                    GetRepository<User>(), GetRepository<Account>()).CmsUser;
                var group = GetRepository<Group>().Get(model.GroupId);
                var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(group);
                var originator = currentUser.GetParticipatingEntity();

                var documentNumber = GetWorkingInformationPaperDocumentNumberPrefix(currentMeeting, DocumentTypes.WorkingPaper, originator);
                documentNumber += model.Title;

                var workingPaperModel = new DocumentModel
                {
                    Classification = GetRepository<Classification>().Get(model.ClassificationId),
                    Releasability = GetRepository<Releasability>().Get(model.ReleasabilityId),
                    Originator = currentUser.GetParticipatingEntity(),
                    Meeting = currentMeeting,
                    DocumentNumber = documentNumber,
                    DocumentDate = DateTime.Now,
                    Revision = 0,
                    Title = model.Title
                };

                var workingPaperCreator = new BaseDocumentCreator(sharePointFactory.GetSharePointContext(),
                    SharePointContentTypes.WORKING_PAPER, workingPaperModel);

                result = new FileStreamResult(workingPaperCreator.GenerateDocumentStream(), BaseDocumentCreator.WORD_DOCUMENT_CONTENT_TYPE)
                {
                    FileDownloadName = workingPaperCreator.GenerateFileName()
                };
            }
            else
            {
                result = View("_NewWorkingPaperPartial", PopulateNewWorkingInformationPaperViewModel(model, DocumentTypes.WorkingPaper));
            }

            return result;
        }

        [RequireUserInGroupFromConfigurationItem("ConfigurationItemId")]
        public JsonResult GetNewChangeProposalNumber(ChangeProposalJsonDocumentNumberRequest request)
        {
            const int NEW_CHANGE_PROPOSAL_NUMBER = 0;

            var result = new JsonContainer();

            var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService,
                GetRepository<User>(), GetRepository<Account>()).CmsUser;
            var configurationItem = GetRepository<ConfigurationItem>().Get(request.ConfigurationItemId);
            var currentMeeting = GetCurrentMeeting(configurationItem.Group);

            var existingMultiDocumentGroup = default(MultiDocumentGroup);
            if (request.MultiLinkId != null)
            {
                existingMultiDocumentGroup = GetRepository<MultiDocumentGroup>().Get((int)request.MultiLinkId);
            }

            var cpNumberBuilder = new ChangeProposalNumberBuilder(UnitOfWork);
            var newCpNumber = cpNumberBuilder.GetChangeProposalDocumentNumber(
                request.Type, configurationItem, existingMultiDocumentGroup, currentUser, currentMeeting, NEW_CHANGE_PROPOSAL_NUMBER);

            result.Success = true;
            result.Values = newCpNumber;

            return Json(result);
        }

        /// <summary>
        /// Gets a view to create a new information paper document.
        /// </summary>
        /// <param name="id">The database ID of the group the information paper is for.</param>
        /// <returns>View containing a form to generate a new information paper.</returns>
        [HttpGet]
        [RequireUserInGroup("id")]
        [GroupSideBar("id")]
        public PartialViewResult NewInformationPaper(int id)
        {
            var result = default(PartialViewResult);

            try
            {
                var model = PopulateNewWorkingInformationPaperViewModel(id, DocumentTypes.InformationPaper);
                result = PartialView("_NewInformationPaperPartial", model);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireUserInGroup("GroupId")]
        [GroupSideBar("GroupId")]
        public ActionResult NewInformationPaper(NewWorkingInformationPaperViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService,
                   GetRepository<User>(), GetRepository<Account>()).CmsUser;
                var originator = currentUser.GetParticipatingEntity();

                var group = GetRepository<Group>().Get(model.GroupId);
                var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(group);
                var classification = GetRepository<Classification>().Get(model.ClassificationId);
                var releasability = GetRepository<Releasability>().Get(model.ReleasabilityId);


                var informationPaperType =
                    GetRepository<PaperDocumentType>().GetInformationPaperType();
               
                var documentNumber = GetWorkingInformationPaperDocumentNumberPrefix(currentMeeting, DocumentTypes.InformationPaper, originator);

                var informationPaper = new Paper(documentNumber, originator, informationPaperType) {Title = model.Title};
                var revision = informationPaper.NewRevision(currentMeeting, classification, releasability);

                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), m_logger);

                GetRepository<Paper>().Save(informationPaper);

                documentNumber += model.Title;

                var informationPaperModel = new DocumentModel
                {
                    Classification = GetRepository<Classification>().Get(model.ClassificationId),
                    Releasability = GetRepository<Releasability>().Get(model.ReleasabilityId),
                    Originator = currentUser.GetParticipatingEntity(),
                    Meeting = currentMeeting,
                    DocumentNumber = documentNumber,
                    DocumentDate = DateTime.Now,
                    Revision = 0,
                    Title = model.Title
                };

                var informationPaperCreator = new BaseDocumentCreator(sharePointFactory.GetSharePointContext(),
                    SharePointContentTypes.INFORMATION_PAPER, informationPaperModel);

                result = new FileStreamResult(informationPaperCreator.GenerateDocumentStream(), BaseDocumentCreator.WORD_DOCUMENT_CONTENT_TYPE)
                {
                    FileDownloadName = informationPaperCreator.GenerateFileName()
                };
            }
            else
            {
                result = View("_NewWorkingPaperPartial", PopulateNewWorkingInformationPaperViewModel(model, DocumentTypes.InformationPaper));
            }

            return result;
        }

        /// <summary>
        /// Gets a view to create a new change proposal document.
        /// </summary>
        /// <param name="id">The database ID of the group the change proposal is for.</param>
        /// <returns>View containing a form to generate a new change proposal.</returns>
        [HttpGet]
        [RequireUserInGroup("id")]
        [GroupSideBar("id")]
        public PartialViewResult NewChangeProposal(int id)
        {
            var result = default(PartialViewResult);

            try
            {
                var model = PopulateNewChangeProposalViewModel(id);
                result = PartialView("_NewChangeProposalPartial", model);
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
        /// Gets a view to create a new change proposal document.
        /// </summary>
        /// <returns>View containing a form to generate a new change proposal.</returns>
        [HttpPost]
        //[RequireUserInGroup("id")]
        //[GroupSideBar("id")]
        [ValidateAntiForgeryToken]
        public ActionResult NewChangeProposal(NewChangeProposalViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                if (model.Type == null)
                {
                    throw new NullReferenceException("Type is required.");
                }

                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), m_logger);

                var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService,
                    GetRepository<User>(), GetRepository<Account>()).CmsUser;
                var configurationItem = GetRepository<ConfigurationItem>().Get(model.ConfigurationItemId);
                var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(configurationItem.Group);
                var existingMultiLink = default(MultiDocumentGroup);
                if (model.ExistingMultilinkId != null)
                {
                    existingMultiLink = GetRepository<MultiDocumentGroup>().Get((int)model.ExistingMultilinkId);
                }

                var cpNumberBuilder = new ChangeProposalNumberBuilder(UnitOfWork);
                var documentNumber = cpNumberBuilder.GetChangeProposalDocumentNumber(
                    (ChangeProposalType)model.Type, configurationItem, existingMultiLink, currentUser, currentMeeting, 0);

                var changeProposalModel = new ChangeProposalModel
                {
                    Classification = GetRepository<Classification>().Get(model.ClassificationId),
                    Releasability = GetRepository<Releasability>().Get(model.ReleasabilityId),
                    Originator = currentUser.GetParticipatingEntity(),
                    Meeting = currentMeeting,
                    DocumentNumber = documentNumber,
                    DocumentDate = DateTime.Now,
                    Revision = 0,
                    Title = model.Title,
                    ConfigurationItem = configurationItem,
                    Group = configurationItem.Group,
                    CoordinatedImplementation = model.Cir,
                    MultiDocumentGroup = existingMultiLink
                };

                var changeProposalCreator = DocumentCreatorFactory.GetChangeProposalDocumentCreator(
                    sharePointFactory.GetSharePointContext(), changeProposalModel);

                result = new FileStreamResult(changeProposalCreator.GenerateDocumentStream(), BaseDocumentCreator.WORD_DOCUMENT_CONTENT_TYPE)
                {
                    FileDownloadName = changeProposalCreator.GenerateFileName()
                };
            }
            else
            {
                result = View("_NewChangeProposalPartial", PopulateNewChangeProposalViewModel(model));
            }

            return result;
        }

        /// <summary>
        /// Populates the NewChangeProposalViewModel with data needed by the view.
        /// </summary>
        /// <param name="groupId">The ID of the group the view is for.</param>
        /// <returns>View model with data populated.</returns>
        private NewChangeProposalViewModel PopulateNewChangeProposalViewModel(int groupId)
        {
            var model = new NewChangeProposalViewModel
            {
                GroupId = groupId
            };

            return PopulateNewChangeProposalViewModel(model);
        }

        private NewChangeProposalViewModel PopulateNewChangeProposalViewModel(NewChangeProposalViewModel model)
        {
            var group = GetRepository<Group>().Get(model.GroupId);

            var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(group);

            if (currentMeeting == null)
            {
                throw new NoCurrentMeetingException("There is no current meeting for the group.");
            }

            var populatedModel = new NewChangeProposalViewModel
            {
                Classifications = GetClassificationsSelectList(),
                Releasabilities = GetReleasabilitiesSelectList(),
                GroupId = group.Id,
                GroupName = group.Name,
                ExistingMultiLinkNumbers = GetExistingMultiLinkNumbersSelectList(),
                ConfigurationItems = GetConfigurationItemsSelectList(group.Id)
            };

            return populatedModel;
        }

        /// <summary>
        /// Gets a SelectList of configuration items ordered by name.
        /// </summary>
        /// <param name="groupId">The ID of the group the configuration items belong to.</param>
        /// <returns>SelectList of configuration items ordered by name.</returns>
        private SelectList GetConfigurationItemsSelectList(int groupId)
        {
            var configurationItemsList = new SelectList(GetRepository<ConfigurationItem>()
                .Get(configurationItem => configurationItem.Group.Id == groupId)
                .OrderBy(configurationItem => configurationItem.Name), "Id", "Name");
            return configurationItemsList;
        }

        /// <summary>
        /// Gets a SelectList of existing multi link numbers ordered by number.
        /// </summary>
        /// <returns>SelectList of existing ML numbers ordered by number.</returns>
        private SelectList GetExistingMultiLinkNumbersSelectList()
        {
            var existingMlList = new SelectList(GetRepository<MultiDocumentGroup>().Get()
                .OrderByDescending(multiDocumentGroup => multiDocumentGroup.Number), "Id", "Number");
            return existingMlList;
        }

        /// <summary>
        /// Populates the NewWorkingInformationPaperViewModel with data needed by the view.
        /// </summary>
        /// <param name="groupId">The ID of the group the view is for.</param>
        /// <param name="documentType">The type of document the model is for.</param>
        /// <returns>View model with data populated.</returns>
        private NewWorkingInformationPaperViewModel PopulateNewWorkingInformationPaperViewModel(int groupId, DocumentTypes documentType)
        {
            var model = new NewWorkingInformationPaperViewModel
            {
                GroupId = groupId
            };

            return PopulateNewWorkingInformationPaperViewModel(model, documentType);
        }

        /// <summary>
        /// Populates the NewWorkingPaperViewModel with data needed by the view.
        /// </summary>
        /// <param name="model">Existing view model to populate.</param>
        /// <param name="documentType">The type of document the model is for.</param>
        /// <returns>View model with data populated.</returns>
        private NewWorkingInformationPaperViewModel PopulateNewWorkingInformationPaperViewModel
            (NewWorkingInformationPaperViewModel model, DocumentTypes documentType)
        {
            var group = GetRepository<Group>().Get(model.GroupId);

            var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService,
                GetRepository<User>(), GetRepository<Account>()).CmsUser;

            var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(group);

            if (currentMeeting == null)
            {
                throw new NoCurrentMeetingException("There is no current meeting for the group.");
            }

            var populatedModel = new NewWorkingInformationPaperViewModel
            {
                Classifications = GetClassificationsSelectList(),
                Releasabilities = GetReleasabilitiesSelectList(),
                GroupId = group.Id,
                GroupName = group.Name,
                DocumentNumberPrefix = GetWorkingInformationPaperDocumentNumberPrefix(currentMeeting, documentType, currentUser.GetParticipatingEntity())
            };

            return populatedModel;
        }

        /// <summary>
        /// Gets a SelectList of classifications ordered by name.
        /// </summary>
        /// <returns>SelectList of classifications ordered by name.</returns>
        private SelectList GetClassificationsSelectList()
        {
            var classificationsList = new SelectList(GetRepository<Classification>().Get()
                .OrderBy(classification => classification.Name), "Id", "Name");
            return classificationsList;
        }

        /// <summary>
        /// Gets a SelectList of releasabilities ordered by name.
        /// </summary>
        /// <returns>SelectList of releasabilities ordered by name.</returns>
        private SelectList GetReleasabilitiesSelectList()
        {
            var releasabilitiesList = new SelectList(GetRepository<Releasability>().Get()
                .OrderBy(releasability => releasability.Name), "Id", "Name");
            return releasabilitiesList;
        }

        /// <summary>
        /// Gets the next document number for the passed parameters.
        /// Does not return the title of the document.
        /// </summary>
        /// <param name="meeting">The meeting the document is for.</param>
        /// <param name="documentType">The type of document.</param>
        /// <param name="entity">The entity the document belongs to.</param>
        /// <returns>First part of the document number (e.g. TDL-GBR-M01-WP01-).</returns>
        private string GetWorkingInformationPaperDocumentNumberPrefix(Meeting meeting, DocumentTypes documentType, DocumentOwner entity)
        {
            var nextPaperNumber = default(int);
            var paperTypeAbbreviation = default(string);

            switch (documentType)
            {
                case DocumentTypes.WorkingPaper:
                    paperTypeAbbreviation = "WP";
                    nextPaperNumber = GetNextWorkingPaperNumber(meeting, entity);
                    break;
                case DocumentTypes.InformationPaper:
                    paperTypeAbbreviation = "IP";
                    nextPaperNumber = GetNextInformationPaperNumber(meeting, entity);
                    break;
            }

            var documentNumberPrefix = string.Format("{0}-{1}-M{2:00}-{3}{4:00}-",
                meeting.Group.DocumentPrefix,
                entity.Abbreviation,
                meeting.Number,
                paperTypeAbbreviation,
                nextPaperNumber);

            return documentNumberPrefix;
        }

        /// <summary>
        /// Gets the next working paper number for the current meeting/owner.
        /// </summary>
        /// <param name="meeting">The meeting the working paper is for.</param>
        /// <param name="owner">The owner of the document.</param>
        /// <returns>The next number to be used for a working paper.</returns>
        private int GetNextWorkingPaperNumber(Meeting meeting, DocumentOwner owner)
        {
            var currentWpCount = GetRepository<Document>().Get(document =>
                    document.Type.Name == "WorkingPaper"
                    && document.Originator.Id == owner.Id
                    && document.Revisions.Count(revision => revision.Meeting.Id == meeting.Id && revision.RevisionNumber == 0) > 0)
                .Count();

            return currentWpCount + 1;
        }

        /// <summary>
        /// Gets the next working paper number for the current meeting/owner.
        /// </summary>
        /// <param name="meeting">The meeting the working paper is for.</param>
        /// <param name="owner">The owner of the document.</param>
        /// <returns>The next number to be used for a working paper.</returns>
        private int GetNextInformationPaperNumber(Meeting meeting, DocumentOwner owner)
        {
            var currentIpCount = GetRepository<Document>().Get(document =>
                    document.Type.Name == "InformationPaper"
                    && document.Originator.Id == owner.Id
                    && document.Revisions.Count(revision => revision.Meeting.Id == meeting.Id && revision.RevisionNumber == 0) > 0)
                .Count();

            return currentIpCount + 1;
        }

        /// <summary>
        /// Gets a JSON object of configuration item editions for the passed configuration item.
        /// </summary>
        /// <param name="configurationItemId">The database ID of the configuration item the editions belong to.</param>
        /// <returns>JSON object with results stored in the Values parameter.</returns>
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
        /// update the document name
        /// </summary>
        /// <param name="newSelection"></param>
        /// <param name="objectType"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UpdateDocumentName(string newSelection, string objectType)
        {
            var returnModel = (DocumentGenerationViewModel)Session["model"];
            switch (objectType)
            {
                case "ConfigItem":
                    int id = returnModel.Items.First(ci => ci.Abbreviation.Equals(newSelection)).Id;
                    returnModel.ConfigNumber = returnModel.ConfigNumbers[id];
                    returnModel.Item = returnModel.Items.First(i => i.Id.Equals(id));
                    break;
                case "DocRelevancy":
                    returnModel.DocRelevancy = newSelection;
                    break;
                case "Classification":
                    returnModel.Classification = returnModel.Classifications.First(c => c.Name.Equals(newSelection));
                    break;
                case "Releaseability":
                    returnModel.Releasability = returnModel.Releasabilities.First(r => r.Name.Equals(newSelection));
                    break;
                case "Title":
                    returnModel.Title = newSelection;
                    break;
                case "MlNumber":
                    returnModel.MlNumber = string.IsNullOrEmpty(newSelection) ? (int?)null : Int32.Parse(newSelection);
                    break;
            }
            if (Session["model"] != null)
                Session["model"] = returnModel;
            else
                Session.Add("model", returnModel);

            return Json(returnModel.ConfigNumber);
        }

        /// <summary>
        /// create new document revision
        /// </summary>
        /// <param name="docName"></param>
        /// <param name="docId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CreateNewRevision(string docName, int docId)
        {

            //User user = _repositoryFacade.UserRepository.Get()
            //    .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));

            //Revision oldRevision = _repositoryFacade.RevisionRepository.Get(docId);
            //Group group = _repositoryFacade.MeetingRepository.Get(oldRevision.MeetingId).Group;
            //Meeting meeting = GetCurrentMeeting(group);
            //int newRevision = oldRevision.RevisionNumber + 1;
            //int? mlId = null;

            //string newName = oldRevision.File.Name.Substring(0, oldRevision.File.Name.LastIndexOf("-", StringComparison.Ordinal)) + "-R" + newRevision;

            //DocumentType docType = _repositoryFacade.DocumentTypeRepository.Get(oldRevision.Document.DocTypeId);

            //var file = new File(newName, oldRevision.Document.DocumentType.FileType, user, null);

            //Revision newFile = new Revision(newName, newRevision, meeting, oldRevision.Classification,
            //    oldRevision.Releasability, file)
            //{
            //    Document = new Document(oldRevision.Document.DocumentTypeId,oldRevision.Document.SourceId,oldRevision.DocumentId)
            //};

            //DocumentType docType = _repositoryFacade.DocTypeRepository.Get(oldRevision.Document.DocumentTypeId);

            //ChangeProposal changeProp = _repositoryFacade.DocumentRepository.Get<ChangeProposal>(oldRevision.DocumentId);

            //DocumentGenerationViewModel model = new DocumentGenerationViewModel
            //{
            //    Classification = _repositoryFacade.ClassificationRepository.Get(oldRevision.ClassificationId),
            //    Releasability = _repositoryFacade.ReleasabilityRepository.Get(oldRevision.ReleasabilityId),
            //    Group = group,
            //    Document = newFile,
            //    DocType = docType,
            //    Title = oldRevision.Title,
            //    Dnco =docType.DocNumberOrder.OrderList,
            //    Meeting = oldRevision.Meeting,
            //    DocRelevancy = DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(DocumentRelevancy.SingleDocument)
            //};

            //if (changeProp != null)
            //{
            //    model.Item = changeProp.ConfigurationItem;
            //    model.ConfigNumber = changeProp.ConfigurationItemId;

            //    //var multiDoc = _repositoryFacade.DocumentRepository.Get<MultiDocumentGroup>().Where(ml => ml.Id.Equals(oldRevision.DocumentId)).ToList();
            //    //if (multiDoc.Any())
            //    //{
            //    //    model.DocRelevancy = DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(DocumentRelevancy.MultipleDocument);
            //    //    mlId = multiDoc.First().GroupNumber;
            //    //    List<int> docIds =_repositoryFacade.DocumentRepository.Get<MultiDocumentGroup>().Where(mdl => mdl.GroupNumber.Equals(mlId))
            //    //            .Select(mld => mld.Id).ToList();
            //    //    model.DocumentLink = _repositoryFacade.RevisionRepository.Get().Where(fr => docIds.Contains(fr.Id)).ToList();
            //    //}
            //}

            //model.DocNumber = GenerateDocumentNumber(model);
            //ActionResult view = Json(Url.Action("Index", "Documents", new { groupId = model.Group.Id }));
            //string result = LocalAndSharePointFileManager.Success;
            //try
            //{
            //    Dictionary<string, string> metaTags = GenerateMetaTags(model, newFile);
            //    result = LocalAndSharePointFileManager.NewDocument(newFile, metaTags, group.Name,model.DocType,(Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], m_logger);
            //    if (result.Equals(LocalAndSharePointFileManager.Success))
            //    {
            //        int id = SaveDocumentToDatabase(newFile, model.DocumentLink, model.DocRelevancy, mlId,model.Item.Id);
            //        view = Json(Url.Action("CheckedOutDocument", "Documents", new {documentId = id, uploaded = false}));
            //    }
            //}
            //catch (Exception ex)
            //{
            //    view = null;
            //    ModelState.AddModelError("", ex.Message);
            //}

            //if (!result.Equals(LocalAndSharePointFileManager.Success))
            //    view = Json(result);

            //return view;
            throw new NotImplementedException();
        }

        /// <summary>
        /// create new commment sheet
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        public ActionResult NewCommentSheet(int docId)
        {
            //User user = _repositoryFacade.UserRepository.Get()
            //    .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));

            //Revision mainDoc = _repositoryFacade.RevisionRepository.Get(docId);
            //DocumentType docType = _repositoryFacade.DocumentTypeRepository.Get().First(dt => dt.Abbreviation.Equals("C"));
            //Meeting meeting = GetCurrentMeeting(mainDoc.Meeting.Group);
            //string nation = user.Nationality.Abbreviation;
            //List<ConfigurationItem> configItems = _repositoryFacade.ConfigItemRepository.Get().ToList();
            //List<Classification> classifications = _repositoryFacade.ClassificationRepository.Get().ToList();
            //List<Releasability> releasabilities = _repositoryFacade.ReleasabilityRepository.Get().ToList();

            //var file = new File(mainDoc.Title, docType.FileType, user);

            //DocumentGenerationViewModel model = new DocumentGenerationViewModel
            //{
            //    Classifications = classifications,
            //    Classification = classifications.First(),
            //    Items = configItems,
            //    Item = configItems.First(),
            //    Nation = nation,
            //    Meeting = meeting,
            //    DocumentLink = new List<Revision> { mainDoc },
            //    Dnco = docType.DocNumberOrder.OrderList,
            //    Releasabilities = releasabilities,
            //    Releasability = releasabilities.First(),
            //    Document = new Revision(mainDoc.Title,0, meeting, classifications.First(), releasabilities.First(),file)
            //    {
            //        Document = new Document(docType.Id,user.Nationality.Id)
            //    },
            //    DocType = docType,
            //    Group = mainDoc.Meeting.Group,
            //    Title = mainDoc.Title,
            //};

            //if (Session["model"] != null)
            //    Session["model"] = model;
            //else
            //    Session.Add("model", model);

            //return View("NewDocument", model);
            throw new NotImplementedException();
        }

        /// <summary>
        /// validate the ViewModel
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public string ValidateDocumentAttributes()
        {
            StringBuilder returnMessage = new StringBuilder();
            var model = Session["model"] as DocumentGenerationViewModel;

            if (model == null)
                return "Session data expired";
            if (model.Classification == null)
                returnMessage.AppendLine("Select Classification");
            if (model.Title == null)
                returnMessage.AppendLine("Enter Title");
            if (model.Dnco.Contains("ConfigurationItem") && model.Item == null)
                returnMessage.AppendLine("Select Configuration Item");
            if (model.Releasability == null)
                returnMessage.AppendLine("Select Releasability");
            if (model.Dnco.Contains("Relevancy") && model.DocRelevancy == null)
                returnMessage.AppendLine("Select Document Relevancy");

            string finalMessage = returnMessage.ToString();
            return string.IsNullOrEmpty(finalMessage) ? "passed Validation" : finalMessage;
        }

        /// <summary>
        /// get the current meeting for a group
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        private Meeting GetCurrentMeeting(Group group)
        {
            return GetRepository<Meeting>().Get(group).First(m => (0 <= DateTime.Compare(m.End, DateTime.UtcNow)));
        }

        public ActionResult NewDocumentPartial(NewDocumentPartialViewModel model)
        {
            var result = default(ActionResult);

            var documentType = GetRepository<DocumentType>().Get(model.DocumentTypeId);

            switch (documentType.Name)
            {
                case "Working Paper":
                    result = NewWorkingPaper(model.GroupId);
                    break;
                case "Information Paper":
                    result = NewInformationPaper(model.GroupId);
                    break;
                case "Change Proposal":
                    result = NewChangeProposal(model.GroupId);
                    break;
            }

            return result;
        }
    }
}