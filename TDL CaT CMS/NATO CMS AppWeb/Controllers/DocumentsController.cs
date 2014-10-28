using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly IDocumentFileRepository _docFileRepository = default (IDocumentFileRepository);
        private readonly IChangeProposalRepository _changeProposalRepository = default (IChangeProposalRepository);
        private readonly IMovementHistoryRepository _historyRepository = default(IMovementHistoryRepository);
        private readonly IConfigurationItemRepository _configRepository = default(IConfigurationItemRepository);
        private readonly IClassificationRepository _classificationRepository = default(IClassificationRepository);
        private readonly IReleasabilityRepository _releasabilityRepository = default(IReleasabilityRepository);

        public DocumentsController(IDocumentFileRepository docFileRepository,IChangeProposalRepository changeProposalRepository, IMovementHistoryRepository historyRepository,
            IConfigurationItemRepository configItemRepository,IClassificationRepository classificationRepository,IReleasabilityRepository releasabilityRepository)
        {
            _docFileRepository = docFileRepository;
            _changeProposalRepository = changeProposalRepository;
            _historyRepository = historyRepository;
            _configRepository = configItemRepository;
            _classificationRepository = classificationRepository;
            _releasabilityRepository = releasabilityRepository;
        }

        public ActionResult Index(int groupId)
        {
            List<DocumentsViewModel> documents = _docFileRepository.Get().Where(df => df.Meeting.GroupId == groupId).OrderBy(df=>df.Id).Select(ConvertToViewModel).ToList();
            if (documents.Any())
            {
                documents.First().Group = _docFileRepository.Get().Where(df => df.Meeting.GroupId == groupId)
                    .Select(df => df.Meeting.Group.Name).First();
            }
            else
            {
                documents.Add(new DocumentsViewModel{Name = "No Documents in this group."});
            }
            return View(documents);
        }

        public ActionResult Document(int docId)
        {
            DocumentFile docFile = _docFileRepository.Get(docId);
            DocumentsViewModel docView = ConvertToViewModel(docFile);
            docView.ConfigurationItem = _configRepository.Get(docFile.ConfigItemId).Name;
            docView.Classification = _classificationRepository.Get(docFile.ClassificationId).Name;
            docView.Releasability = _releasabilityRepository.Get(docFile.ReleasabilityId).Name;

            var changeProposal = _changeProposalRepository.Get().First(cp => cp.DocFileId.Equals(docId));
            if (changeProposal != null)
                docView.Movements = _historyRepository.Get().Where(mh => mh.ChangePropId.Equals(changeProposal.Id)).ToList();
            

            return View(docView);
        }

        private static DocumentsViewModel ConvertToViewModel(DocumentFile docFile)
        {
            DocumentsViewModel docView = new DocumentsViewModel
            {
                Name = docFile.Name,
                Location = docFile.Location,
                Revision = docFile.RevisionNumber,
                Status = docFile.Status,
                DocTypeId = docFile.DocTypeId,
                DocId = docFile.Id,
            };

            return docView;
        }
	}
}