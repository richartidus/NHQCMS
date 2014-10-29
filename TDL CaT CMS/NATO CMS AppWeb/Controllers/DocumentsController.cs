using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly IDocumentFileRepository _docFileRepository = default (IDocumentFileRepository);
        private readonly IUserRepository _userRepository = default (IUserRepository);

        public DocumentsController(IDocumentFileRepository docFileRepository,IUserRepository userRepository)
        {
            _docFileRepository = docFileRepository;
            _userRepository = userRepository;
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

        [HttpPost]
        public ActionResult EditDocument(string docName, int docId)
        {
            DocumentFile docFile = _docFileRepository.Get(docId);
            string fileLocation;
            string result = LocalAndSharePointFileManager.CheckoutDocument(docFile.Meeting.Group.Name, docName, true, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation);
            ActionResult view =Json(new{view = Url.Action("CheckedOutDocument", "Documents", new {documentId = docId})});
            if (!result.Equals(LocalAndSharePointFileManager.Success))
            {
                view = Json(result);
            }

            return view;
        }

        [HttpPost]
        public ActionResult ViewDocument(string docName, int docId)
        {
            DocumentFile docFile = _docFileRepository.Get(docId);
            string fileLocation;
            string result = LocalAndSharePointFileManager.CheckoutDocument(docFile.Meeting.Group.Name, docName, false, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation);
            ActionResult view = Json(new { filePath = fileLocation });
            if (!result.Equals(LocalAndSharePointFileManager.Success))
            {
                view = Json(result);
            }

            return view;
        }

        [HttpPost]
        public ActionResult ButtonAction(int docId,int action,string message)
        {
            DocumentFile docFile = _docFileRepository.Get(docId);
            ActionResult view = null;
            string result;
            SharePointHelper sharePointHelper = new SharePointHelper((Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);

            switch (action)
            {
                case (int)SharepointActionEnum.Discard:
                    result = LocalAndSharePointFileManager.DiscardCheckoutAndDeleteLocalFile(docFile.Meeting.Group.Name, docFile.Name, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
                    view = Json(result.Equals(LocalAndSharePointFileManager.Success)
                        ? Url.Action("Index", "Documents", new { groupId = docFile.Meeting.Group.Id }) : result);
                    break;
                case (int)SharepointActionEnum.CheckIn:
                    result=LocalAndSharePointFileManager.CheckInDocumentChangesWithDescription(docFile.Meeting.Group.Name,
                        docFile.Name, message, _userRepository.Get().First(u=>u.Email.Equals(sharePointHelper.GetUser())).Email, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
                    view = Json(result.Equals(LocalAndSharePointFileManager.Success)
                            ? Url.Action("Index", "Documents", new { groupId = docFile.Meeting.Group.Id }) : result);
                    break;
            }

            return view;
        }

        public ActionResult CheckedOutDocument(int documentId)
        {
            DocumentsViewModel model = ConvertToViewModel(_docFileRepository.Get(documentId));
            string fileLocation;
            string result = LocalAndSharePointFileManager.CheckoutDocument(model.Group, model.Name, false, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation);

            ViewBag.DocLocation = result.Equals(LocalAndSharePointFileManager.Success) ? fileLocation : result;

            return View(model);
        }

        [HttpPost]
        public ActionResult Upload(DocumentsViewModel model)
        {
            int docId = model.DocId;
            if (Request.Files.Count <= 0)
                return RedirectToAction("CheckedOutDocument", new {documentId = docId, upload = "upload Complete"});

            HttpPostedFileBase file = Request.Files[0];

            if (file == null || file.ContentLength <= 0)
                return RedirectToAction("CheckedOutDocument", new {documentId = docId, upload = "upload Complete"});

            string fileName = Path.GetFileName(file.FileName);
            string path = Path.Combine(Server.MapPath(LocalAndSharePointFileManager.LocalPath), fileName);
            file.SaveAs(path);

            LocalAndSharePointFileManager.CommitChanges(_docFileRepository.Get(docId).Meeting.Group.Name, file.FileName, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
            
            return RedirectToAction("CheckedOutDocument",new {documentId=docId,upload="upload Complete"});
        }

        private DocumentsViewModel ConvertToViewModel(DocumentFile docFile)
        {
            SharePointHelper sharePointHelper = new SharePointHelper((Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
            DocumentsViewModel docView = new DocumentsViewModel
            {
                Name = docFile.Name,
                Revision = docFile.RevisionNumber,
                Status = docFile.Status,
                DocTypeId = docFile.DocTypeId,
                DocId = docFile.Id,
                Group = docFile.Meeting.Group.Name,
                Available = SharePointFileHandler.CheckDocumentAvailability(docFile.Name, docFile.Meeting.Group.Name, _userRepository.Get().First(u => u.Email.Equals(sharePointHelper.GetUser())).Email, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE])
            };

            return docView;
        }
	}
}