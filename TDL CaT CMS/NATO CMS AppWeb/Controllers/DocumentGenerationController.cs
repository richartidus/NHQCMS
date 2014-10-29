using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using WebGrease.Css.Extensions;
using Group = Nato.Cms.Models.Domain.Group;

namespace Nato.Cms.App.Web.Controllers
{
    public class DocumentGenerationController : Controller
    {
        /// <summary>
        /// private vars for connecting to the repositories
        /// </summary>
        private readonly IGroupRepository _groupRepository = default (IGroupRepository);
        private readonly IConfigurationItemRepository _configRepository = default(IConfigurationItemRepository);
        private readonly IMeetingRepository _meetingRepository = default(IMeetingRepository);
        private readonly IDocumentNumberComponentOrderingRepository _dncoRepository = default(IDocumentNumberComponentOrderingRepository);
        private readonly IDocumentTypeRepository _docTypeRepository = default(IDocumentTypeRepository);
        private readonly IDocumentFileRepository _docFileRepository = default (IDocumentFileRepository);
        private readonly IClassificationRepository _classificationRepository = default (IClassificationRepository);
        private readonly IReleasabilityRepository _releasabilityRepository = default (IReleasabilityRepository);
        private readonly IUserRepository _userRepository = default(IUserRepository);
        private readonly IChangeProposalRepository _changeProposalRepository = default (IChangeProposalRepository);
        private readonly IMovementHistoryRepository _movementHistoryRepository = default (IMovementHistoryRepository);
        private readonly IMovementRepository _movementRepository = default (IMovementRepository);
        private readonly IRevisionHistoryRepository _revisionHistoryRepository = default (IRevisionHistoryRepository);

        /// <summary>
        /// private vars for Revision history storage
        /// </summary>
        private int _originalDocumentId=0;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="grpRepo"></param>
        /// <param name="meetRepo"></param>
        /// <param name="docFileRepository"></param>
        /// <param name="classificationRepository"></param>
        /// <param name="dncoRepo"></param>
        /// <param name="configRepo"></param>
        /// <param name="docTypeRepository"></param>
        /// <param name="releasabilityRepository"></param>
        /// <param name="userRepository"></param>
        /// <param name="changeProposalRepository"></param>
        /// <param name="movementHistoryRepository"></param>
        /// <param name="movementRepository"></param>
        /// <param name="revisionHistoryRepository"></param>
        public DocumentGenerationController(IGroupRepository grpRepo, IMeetingRepository meetRepo, IDocumentFileRepository docFileRepository, IClassificationRepository classificationRepository,
            IDocumentNumberComponentOrderingRepository dncoRepo, IConfigurationItemRepository configRepo, IDocumentTypeRepository docTypeRepository, IReleasabilityRepository releasabilityRepository,
            IUserRepository userRepository,IChangeProposalRepository changeProposalRepository,IMovementHistoryRepository movementHistoryRepository, IMovementRepository movementRepository,
            IRevisionHistoryRepository revisionHistoryRepository)
        {
            _configRepository = configRepo;
            _meetingRepository = meetRepo;
            _dncoRepository = dncoRepo;
            _groupRepository = grpRepo;
            _docTypeRepository = docTypeRepository;
            _docFileRepository = docFileRepository;
            _classificationRepository = classificationRepository;
            _releasabilityRepository = releasabilityRepository;
            _userRepository = userRepository;
            _changeProposalRepository = changeProposalRepository;
            _movementHistoryRepository = movementHistoryRepository;
            _movementRepository = movementRepository;
            _revisionHistoryRepository = revisionHistoryRepository;
        }

