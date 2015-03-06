using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using Antlr.Runtime.Tree;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Ninject;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Domain.Services.MembershipService;

namespace Nato.Cms.App.Web.Controllers
{
    public class DocumentGenerationController : Controller
    {
        /// <summary>
        /// private vars for connecting to the repositories
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade;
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
        public DocumentGenerationController(RepositoryFacade repositoryFacade,IMembershipService membershipService,IProfileService profileService, ILogger logger)
        {
            _repositoryFacade = repositoryFacade;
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
            User user = _repositoryFacade.UserRepository.Get()
                .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));
            var userAccount = _repositoryFacade.AccountRepository.Get().Where(ua => ua.User.Equals(user));

            GenerateDocumentViewModel model = new GenerateDocumentViewModel
            {
                Groups = userAccount.Select(ua => ua.Group).ToList(),
            };

            return View(model);
        }

        [GroupSideBar("groupId")]
        public ActionResult DocumentTypeChooser(int groupId)
        {
            GenerateDocumentViewModel model = new GenerateDocumentViewModel
            {
                DocumentTypes = _repositoryFacade.DocTypeRepository.Get().ToList(),
                Id = groupId,
                Groups = new List<Group> { _repositoryFacade.GroupRepository.Get(groupId) },
            };

            return View(model);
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
            User user = SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser;
            Group group = _repositoryFacade.GroupRepository.Get(groupId);
            List<ConfigurationItem> configItems = _repositoryFacade.ConfigItemRepository.Get().Where(c => !c.Id.Equals(0) && c.GroupId.Equals(groupId)).ToList();

            if (!configItems.Any())
            {
                string error = string.Format("No Configuration Items available");
                if (Session["error"] != null)
                    Session["error"] = error;
                else
                    Session.Add("error", error);

                return RedirectToAction("Error", "Home");
            }

            List<Meeting> meetings = _repositoryFacade.MeetingRepository.Get(group).ToList();

            if (!meetings.Any() || !meetings.Any(m => (DateTime.Compare(m.End, DateTime.UtcNow) >= 0)))
            {
                string error = string.Format("No Meetings Available for group {0}", group.Name);
                if (Session["error"] != null)
                    Session["error"] = error;
                else
                    Session.Add("error", error);

                return RedirectToAction("Error", "Home");
            }
            Meeting meeting = meetings.First(m => (0 <= DateTime.Compare(m.End, DateTime.UtcNow)));

            DocumentType docType = _repositoryFacade.DocTypeRepository.Get().First(dt => dt.Id.Equals(docTypeId));
            List<string> docOrdering = docType.DocNumberOrder.OrderList;
            List<string> documentRelevancies = Enum.GetNames(typeof(DocumentRelevancy)).ToList();
            Dictionary<string, string> docRelevancies = new Dictionary<string, string>();
            documentRelevancies.ForEach(r => docRelevancies.Add(r, DocumentRelevancyAbbreviations
                .GetDocumentRelevancyAbbreviations((DocumentRelevancy)Enum.Parse(typeof(DocumentRelevancy), r))));
            List<Classification> classifications = _repositoryFacade.ClassificationRepository.Get().ToList();
            List<Releasability> releasabilities = _repositoryFacade.ReleasabilityRepository.Get().ToList();
            int nationality = user.Nationality.Id;
            FileRevision document = new FileRevision(meeting.Id, classifications.First().Id, releasabilities.First().Id, revision, "", 0, "", 1, user.Id) { Document = new Document(docTypeId, nationality) };

            Dictionary<int, int> configNumbers = new Dictionary<int, int>();


            Nation nation = _repositoryFacade.UserRepository.Get()
                .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser))
                .Nationality;

            if (docType.Tags.Contains("ConfigItem"))
            {
                foreach (ConfigurationItem configItem in configItems)
                {
                    ConfigurationItem item = configItem;

                    var lastDoc = (from fr in _repositoryFacade.FileBaseRepository.Get<FileRevision>()
                                   join cp in _repositoryFacade.DocumentRepository.Get<ChangeProposal>() on fr.DocumentId equals cp.Id
                                   where cp.ConfigItemId.Equals(item.Id)
                                   where fr.RevisionNumber.Equals(0)
                                   select cp).OrderBy(cp => cp.ChangeProposalNumber);

                    int dlcpNumber = lastDoc.Any() ? (lastDoc.Last().ChangeProposalNumber) : 0;

                    configNumbers.Add(configItem.Id, dlcpNumber + 1);
                }
            }

            DocumentGenerationViewModel docGenerator = new DocumentGenerationViewModel
            {
                Group = group,
                DocType = docType,
                Items = configItems,
                Meeting = meeting,
                Dnco = docOrdering,
                DocRelevancies = docRelevancies,
                Document = document,
                Classifications = classifications,
                Releasabilities = releasabilities,
                Nation = nation.Abbreviation
            };

            if (docType.Tags.Contains("ConfigItem"))
            {
                docGenerator.ConfigNumbers = configNumbers;
            }
            else
            {
                docGenerator.ConfigNumber = (from fr in _repositoryFacade.FileBaseRepository.Get<FileRevision>()
                                             join d in _repositoryFacade.DocumentRepository.Get() on fr.DocumentId equals d.Id
                                             where fr.MeetingId.Equals(meeting.Id)
                                             select d).Count(d => d.OriginatorId.Equals(nation.Id) && d.DocTypeId.Equals(docTypeId)) + 1;
            }

            if (Session["model"] != null)
                Session["model"] = docGenerator;
            else
                Session.Add("model", docGenerator);

            return View("NewDocument", docGenerator);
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
            return View("_NewWorkingPaperPartial", PopulateNewWorkingPaperViewModel(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireUserInGroup("GroupId")]
        [GroupSideBar("GroupId")]
        public ActionResult NewWorkingPaper(NewWorkingPaperViewModel model)
        {
            //var result = default(ActionResult);

            return View("_NewWorkingPaperPartial", PopulateNewWorkingPaperViewModel(model));
        }

        /// <summary>
        /// Populates the NewWorkingPaperViewModel with data needed by the view.
        /// </summary>
        /// <param name="groupId">The ID of the group the view is for.</param>
        /// <returns>View model with data populated.</returns>
        private NewWorkingPaperViewModel PopulateNewWorkingPaperViewModel(int groupId)
        {
            var model = new NewWorkingPaperViewModel
            {
                GroupId = groupId
            };

            return PopulateNewWorkingPaperViewModel(model);
        }
        
        /// <summary>
        /// Populates the NewWorkingPaperViewModel with data needed by the view.
        /// </summary>
        /// <param name="model">Existing view model to populate.</param>
        /// <returns>View model with data populated.</returns>
        private NewWorkingPaperViewModel PopulateNewWorkingPaperViewModel(NewWorkingPaperViewModel model)
        {
            var group = _repositoryFacade.GroupRepository.Get(model.GroupId);

            var currentUser = SystemUser.GetCurrentUser(_membershipService, _profileService,
                _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser;

            var currentMeeting = _repositoryFacade.MeetingRepository.GetCurrentMeetingForGroup(group);

            var populatedModel = new NewWorkingPaperViewModel
            {
                Classifications = GetClassificationsSelectList(),
                Releasabilities = GetReleasabilitiesSelectList(),
                GroupId = group.Id,
                GroupName = group.Name,
                DocumentNumberPrefix = GetWorkingPaperDocumentNumberPrefix(currentMeeting, currentUser.GetParticipatingEntity())
            };

            return populatedModel;
        }

        /// <summary>
        /// Gets a SelectList of classifications ordered by name.
        /// </summary>
        /// <returns>SelectList of classifications ordered by name.</returns>
        private SelectList GetClassificationsSelectList()
        {
            var classificationsList = new SelectList(_repositoryFacade.ClassificationRepository.Get()
                .OrderBy(classification => classification.Name), "Id", "Name");
            return classificationsList;
        }

        /// <summary>
        /// Gets a SelectList of releasabilities ordered by name.
        /// </summary>
        /// <returns>SelectList of releasabilities ordered by name.</returns>
        private SelectList GetReleasabilitiesSelectList()
        {
            var releasabilitiesList = new SelectList(_repositoryFacade.ReleasabilityRepository.Get()
                .OrderBy(releasability => releasability.Name), "Id", "Name");
            return releasabilitiesList;
        }

        /// <summary>
        /// Gets the next working paper document number for the passed parameters.
        /// Does not return the title of the document.
        /// </summary>
        /// <param name="meeting">The meeting the working paper is for.</param>
        /// <param name="entity">The entity the working paper belongs to.</param>
        /// <returns>First part of the working paper document number (e.g. TDL-GBR-M01-WP01-).</returns>
        private string GetWorkingPaperDocumentNumberPrefix(Meeting meeting, DocumentOwner entity)
        {
            var nextWorkingPaperNumber = GetNextWorkingPaperNumber(meeting, entity);

            var documentNumberPrefix = string.Format("{0}-{1}-M{2:00}-WP{3:00}-",
                meeting.Group.DocumentPrefix,
                entity.Abbreviation,
                meeting.Number,
                nextWorkingPaperNumber);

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
            var workingPaperDocumentType =
                _repositoryFacade.DocTypeRepository.Get(docType => docType.Name == "WorkingPaper").First();

            var currentWpCount = _repositoryFacade.DocumentRepository.Get(document =>
                    document.DocType.Id == workingPaperDocumentType.Id
                    && document.Source.Id == owner.Id
                    && document.Revisions.Count(revision => revision.Meeting.Id == meeting.Id && revision.RevisionNumber==0)>0)
                .Count();

            return currentWpCount + 1;
        }

        /// <summary>
        /// Gets file revisions and their documents joined.
        /// </summary>
        /// <returns>Enumerable of object containing a file revision & the associated document.</returns>
        private IEnumerable<JoinedDocumentFileRevision> GetJoinedDocumentFileRevision()
        {
            return _repositoryFacade.FileBaseRepository.Get<FileRevision>()
                .Join(_repositoryFacade.DocumentRepository.Get(), revision => revision.DocumentId,
                    document => document.Id,
                    (fileRevision, document) => new JoinedDocumentFileRevision(fileRevision, document));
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
            DocumentGenerationViewModel model = (DocumentGenerationViewModel) Session["model"];
            model.DocType = _repositoryFacade.DocTypeRepository.Get(model.DocType.Id);
            model.DocNumber = GenerateDocumentNumber(model);
            model.DocType = _repositoryFacade.DocTypeRepository.Get(model.DocType.Id);
            model.Title = model.Title ?? string.Empty;
            string result = LocalAndSharePointFileManager.Success;
            ActionResult view=Json(Url.Action("Index","Documents",new{groupId= model.Group.Id}));
            int id=0;
            if (ModelState.IsValid)
            {
                try
                {
                    result=GenerateDocument(model,out id);
                    view = Json(Url.Action("CheckedOutDocument", "Documents", new { documentId = id, uploaded = false }));
                }
                catch (Exception ex)
                {
                    view = null;
                    ModelState.AddModelError("",ex.Message);
                }
            }

            if (!result.Equals(LocalAndSharePointFileManager.Success) && id!=0)
                view = Json(result.Equals(LocalAndSharePointFileManager.Success) ? "Could not create Document" : result);

            return view;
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
            User user = _repositoryFacade.UserRepository.Get()
                .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));

            FileRevision oldRevision = _repositoryFacade.FileBaseRepository.Get<FileRevision>(docId);
            Group group = _repositoryFacade.MeetingRepository.Get(oldRevision.MeetingId).Group;
            Meeting meeting = GetCurrentMeeting(group);
            int newRevision = oldRevision.RevisionNumber + 1;
            int? mlId = null;
            
            string newName = oldRevision.Name.Substring(0, oldRevision.Name.LastIndexOf("-", StringComparison.Ordinal)) + "-R" + newRevision;

            FileRevision newFile = new FileRevision(meeting.Id, oldRevision.ClassificationId, oldRevision.ReleasabilityId, newRevision, 
                oldRevision.Title, oldRevision.DocumentId,newName, oldRevision.Document.DocType.FileTypeId,user.Id)
            {
                Document = new Document(oldRevision.Document.DocTypeId,oldRevision.Document.OriginatorId,oldRevision.DocumentId)
            };

            DocumentType docType = _repositoryFacade.DocTypeRepository.Get(oldRevision.Document.DocTypeId);

            ChangeProposal changeProp = _repositoryFacade.DocumentRepository.Get<ChangeProposal>(oldRevision.DocumentId);

            DocumentGenerationViewModel model = new DocumentGenerationViewModel
            {
                Classification = _repositoryFacade.ClassificationRepository.Get(oldRevision.ClassificationId),
                Releasability = _repositoryFacade.ReleasabilityRepository.Get(oldRevision.ReleasabilityId),
                Group = group,
                Document = newFile,
                DocType = docType,
                Title = oldRevision.Title,
                Dnco =docType.DocNumberOrder.OrderList,
                Meeting = oldRevision.Meeting,
                DocRelevancy = DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(DocumentRelevancy.SingleDocument)
            };

            if (changeProp != null)
            {
                model.Item = changeProp.ConfigItem;
                model.ConfigNumber = changeProp.ConfigItemId;
           
                var multiDoc = _repositoryFacade.DocumentRepository.Get<MultiLinkDocument>().Where(ml => ml.Id.Equals(oldRevision.DocumentId)).ToList();
                if (multiDoc.Any())
                {
                    model.DocRelevancy = DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(DocumentRelevancy.MultipleDocument);
                    mlId = multiDoc.First().MlNumber;
                    List<int> docIds =_repositoryFacade.DocumentRepository.Get<MultiLinkDocument>().Where(mdl => mdl.MlNumber.Equals(mlId))
                            .Select(mld => mld.Id).ToList();
                    model.DocumentLink = _repositoryFacade.FileBaseRepository.Get<FileRevision>().Where(fr => docIds.Contains(fr.Id)).ToList();
                }
            }
            
            model.DocNumber = GenerateDocumentNumber(model);
            ActionResult view = Json(Url.Action("Index", "Documents", new { groupId = model.Group.Id }));
            string result = LocalAndSharePointFileManager.Success;
            try
            {
                Dictionary<string, string> metaTags = GenerateMetaTags(model, newFile);
                result = LocalAndSharePointFileManager.NewDocument(newFile, metaTags, group.Name,model.DocType,(Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], m_logger);
                if (result.Equals(LocalAndSharePointFileManager.Success))
                {
                    int id = SaveDocumentToDatabase(newFile, model.DocumentLink, model.DocRelevancy, mlId,model.Item.Id);
                    view = Json(Url.Action("CheckedOutDocument", "Documents", new {documentId = id, uploaded = false}));
                }
            }
            catch (Exception ex)
            {
                view = null;
                ModelState.AddModelError("", ex.Message);
            }

            if (!result.Equals(LocalAndSharePointFileManager.Success))
                view = Json(result);

            return view;
        }

        /// <summary>
        /// create new commment sheet
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        public ActionResult NewCommentSheet(int docId)
        {
            User user = _repositoryFacade.UserRepository.Get()
                .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));

            FileRevision mainDoc = _repositoryFacade.FileBaseRepository.Get<FileRevision>(docId);
            DocumentType docType = _repositoryFacade.DocTypeRepository.Get().First(dt => dt.Abbreviation.Equals("C"));
            Meeting meeting = GetCurrentMeeting(mainDoc.Meeting.Group);
            string nation = user.Nationality.Abbreviation;
            List<ConfigurationItem> configItems = _repositoryFacade.ConfigItemRepository.Get().ToList();
            List<Classification> classifications = _repositoryFacade.ClassificationRepository.Get().ToList();
            List<Releasability> releasabilities = _repositoryFacade.ReleasabilityRepository.Get().ToList();

            DocumentGenerationViewModel model = new DocumentGenerationViewModel
            {
                Classifications = classifications,
                Classification = classifications.First(),
                Items = configItems,
                Item = configItems.First(),
                Nation = nation,
                Meeting = meeting,
                DocumentLink = new List<FileRevision> { mainDoc },
                Dnco = docType.DocNumberOrder.OrderList,
                Releasabilities = releasabilities,
                Releasability = releasabilities.First(),
                Document = new FileRevision(meeting.Id, 0, 0, 0, string.Empty,0,string.Empty,docType.FileTypeId, user.Id)
                {
                    Document = new Document(docType.Id,user.Nationality.Id)
                },
                DocType = docType,
                Group = mainDoc.Meeting.Group,
                Title = mainDoc.Title,
            };

            if (Session["model"] != null)
                Session["model"] = model;
            else
                Session.Add("model", model);

            return View("NewDocument", model);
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
            User user = _repositoryFacade.UserRepository.Get()
                .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));

            FileRevision file = new FileRevision(model.Meeting.Id, model.Classification.Id, model.Releasability.Id,
                model.Document.RevisionNumber, model.Title, model.Document.DocumentId, model.DocNumber, model.DocType.FileTypeId, user.Id)
            {
                Document = new Document(model.DocType.Id,model.Document.Document.OriginatorId),
                FileType = model.DocType.FileType
            };
            
            id = 0;
            Dictionary<string,string> metaTags = GenerateMetaTags(model, file);
            string result = LocalAndSharePointFileManager.NewDocument(file, metaTags, model.Group.Name,model.DocType,(Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], m_logger);
            if (result.Equals(LocalAndSharePointFileManager.Success))
            {
                int? itemId = model.Item!=null?(int?)model.Item.Id:null;
                id=SaveDocumentToDatabase(file,model.DocumentLink,model.DocRelevancy,model.MlNumber,itemId);
            }
            return result;
        }

        /// <summary>
        /// save the document details to the DB
        /// </summary>
        /// <param name="file"></param>
        /// <param name="documentLink"></param>
        /// <param name="docRelevancy"></param>
        /// <param name="currentMl"></param>
        /// <param name="configItemId"></param>
        private int SaveDocumentToDatabase(FileRevision file,List<FileRevision> documentLink,string docRelevancy,int? currentMl,int? configItemId)
        {
            if (file.DocumentId == 0)
            {
                file.Document.DocType = _repositoryFacade.DocTypeRepository.Get(file.Document.DocTypeId);
                if (file.Document.DocType.Abbreviation.Equals("CP"))
                {
                    var previousCps = _repositoryFacade.DocumentRepository.Get<ChangeProposal>().Where(c=>c.ConfigItemId.Equals(configItemId)).ToList();

                    int cpNumber = (previousCps.Any() ? previousCps.Last().ChangeProposalNumber : 0) + 1;
                    int ci = configItemId ?? 0;
                    ChangeProposal cp = new ChangeProposal(ci, cpNumber, file.Document.DocTypeId, file.Document.OriginatorId);

                    if (docRelevancy.Equals(DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(DocumentRelevancy.MultipleDocument)))
                    {
                        int mlNumber;
                        if (currentMl != null)
                        {
                            mlNumber = (int) currentMl;
                        }
                        else
                        {
                            mlNumber = _repositoryFacade.DocumentRepository.Get<MultiLinkDocument>().OrderBy(mld => mld.MlNumber)
                                    .Last().MlNumber + 1;
                        }
                        cp = new MultiLinkDocument(mlNumber, cp.ConfigItemId, cp.ChangeProposalNumber,
                            cp.DocTypeId, cp.OriginatorId);
                        _repositoryFacade.DocumentRepository.Save(cp);
                        file.SetDocId(cp.Id);
                    }
                    else
                    {
                        _repositoryFacade.DocumentRepository.Save(cp);
                        file.SetDocId(cp.Id);
                    }
                    MovementHistory mh = new MovementHistory(cp.Id, _repositoryFacade.MovementRepository.Get().First(mr => mr.Name.Equals("B")).Id, file.MeetingId);
                    _repositoryFacade.MovementHistoryRepository.Save(mh);
                }
                else if (file.Document.DocType.Abbreviation.Equals("C") && documentLink != null)
                {
                    int changePropId = documentLink.First().DocumentId;
                    var csdocument = new CommentSheet(false, changePropId, file.Document.OriginatorId, file.Document.DocTypeId);
                    _repositoryFacade.DocumentRepository.Save(csdocument);
                    file.SetDocId(csdocument.Id);
                }
                else
                {
                    var document = new Document(file.Document.DocTypeId, file.Document.OriginatorId);
                    _repositoryFacade.DocumentRepository.Save(document);
                    file.SetDocId(document.Id);
                }
            }
            file.Document = null;
            _repositoryFacade.FileBaseRepository.Save(file);

            return file.Id;
        }

        /// <summary>
        /// generate the meta data for passing into the document
        /// </summary>
        /// <param name="model"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        private Dictionary<string, string> GenerateMetaTags(DocumentGenerationViewModel model, FileRevision file)
        {
            Dictionary<string, string> metaTags = new Dictionary<string, string>();

            foreach (string tag in model.DocType.ParagraphTags)
            {
                string value = "";
                StringBuilder builder;
                switch (tag)
                {
                    case "Title":
                        value = model.Title;
                        break;
                    case "Group":
                        value = model.Group.DocumentPrefix;
                        break;
                    case "Classification2":
                    case "Classification":
                        value = model.Classification.Name;
                        break;
                    case "Releasability":
                        value = model.Releasability.Name;
                        break;
                    case "GroupId":
                        value = model.Group.Id.ToString(CultureInfo.InvariantCulture);
                        break;
                    case "Revisions":
                        builder = new StringBuilder();
                        _repositoryFacade.FileBaseRepository.Get<FileRevision>().Where(fr => fr.DocumentId.Equals(file.DocumentId))
                            .Select(fr => fr.RevisionNumber).ForEach(r => builder.AppendLine("R" + r));
                        value = builder.ToString();
                        break;
                    case "ConfigItem":
                        value = model.Item.Name;
                        break;
                    case "DocNumber":
                        value = model.DocNumber;
                        break;
                    case "RelatedDocs":
                        builder = new StringBuilder();
                        model.DocumentLink.ForEach(dl=> builder.AppendLine(dl.Name.Replace(model.DocType.FileType.FileExtension,"")));
                        value = builder.ToString();
                        break;
                    case "Date":
                        value = DateTime.UtcNow.ToShortDateString();
                        break;
                }
                metaTags.Add(tag, value);
            }
            return metaTags;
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
                        components.Add(component,model.DocumentLink.First().Name.Replace(model.DocType.FileType.FileExtension,""));
                        break;
                    case "DocType":
                        components.Add(component,model.DocType.Abbreviation);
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
            return _repositoryFacade.MeetingRepository.Get(group).First(m => (0 <= DateTime.Compare(m.End, DateTime.UtcNow)));
        }

    }
}