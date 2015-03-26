using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Enums;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Controllers
{
    public class NoCurrentMeetingException : Exception
    {
        /// <summary>
        /// Thrown when there is no current meeting for a group.
        /// </summary>
        /// <param name="message">The exception message.</param>
        public NoCurrentMeetingException(string message) : base(message) { }
    }

    public class DocumentGenerationController : CmsController
    {

        private readonly IMembershipService _membershipService;
        private readonly IProfileService _profileService;

        private readonly ILogger m_logger;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        /// <param name="membershipService"></param>
        /// <param name="profileService"></param>
        /// <param name="logger"></param>
        public DocumentGenerationController(UnitOfWork unitOfWork, IMembershipService membershipService,IProfileService profileService, ILogger logger):base(unitOfWork)
        {
            _membershipService = membershipService;
            _profileService = profileService;
            m_logger = logger;
        }


        /// <summary>
        /// Index for document generation, gets user to select the group they wish to generate a document for
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            User user = GetRepository<User>().Get()
                .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, GetRepository<User>(), GetRepository<Account>()).CmsUser));
            var userAccount = GetRepository<Account>().Get().Where(ua => ua.User.Equals(user));

            GenerateDocumentViewModel model = new GenerateDocumentViewModel
            {
                Groups = userAccount.Select(ua => ua.Group).ToList(),
            };

            return View(model);
        }

        [GroupSideBar("groupId")]
        public ActionResult DocumentTypeChooser(int groupId)
        {
            //GenerateDocumentViewModel model = new GenerateDocumentViewModel
            //{
                //DocumentTypes = _repositoryFacade.DocumentTypeRepository.Get().ToList(),
            //    Id = groupId,
            //    Groups = new List<Group> { _repositoryFacade.GroupRepository.Get(groupId) },
            //};

            //return View(model);
            throw new NotImplementedException();
        }

        /// <summary>
        /// Action for starting the Document Generation process, collects basic info to aid wih Document Number Generation
        /// </summary>
        /// <param name="docTypeId">get the type of the Document to be generated</param>
        /// <param name="groupId"></param>
        /// <param name="revision"></param>
        /// <returns></returns>
        [HttpGet]
        [GroupSideBar("groupId")]
        public ActionResult NewDocument(int docTypeId,int groupId, int revision)
        {
            //User user = SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser;
            //Group group = _repositoryFacade.GroupRepository.Get(groupId);
            //List<ConfigurationItem> configItems = _repositoryFacade.ConfigItemRepository.Get().Where(c => !c.Id.Equals(0) && c.GroupId.Equals(groupId)).ToList();

            //if (!configItems.Any())
            //{
            //    string error = string.Format("No Configuration Items available");
            //    if (Session["error"] != null)
            //        Session["error"] = error;
            //    else
            //        Session.Add("error", error);

            //    return RedirectToAction("Error", "Home");
            //}

            //List<Meeting> meetings = _repositoryFacade.MeetingRepository.Get(group).ToList();

            //if (!meetings.Any() || !meetings.Any(m => (DateTime.Compare(m.End, DateTime.UtcNow) >= 0)))
            //{
            //    string error = string.Format("No Meetings Available for group {0}", group.Name);
            //    if (Session["error"] != null)
            //        Session["error"] = error;
            //    else
            //        Session.Add("error", error);

            //    return RedirectToAction("Error", "Home");
            //}
            //Meeting meeting = meetings.First(m => (0 <= DateTime.Compare(m.End, DateTime.UtcNow)));

            //DocumentType docType = _repositoryFacade.DocTypeRepository.Get().First(dt => dt.Id.Equals(docTypeId));
            //List<string> docOrdering = docType.DocNumberOrder.OrderList;
            //List<string> documentRelevancies = Enum.GetNames(typeof(DocumentRelevancy)).ToList();
            //Dictionary<string, string> docRelevancies = new Dictionary<string, string>();
            //documentRelevancies.ForEach(r => docRelevancies.Add(r, DocumentRelevancyAbbreviations
            //    .GetDocumentRelevancyAbbreviations((DocumentRelevancy)Enum.Parse(typeof(DocumentRelevancy), r))));
            //List<Classification> classifications = _repositoryFacade.ClassificationRepository.Get().ToList();
            //List<Releasability> releasabilities = _repositoryFacade.ReleasabilityRepository.Get().ToList();
            //int nationality = user.Nationality.Id;

            //var file = new File(string.Empty, docType.FileType, user);

            //Revision document = new Revision(string.Empty, 0, meeting, classifications.First(), releasabilities.First(),
            //    file);

            //Dictionary<int, int> configNumbers = new Dictionary<int, int>();


            //Nation nation = _repositoryFacade.UserRepository.Get()
            //    .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser))
            //    .Nationality;

            //if (docType.Tags.Contains("ConfigItem"))
            //{
            //    foreach (ConfigurationItem configItem in configItems)
            //    {
            //        ConfigurationItem item = configItem;

            //        var lastDoc = (from fr in _repositoryFacade.RevisionRepository.Get()
            //                       join cp in _repositoryFacade.DocumentRepository.Get<ChangeProposal>() on fr.DocumentId equals cp.Id
            //                       where cp.ConfigurationItemId.Equals(item.Id)
            //                       where fr.RevisionNumber.Equals(0)
            //                       select cp).OrderBy(cp => cp.Number);

            //        int dlcpNumber = lastDoc.Any() ? (lastDoc.Last().Number) : 0;

            //        configNumbers.Add(configItem.Id, dlcpNumber + 1);
            //    }
            //}

            //DocumentGenerationViewModel docGenerator = new DocumentGenerationViewModel
            //{
            //    Group = group,
            //    DocType = docType,
            //    Items = configItems,
            //    Meeting = meeting,
            //    Dnco = docOrdering,
            //    DocRelevancies = docRelevancies,
            //    Document = document,
            //    Classifications = classifications,
            //    Releasabilities = releasabilities,
            //    Nation = nation.Abbreviation
            //};

            //if (docType.Tags.Contains("ConfigItem"))
            //{
            //    docGenerator.ConfigNumbers = configNumbers;
            //}
            //else
            //{
            //    docGenerator.ConfigNumber = (from fr in _repositoryFacade.RevisionRepository.Get()
            //                                 join d in _repositoryFacade.DocumentRepository.Get() on fr.DocumentId equals d.Id
            //                                 where fr.MeetingId.Equals(meeting.Id)
            //                                 select d).Count(d => d.SourceId.Equals(nation.Id) && d.DocumentTypeId.Equals(docTypeId)) + 1;
            //}

            //if (Session["model"] != null)
            //    Session["model"] = docGenerator;
            //else
            //    Session.Add("model", docGenerator);

            //return View("NewDocument", docGenerator);
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets a view to create a new working paper document.
        /// </summary>
        /// <param name="id">The database ID of the group the working paper is for.</param>
        /// <returns>View containing a form to generate a new working paper.</returns>
        [HttpGet]
        [RequireUserInGroup("id")]
        [GroupSideBar("id")]
        public ActionResult NewWorkingPaper(int id)
        {
            var result = default(ActionResult);

            try
            {
                var model = PopulateNewWorkingInformationPaperViewModel(id, DocumentTypes.WorkingPaper);
                result = View("_NewWorkingPaperPartial", model);
            }
            catch (NoCurrentMeetingException)
            {
                var error = new ErrorAlertView
                {
                    Title = "No Current Meeting",
                    Message = "There is no active meeting for the current group."
                };
                result = error.ErrorViewResult;
            }

            return result;
        }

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

                var currentUser = SystemUser.GetCurrentUser(_membershipService, _profileService,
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

            var currentUser = SystemUser.GetCurrentUser(_membershipService, _profileService,
                GetRepository<User>(), GetRepository<Account>()).CmsUser;
            var configurationItem = GetRepository<ConfigurationItem>().Get(request.ConfigurationItemId);
            var currentMeeting = GetCurrentMeeting(configurationItem.Group);

            var existingMultiDocumentGroup = default(MultiDocumentGroup);
            if (request.MultiLinkId != null)
            {
                existingMultiDocumentGroup = GetRepository<MultiDocumentGroup>().Get((int)request.MultiLinkId);
            }

            var newCpNumber = GetChangeProposalDocumentNumber(request.Type, configurationItem, existingMultiDocumentGroup, currentUser,
                currentMeeting, NEW_CHANGE_PROPOSAL_NUMBER);

            result.Success = true;
            result.Values = newCpNumber;

            return Json(result);
        }

        private string GetChangeProposalDocumentNumber
            (ChangeProposalType type, ConfigurationItem configurationItem, MultiDocumentGroup existingMultiDocumentGroup, User user, Meeting meeting, int revision)
        {
            var documentRelevancy = GetDocumentRelevancyNumber(type, existingMultiDocumentGroup);
            var nextChangeProposalNumber = GetNextChangeProposalNumber(configurationItem);

            var documentNumber = string.Format("{0}-{1}-{2:D3}-{3}-{4}-M{5:D2}-R{6}",
                configurationItem.Group.DocumentPrefix,
                documentRelevancy,
                nextChangeProposalNumber,
                configurationItem.Abbreviation,
                user.GetParticipatingEntity().Abbreviation,
                meeting.Number,
                revision);

            return documentNumber;
        }

        private string GetDocumentRelevancyNumber(ChangeProposalType type, MultiDocumentGroup existingMultiDocumentGroup)
        {
            var documentRelevancyNumber = default(string);
            
            switch (type)
            {
                case ChangeProposalType.SingleLink:
                    documentRelevancyNumber = "SD";
                    break;
                case ChangeProposalType.MultiLink:
                    var multiLinkNumber = 1;
                    if (existingMultiDocumentGroup != null)
                    {
                        multiLinkNumber = existingMultiDocumentGroup.Number;
                    }
                    documentRelevancyNumber = string.Format("MD{0:D3}", multiLinkNumber);
                    break;
            }

            return documentRelevancyNumber;
        }

        private int GetNextChangeProposalNumber(ConfigurationItem configurationItem)
        {
            var nextChangeProposalNumber = 1;
            
            var highestChangeProposal = GetHighestChangeProposal(configurationItem);
            if (highestChangeProposal != null)
            {
                nextChangeProposalNumber = highestChangeProposal.Number + 1;
            }

            return nextChangeProposalNumber;
        }

        private ChangeProposal GetHighestChangeProposal(ConfigurationItem configurationItem)
        {
            var highestChangeProposal = GetRepository<ChangeProposal>()
                .Get(changeProposal => changeProposal.ConfigurationItem.Id == configurationItem.Id)
                .OrderByDescending(changeProposal => changeProposal.Number)
                .FirstOrDefault();

            return highestChangeProposal;
        }

        /// <summary>
        /// Gets a view to create a new information paper document.
        /// </summary>
        /// <param name="id">The database ID of the group the information paper is for.</param>
        /// <returns>View containing a form to generate a new information paper.</returns>
        [HttpGet]
        [RequireUserInGroup("id")]
        [GroupSideBar("id")]
        public ActionResult NewInformationPaper(int id)
        {
            var result = default(ActionResult);

            try
            {
                var model = PopulateNewWorkingInformationPaperViewModel(id, DocumentTypes.InformationPaper);
                result = View("_NewInformationPaperPartial", model);
            }
            catch (NoCurrentMeetingException)
            {
                var error = new ErrorAlertView
                {
                    Title = "No Current Meeting",
                    Message = "There is no active meeting for the current group."
                };
                result = error.ErrorViewResult;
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
                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), m_logger);

                var currentUser = SystemUser.GetCurrentUser(_membershipService, _profileService,
                    GetRepository<User>(), GetRepository<Account>()).CmsUser;
                var group = GetRepository<Group>().Get(model.GroupId);
                var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(group);
                var originator = currentUser.GetParticipatingEntity();

                var documentNumber = GetWorkingInformationPaperDocumentNumberPrefix(currentMeeting, DocumentTypes.InformationPaper, originator);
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
        public ActionResult NewChangeProposal(int id)
        {
            var result = default(ActionResult);

            try
            {
                var model = PopulateNewChangeProposalViewModel(id);
                result = View("_NewChangeProposalPartial", model);
            }
            catch (NoCurrentMeetingException)
            {
                var error = new ErrorAlertView
                {
                    Title = "No Current Meeting",
                    Message = "There is no active meeting for the current group."
                };
                result = error.ErrorViewResult;
            }

            return result;
        }

        /// <summary>
        /// Gets a view to create a new change proposal document.
        /// </summary>
        /// <returns>View containing a form to generate a new change proposal.</returns>
        [HttpPost]
        [RequireUserInGroup("id")]
        [GroupSideBar("id")]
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

                var currentUser = SystemUser.GetCurrentUser(_membershipService, _profileService,
                    GetRepository<User>(), GetRepository<Account>()).CmsUser;
                var configurationItem = GetRepository<ConfigurationItem>().Get(model.ConfigurationItemId);
                var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(configurationItem.Group);
                var existingMultiLink = default(MultiDocumentGroup);
                if (model.ExistingMultilinkId != null)
                {
                    existingMultiLink = GetRepository<MultiDocumentGroup>().Get((int)model.ExistingMultilinkId);
                }

                var documentNumber = GetChangeProposalDocumentNumber(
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
                    ConfigurationItemVersion = configurationItem.Name,
                    GroupAbbreviation = configurationItem.Group.DocumentPrefix,
                    CoordinatedImplementation = model.Cir
                };

                var changeProposalCreator = DocumentFactory.GetChangeProposalDocumentCreator(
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

            var currentUser = SystemUser.GetCurrentUser(_membershipService, _profileService,
                GetRepository<User>(), GetRepository<Account>()).CmsUser;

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
                //DocumentNumberPrefix = GetWorkingInformationPaperDocumentNumberPrefix(currentMeeting, documentType, currentUser.GetParticipatingEntity())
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

            var currentUser = SystemUser.GetCurrentUser(_membershipService, _profileService,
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
            var jsonContainer = new JsonContainer();

            try
            {
                jsonContainer.Values = GetRepository<ConfigurationItemEdition>()
                    .Get(edition => edition.ConfigurationItem.Id == configurationItemId)
                    .Select(edition => new { edition.Id, edition.Name });
                jsonContainer.Success = true;
            }
            catch(Exception ex)
            {
                m_logger.Fatal(ex.Message + Environment.NewLine + ex.StackTrace);
                jsonContainer.Success = false;
                jsonContainer.ErrorMessage = "An unknown error has occurred.";
            }

            return Json(jsonContainer);
        }

        /// <summary>
        /// update the document name
        /// </summary>
        /// <param name="newSelection"></param>
        /// <param name="objectType"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UpdateDocumentName(string newSelection,string objectType)
        {
            var returnModel = (DocumentGenerationViewModel)Session["model"];
            switch (objectType)
            {
                case "ConfigItem":
                    int id = returnModel.Items.First(ci => ci.Abbreviation.Equals(newSelection)).Id;
                    returnModel.ConfigNumber = returnModel.ConfigNumbers[id];
                    returnModel.Item = returnModel.Items.First(i=>i.Id.Equals(id));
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
                    returnModel.MlNumber = string.IsNullOrEmpty(newSelection) ? (int?) null : Int32.Parse(newSelection);
                    break;
            }
            if (Session["model"] != null)
                Session["model"] = returnModel;
            else
                Session.Add("model", returnModel);

            return Json(returnModel.ConfigNumber);
        }

        /// <summary>
        /// creates the new Document File and inserts the information into the database
        /// </summary>
        /// <param name="docNumber">The Number of the Document generated from the user inputs</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CreateDocument(string docNumber)
        {
            //DocumentGenerationViewModel model = (DocumentGenerationViewModel) Session["model"];
            //model.DocType = _repositoryFacade.DocumentTypeRepository.Get(model.DocType.Id);
            //model.DocNumber = GenerateDocumentNumber(model);
            //model.DocType = _repositoryFacade.DocumentTypeRepository.Get(model.DocType.Id);
            //model.Title = model.Title ?? string.Empty;
            //string result = LocalAndSharePointFileManager.Success;
            //ActionResult view=Json(Url.Action("Index","Documents",new{groupId= model.Group.Id}));
            //int id=0;
            //if (ModelState.IsValid)
            //{
            //    try
            //    {
            //        result=GenerateDocument(model,out id);
            //        view = Json(Url.Action("CheckedOutDocument", "Documents", new { documentId = id, uploaded = false }));
            //    }
            //    catch (Exception ex)
            //    {
            //        view = null;
            //        ModelState.AddModelError("",ex.Message);
            //    }
            //}

            //if (!result.Equals(LocalAndSharePointFileManager.Success) && id!=0)
            //    view = Json(result.Equals(LocalAndSharePointFileManager.Success) ? "Could not create Document" : result);

            //return view;
            throw new NotImplementedException();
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
            StringBuilder returnMessage= new StringBuilder();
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
        /// generate the document
        /// </summary>
        /// <param name="model"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private string GenerateDocument(DocumentGenerationViewModel model, out int id)
        {
            //User user = _repositoryFacade.UserRepository.Get()
            //    .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));

            //File file = new File(model.Title,model.DocType.FileType,user,DateTime.UtcNow);
            
            //Revision revision = new Revision(model.Title,model.Document.RevisionNumber,model.Meeting, model.Classification, model.Releasability,file)
            //{
            //    Document = new Document(model.DocType.Id,model.Document.Document.SourceId),
            //};
            
            //id = 0;
            //Dictionary<string,string> metaTags = GenerateMetaTags(model, revision);
            //string result = LocalAndSharePointFileManager.NewDocument(revision, metaTags, model.Group.Name,model.DocType,(Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], m_logger);
            //if (result.Equals(LocalAndSharePointFileManager.Success))
            //{
            //    int? itemId = model.Item!=null?(int?)model.Item.Id:null;
            //    id=SaveDocumentToDatabase(revision,model.DocumentLink,model.DocRelevancy,model.MlNumber,itemId);
            //}
            //return result;
            throw new NotImplementedException();
        }

        /// <summary>
        /// save the document details to the DB
        /// </summary>
        /// <param name="file"></param>
        /// <param name="documentLink"></param>
        /// <param name="docRelevancy"></param>
        /// <param name="currentMl"></param>
        /// <param name="configItemId"></param>
        private int SaveDocumentToDatabase(Revision file,List<Revision> documentLink,string docRelevancy,int? currentMl,int? configItemId)
        {
                //file.Document.DocType = _repositoryFacade.DocumentTypeRepository.Get(file.Document.DocTypeId);
            
            //if (file.DocumentId == 0)
            //{
            //    file.Document.DocumentType = _repositoryFacade.DocTypeRepository.Get(file.Document.DocumentTypeId);
            //    if (file.Document.DocumentType.Abbreviation.Equals("CP"))
            //    {
            //        var previousCps = _repositoryFacade.DocumentRepository.Get<ChangeProposal>().Where(c=>c.ConfigurationItemId.Equals(configItemId)).ToList();

            //        int cpNumber = (previousCps.Any() ? previousCps.Last().Number : 0) + 1;
            //        int ci = configItemId ?? 0;
            //        ChangeProposal cp = new ChangeProposal(ci, cpNumber, file.Document.DocumentTypeId, file.Document.SourceId);

            //        if (docRelevancy.Equals(DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(DocumentRelevancy.MultipleDocument)))
            //        {
            //            int mlNumber;
            //            if (currentMl != null)
            //            {
            //                mlNumber = (int) currentMl;
            //            }
            //            else
            //            {
            //                //mlNumber = _repositoryFacade.DocumentRepository.Get<MultiDocumentGroup>().OrderBy(mld => mld.GroupNumber)
            //                //        .Last().GroupNumber + 1;
            //            }
            //            //cp = new MultiDocumentGroup(mlNumber, cp.ConfigurationItemId, cp.Number,
            //            //    cp.DocumentTypeId, cp.OriginatorId);
            //            //_repositoryFacade.DocumentRepository.Save(cp);
            //            //file.DocumentId=cp.Id;
            //        }
            //        else
            //        {
            //            _repositoryFacade.DocumentRepository.Save(cp);
            //            file.DocumentId=cp.Id;
            //        }
            //        MovementHistory mh = new MovementHistory(cp.Id, _repositoryFacade.MovementRepository.Get().First(mr => mr.Name.Equals("B")).Id, file.MeetingId);
            //        _repositoryFacade.MovementHistoryRepository.Save(mh);
            //    }
            //    else if (file.Document.DocumentType.Abbreviation.Equals("C") && documentLink != null)
            //    {
            //        int changePropId = documentLink.First().DocumentId;
            //        var csdocument = new CommentSheet(false, changePropId, file.Document.SourceId, file.Document.DocumentTypeId);
            //        _repositoryFacade.DocumentRepository.Save(csdocument);
            //        file.DocumentId=csdocument.Id;
            //    }
            //    else
            //    {
            //        var document = new Document(file.Document.DocumentTypeId, file.Document.SourceId);
            //        _repositoryFacade.DocumentRepository.Save(document);
            //        file.DocumentId = document.Id;
            //    }
            //}
            //file.Document = null;
            //_repositoryFacade.RevisionRepository.Save(file);

            //return file.Id;
            throw new NotImplementedException();
        }

        /// <summary>
        /// generate the meta data for passing into the document
        /// </summary>
        /// <param name="model"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        private Dictionary<string, string> GenerateMetaTags(DocumentGenerationViewModel model, Revision file)
        {
            //Dictionary<string, string> metaTags = new Dictionary<string, string>();

            //foreach (string tag in model.DocType.ParagraphTags)
            //{
            //    string value = "";
            //    StringBuilder builder;
            //    switch (tag)
            //    {
            //        case "Title":
            //            value = model.Title;
            //            break;
            //        case "Group":
            //            value = model.Group.DocumentPrefix;
            //            break;
            //        case "Classification2":
            //        case "Classification":
            //            value = model.Classification.Name;
            //            break;
            //        case "Releasability":
            //            value = model.Releasability.Name;
            //            break;
            //        case "GroupId":
            //            value = model.Group.Id.ToString(CultureInfo.InvariantCulture);
            //            break;
            //        case "Revisions":
            //            builder = new StringBuilder();
            //            _repositoryFacade.RevisionRepository.Get().Where(fr => fr.DocumentId.Equals(file.DocumentId))
            //                .Select(fr => fr.RevisionNumber).ForEach(r => builder.AppendLine("R" + r));
            //            value = builder.ToString();
            //            break;
            //        case "ConfigItem":
            //            value = model.Item.Name;
            //            break;
            //        case "DocNumber":
            //            value = model.DocNumber;
            //            break;
            //        case "RelatedDocs":
            //            builder = new StringBuilder();
            //            model.DocumentLink.ForEach(dl=> builder.AppendLine(dl.File.Name.Replace(model.DocType.FileType.FileExtension,"")));
            //            value = builder.ToString();
            //            break;
            //        case "Date":
            //            value = DateTime.UtcNow.ToShortDateString();
            //            break;
            //    }
            //    metaTags.Add(tag, value);
            //}
            //return metaTags;
            throw new NotImplementedException();
        }

        /// <summary>
        /// generate the document number
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private static string GenerateDocumentNumber(DocumentGenerationViewModel model)
        {
            Dictionary<string,string> components = new Dictionary<string, string>();

            foreach (string component in model.Dnco)
            {
                switch (component)
                {
                    case"Group":
                        components.Add(component,model.Group.DocumentPrefix);
                        break;
                    case"Nation":
                        components.Add(component,model.Nation);
                        break;
                    case"Meeting":
                        components.Add(component,"M"+model.Meeting.Number);
                        break;
                    case "Revision":
                        components.Add(component,"R"+model.Document.RevisionNumber);
                        break;
                    case "ConfigurationItem":
                        components.Add(component,model.Item.Abbreviation);
                        break;
                    case "Number":
                        components.Add(component,model.ConfigNumber.ToString(CultureInfo.InvariantCulture));
                        break;
                    case "Title":
                        components.Add(component,model.Title);
                        break;
                    case "Relevancy":
                        components.Add(component,model.DocRelevancy+model.MlNumber);
                        break;
                    case "CPNumber":
                        //components.Add(component,model.DocumentLink.First().File.Name.Replace(model.DocType.FileType.FileExtension,""));
                        break;                   
                }
            }
            return DocumentNumberGenerator.BuildDocNumberString(model.Dnco,components);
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

    }
}