        /// <summary>
        /// Action for starting the Document Generation process, collects basic info to aid wih Document Number Generation
        /// </summary>
        /// <param name="docTypeId">get the type of the Document to be generated</param>
        /// <param name="groupId"></param>
        /// <param name="revision"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult NewDocument(int docTypeId,int groupId, int revision)
        {
            SharePointHelper sharePointHelper = new SharePointHelper((Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
            Group group = _groupRepository.Get(groupId);
            List<ConfigurationItem> configItems = _configRepository.Get().Select(ci => ci).ToList();

            if (!configItems.Any())
            {
                string error = string.Format("No Configuration Items available");
                if (Session["error"] != null)
                    Session["error"] = error;
                else
                    Session.Add("error", error);

                return RedirectToAction("Error", "Home");
            }

            List<Meeting> meetings = _meetingRepository.Get(group).ToList();

            if (!meetings.Any())
            {
                string error = string.Format("No Meetings for group {0}", group.Name);
                if (Session["error"] != null)
                    Session["error"] = error;
                else
                    Session.Add("error", error);

                return RedirectToAction("Error", "Home");
            }
            Meeting meeting =meetings.First(m =>(0 <= DateTime.Compare(m.End, DateTime.UtcNow)));

            List<string> docOrdering = _dncoRepository.Get().Where(x => x.DocTypeId==docTypeId).Select(x => x.OrderList).First();
            List<string> documentRelevancies = Enum.GetNames(typeof (DocumentRelevancy)).ToList();
            Dictionary<string, string> docRelevancies = new Dictionary<string, string>();
            documentRelevancies.ForEach(r =>docRelevancies.Add(r,DocumentRelevancyAbbreviations
                .GetDocumentRelevancyAbbreviations((DocumentRelevancy) Enum.Parse(typeof (DocumentRelevancy), r))));
            DocumentType docType = _docTypeRepository.Get().First(dt => dt.Id.Equals(docTypeId));
            DocumentFile document = new DocumentFile(meeting.Id,0,0,docTypeId,0){RevisionNumber = revision};
            Dictionary<int,int> configNumbers = new Dictionary<int, int>();
            List<Classification> classifications = _classificationRepository.Get().Select(c => c).ToList();
            List<Releasability> releasabilities = _releasabilityRepository.Get().Select(r => r).ToList();
            string nation = _userRepository.Get().First(u => u.Email.Equals(sharePointHelper.GetUser())).Nationality.Abbreviation;

            if (docType.Tags.Contains("ConfigItem"))
            {
                foreach (ConfigurationItem configItem in configItems)
                {
                    configNumbers.Add(configItem.Id,_docFileRepository.Get()
                            .Where(df => df.RevisionNumber == 0).Select(df => df)
                            .Count(df => df.Meeting.Group.ConfigurationItems.Contains(configItem)) + 1);
                }
            }

            DocumentGenerationViewModel docGenerator = new DocumentGenerationViewModel
            {
                Group = group,
                DocType = docType,
                Items = configItems,
                Meeting = meeting,
                Dnco = docOrdering,
                Item = configItems.First(),
                DocRelevancies = docRelevancies,
                DocRelevancy = docRelevancies.First().Value,
                Document = document,
                Classifications = classifications,
                Classification =classifications.First(),
                Releasability = releasabilities.First(),
                Releasabilities = releasabilities,
                Nation = nation
            };

            if (docType.Tags.Contains("ConfigItem"))
            {
                docGenerator.ConfigNumbers = configNumbers;
                docGenerator.ConfigNumber = configNumbers.First().Value;
            }
            Session.Add("model",docGenerator);
            return View("NewDocument", docGenerator);
        }

        [HttpPost]
        public ActionResult UpdateDocumentName(string newSelection,string objectType)
        {
            var returnModel = (DocumentGenerationViewModel)Session["model"];
            switch (objectType)
            {
                case "ConfigItem":
                    returnModel.ConfigNumber = returnModel.ConfigNumbers[_configRepository.Get().Where(ci => ci.Name.Equals(newSelection)).Select(ci => ci.Id).First()];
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
            }
            Session["model"] = returnModel;
            return View("NewDocument",returnModel);
        }

        /// <summary>
        /// creates the new Document File and inserts the information into the database
        /// </summary>
        /// <param name="docNumber">The Number of the Document generated from the user inputs</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult CreateDocumentFile(string docNumber)
        {
            DocumentGenerationViewModel model = (DocumentGenerationViewModel) Session["model"];
            model.DocNumber = GenerateDocumentNumber(model);
            string result = LocalAndSharePointFileManager.Success;
            ActionResult view=Json(Url.Action("Index","Documents",new{groupId= model.Group.Id}));

            if (ModelState.IsValid)
            {
                try
                {
                    result=GenerateDocument(model);
                }
                catch (Exception ex)
                {
                    view = null;
                    ModelState.AddModelError("",ex.Message);
                }
            }

            if (!result.Equals(LocalAndSharePointFileManager.Success))
                view = Json(result);

            return view;
        }

        [HttpPost]
        public ActionResult CreateNewRevision(string docName, int docId)
        {
            DocumentFile oldRevision = _docFileRepository.Get(docId);
            Group group = _meetingRepository.Get(oldRevision.MeetingId).Group;
            Meeting meeting = _meetingRepository.Get(group).First(m =>
                            (0 <= DateTime.Compare(DateTime.UtcNow, m.Start)) &&
                            (0 <= DateTime.Compare(m.End, DateTime.UtcNow)));
            int newRevision = oldRevision.RevisionNumber + 1;
            _originalDocumentId = oldRevision.Id;
            DocumentFile newFile = new DocumentFile(meeting.Id,oldRevision.ClassificationId,oldRevision.ReleasabilityId,oldRevision.DocTypeId,oldRevision.ConfigItemId)
            {
                RevisionNumber = newRevision,
                Status = FileStatus.Draft,
                Name = oldRevision.Name.Substring(0,oldRevision.Name.LastIndexOf("-", StringComparison.Ordinal))+"-R"+newRevision+".docx"
            };

            DocumentGenerationViewModel model = new DocumentGenerationViewModel
            {
                Classification = _classificationRepository.Get(oldRevision.ClassificationId),
                Releasability = _releasabilityRepository.Get(oldRevision.ReleasabilityId),
                Group = group,
                Document = newFile,
                DocType = _docTypeRepository.Get(oldRevision.DocTypeId),
                Title = oldRevision.Title,
                Item = _configRepository.Get(oldRevision.ConfigItemId),
                Dnco =_dncoRepository.Get().Where(dnco => dnco.DocTypeId == oldRevision.DocTypeId)
                        .Select(dnco => dnco.OrderList).First(),
                Meeting = oldRevision.Meeting,
                ConfigNumber =oldRevision.ConfigItemId,
            };
            model.DocNumber = GenerateDocumentNumber(model);
            ActionResult view = Json(Url.Action("Index", "Documents", new { groupId = model.Group.Id }));
            string result = LocalAndSharePointFileManager.Success;
            try
            {
                Dictionary<string, string> metaTags = GenerateMetaTags(model, newFile);
                result = LocalAndSharePointFileManager.NewDocument(newFile, metaTags, group.Name,model.DocType,(Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
                if (result.Equals(LocalAndSharePointFileManager.Success))
                    SaveDocumentToDatabase(newFile);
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

        private string GenerateDocument(DocumentGenerationViewModel model)
        {
            DocumentFile file = new DocumentFile(model.Meeting.Id,model.Classification.Id,model.Releasability.Id,model.DocType.Id,model.Item.Id)
            {
                Meeting = _meetingRepository.Get(model.Meeting.Id),
                Name = model.DocNumber+".docx",
                RevisionNumber = model.Document.RevisionNumber,
                Status = FileStatus.Draft,
            };
            
            Dictionary<string,string> metaTags = GenerateMetaTags(model, file);

            string result = LocalAndSharePointFileManager.NewDocument(file, metaTags, model.Group.Name,model.DocType,(Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
            if (result.Equals(LocalAndSharePointFileManager.Success))
                SaveDocumentToDatabase(file);

            return result;
        }

        private void SaveDocumentToDatabase(DocumentFile file)
        {
            _docFileRepository.Save(file);
            if (file.DocTypeId == _docTypeRepository.Get().First(dt => dt.Abbreviation.Equals("CP")).Id)
            {
                ChangeProposal cp = new ChangeProposal(file.Id);
                _changeProposalRepository.Save(cp);
                MovementHistory mh = new MovementHistory(cp.Id, _movementRepository.Get().First(mr => mr.Name.Equals("B")).Id,file.MeetingId);
                _movementHistoryRepository.Save(mh);
            }
            SaveRevisionHistory(file);
        }

        private void SaveRevisionHistory(DocumentFile file)
        {
            int origDocId = _originalDocumentId == 0 ? file.Id : _originalDocumentId;
            RevisionHistory revision = new RevisionHistory(file.MeetingId,origDocId,file.RevisionNumber,file.Id);
            _revisionHistoryRepository.Save(revision);
        }

        private Dictionary<string, string> GenerateMetaTags(DocumentGenerationViewModel model, DocumentFile file)
        {
            Dictionary<string, string> metaTags = new Dictionary<string, string>();

            foreach (string tag in model.DocType.ParagraphTags)
            {
                string value = "";
                switch (tag)
                {
                    case "Title":
                        value = model.Title ?? model.DocType.Title;
                        break;
                    case "Group":
                        value = model.Group.DocumentPrefix;
                        break;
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
                        StringBuilder builder = new StringBuilder();
                        _docFileRepository.Get()
                            .Where(
                                df =>
                                    df.Name.Contains(file.Name.Substring(0, file.Name.LastIndexOf("-", StringComparison.Ordinal))))
                            .Select(df => df.RevisionNumber).ForEach(r => builder.Append("R" + r));
                        value = builder.ToString();
                        break;
                    case "ConfigItem":
                        value = model.Item.Name;
                        break;
                    case "DocNumber":
                        value = model.DocNumber;
                        break;
                }
                metaTags.Add(tag, value);
            }
            return metaTags;
        }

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
                        components.Add(component,model.DocRelevancy);
                        break;
                }
            }
            return DocumentNumberGenerator.BuildDocNumberString(model.Dnco,components);
        }

    }
}