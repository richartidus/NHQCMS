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

        public DocumentsController(IDocumentFileRepository docFileRepository)
        {
            _docFileRepository = docFileRepository;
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