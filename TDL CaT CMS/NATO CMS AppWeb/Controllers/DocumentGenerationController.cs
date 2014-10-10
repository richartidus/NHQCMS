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

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="grpRepo"></param>
        /// <param name="meetRepo"></param>
        /// <param name="dncoRepo"></param>
        /// <param name="configRepo"></param>
        /// <param name="docTypeRepository"></param>
        public DocumentGenerationController(IGroupRepository grpRepo, IMeetingRepository meetRepo,
            IDocumentNumberComponentOrderingRepository dncoRepo, IConfigurationItemRepository configRepo, IDocumentTypeRepository docTypeRepository)
        {
            _configRepository = configRepo;
            _meetingRepository = meetRepo;
            _dncoRepository = dncoRepo;
            _groupRepository = grpRepo;
            _docTypeRepository = docTypeRepository;
        }

        public ActionResult Index()
        {
            return View("Index");
        }

        /// <summary>
        /// Action for starting the Document Generation process, collects basic info to aid wih Document Number Generation
        /// </summary>
        /// <param name="docTypeName">get the type of the Document to be generated</param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public ActionResult NewDocument(string docTypeName,int groupId)
        {
            Group group = _groupRepository.Get(groupId);
            List<ConfigurationItem> configItems = _configRepository.Get().Select(ci => ci).ToList();
            Meeting meeting =_meetingRepository.Get(group).First(m =>
                            (0 <= DateTime.Compare(DateTime.UtcNow, m.Start)) &&
                            (0 <= DateTime.Compare(m.End, DateTime.UtcNow)));
            List<string> docOrdering = _dncoRepository.Get().Where(x => x.DocType.Equals(docTypeName)).Select(x => x.OrderList).First();
            List<string> documentRelevancies = Enum.GetNames(typeof (DocumentRelevancy)).ToList();
            Dictionary<string, string> docRelevancies = new Dictionary<string, string>();
            documentRelevancies.ForEach(r => docRelevancies.Add(r, DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations((DocumentRelevancy)Enum.Parse(typeof(DocumentRelevancy),r))));
            DocumentRevision rev = new DocumentRevision(new File()){RevisionNumber = 1}; // only because new docs will always be revision 1


            DocumentGenerationViewModel docGenerator = new DocumentGenerationViewModel
            {
                Group = group,
                DocType = _docTypeRepository.Get().First(dt => dt.Name.Equals(docTypeName)),
                Items = configItems,
                Meeting = meeting,
                Dnco = docOrdering,
                Item = configItems.First(),
                DocRelevancies = docRelevancies,
                DocRelevancy = docRelevancies.First().Value,
                Revision = rev
            };

            return View("NewDocument", docGenerator);
        }
    }
}