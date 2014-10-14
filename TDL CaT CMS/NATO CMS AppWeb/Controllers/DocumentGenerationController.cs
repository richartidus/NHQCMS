using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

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

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="grpRepo"></param>
        /// <param name="meetRepo"></param>
        /// <param name="docFileRepository"></param>
        /// <param name="dncoRepo"></param>
        /// <param name="configRepo"></param>
        /// <param name="docTypeRepository"></param>
        public DocumentGenerationController(IGroupRepository grpRepo, IMeetingRepository meetRepo, IDocumentFileRepository docFileRepository,
            IDocumentNumberComponentOrderingRepository dncoRepo, IConfigurationItemRepository configRepo, IDocumentTypeRepository docTypeRepository)
        {
            _configRepository = configRepo;
            _meetingRepository = meetRepo;
            _dncoRepository = dncoRepo;
            _groupRepository = grpRepo;
            _docTypeRepository = docTypeRepository;
            _docFileRepository = docFileRepository;
        }

        public ActionResult Index()
        {
            return View("Index");
        }

        /// <summary>
        /// Action for starting the Document Generation process, collects basic info to aid wih Document Number Generation
        /// </summary>
        /// <param name="docTypeId">get the type of the Document to be generated</param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public ActionResult NewDocument(int docTypeId,int groupId)
        {
            Group group = _groupRepository.Get(groupId);
            List<ConfigurationItem> configItems = _configRepository.Get().Select(ci => ci).ToList();
            Meeting meeting =_meetingRepository.Get(group).First(m =>
                            (0 <= DateTime.Compare(DateTime.UtcNow, m.Start)) &&
                            (0 <= DateTime.Compare(m.End, DateTime.UtcNow)));
            List<string> docOrdering = _dncoRepository.Get().Where(x => x.DocTypeId==docTypeId).Select(x => x.OrderList).First();
            List<string> documentRelevancies = Enum.GetNames(typeof (DocumentRelevancy)).ToList();
            Dictionary<string, string> docRelevancies = new Dictionary<string, string>();
            documentRelevancies.ForEach(r => docRelevancies.Add(r, DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations((DocumentRelevancy)Enum.Parse(typeof(DocumentRelevancy),r))));
            DocumentFile document = new DocumentFile(meeting.Id){RevisionNumber = 0};
            DocumentType docType = _docTypeRepository.Get().First(dt => dt.Id.Equals(docTypeId));
            Dictionary<int,int> configNumbers = new Dictionary<int, int>();

            if (docType.Tags.Contains("ConfigItem"))
            {
                foreach (ConfigurationItem configItem in configItems)
                {
                    configNumbers.Add(configItem.Id,_docFileRepository.Get().Select(df => df).Count(df => df.Meeting.Group.ConfigurationItems.Contains(configItem))+1);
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
                Document = document
            };

            if (docType.Tags.Contains("ConfigItem"))
            {
                docGenerator.ConfigNumbers = configNumbers;
                docGenerator.ConfigNumber = configNumbers.First().Value;
            }
            Session.Add("model",docGenerator);
            return View("NewDocument", docGenerator);
        }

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
            }
            Session["model"] = returnModel;
            return View("NewDocument",returnModel);
        }

        /// <summary>
        /// creates the new Document File and inserts the information into the database
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDocumentFile([Bind(Exclude = "Id")]DocumentGenerationViewModel model)
        {
            ActionResult view=default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    GenerateDocument(model);
                }
                catch (Exception ex)
                {
                    view = PrepareNewView(model);
                    ModelState.AddModelError("",ex.Message);
                }
            }

            return view;
        }

        private void GenerateDocument(DocumentGenerationViewModel model)
        {

        }

        private ActionResult PrepareNewView(DocumentGenerationViewModel model)
        {
            return  View("NewDocument", model);
        }
    }
}