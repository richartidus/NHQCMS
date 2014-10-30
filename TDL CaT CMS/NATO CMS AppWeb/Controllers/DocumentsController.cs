using System;
using System.Collections.Generic;
using System.Globalization;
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
        private readonly IChangeProposalRepository _changeProposalRepository = default (IChangeProposalRepository);
        private readonly IMovementHistoryRepository _movementHistoryRepository = default(IMovementHistoryRepository);
        private readonly IConfigurationItemRepository _configRepository = default(IConfigurationItemRepository);
        private readonly IClassificationRepository _classificationRepository = default(IClassificationRepository);
        private readonly IReleasabilityRepository _releasabilityRepository = default(IReleasabilityRepository);
        private readonly IRevisionHistoryRepository _revisionHistoryRepository = default (IRevisionHistoryRepository);
        private readonly IMeetingRepository _meetingRepository = default(IMeetingRepository);
        private readonly ICommentSheetRepository _commentSheetRepository = default(ICommentSheetRepository);
        private readonly INationRepository _nationRepository = default(INationRepository);

        public DocumentsController(IDocumentFileRepository docFileRepository,IChangeProposalRepository changeProposalRepository, IMovementHistoryRepository movementHistoryRepository,
            IConfigurationItemRepository configItemRepository,IClassificationRepository classificationRepository,IReleasabilityRepository releasabilityRepository,IUserRepository userRepository,
            IRevisionHistoryRepository revisionHistoryRepository,IMeetingRepository meetingRepository,ICommentSheetRepository commentSheetRepository,INationRepository nationRepository)
        {
            _docFileRepository = docFileRepository;
            _changeProposalRepository = changeProposalRepository;
            _userRepository = userRepository;
            _movementHistoryRepository = movementHistoryRepository;
            _configRepository = configItemRepository;
            _classificationRepository = classificationRepository;
            _releasabilityRepository = releasabilityRepository;
            _revisionHistoryRepository = revisionHistoryRepository;
            _meetingRepository = meetingRepository;
            _commentSheetRepository = commentSheetRepository;
            _nationRepository = nationRepository;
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
            docView.Title = docFile.Title;

            var changeProposals = _changeProposalRepository.Get().ToList();
            if (changeProposals.Exists(cp=>cp.DocFileId.Equals(docId)))
            {
                var changeProposal = changeProposals.First(cp => cp.DocFileId.Equals(docId));
                var movements = _movementHistoryRepository.Get().Where(mh => mh.ChangePropId.Equals(changeProposal.Id)).ToList();
                docView.Movements = new List<MovementHistoryViewModel>(movements.Count);
                foreach (var movement in movements)
                {
                    docView.Movements.Add(new MovementHistoryViewModel
                    {
                        MovementName = movement.Movemnt.Name,
                        MeetingNumber = _meetingRepository.Get(movement.MeetingId).Number,
                        MovedTime = movement.MovedTime
                    });
                }
                docView.CommentSheets =_commentSheetRepository.Get().Where(cs => cs.ChangePropId.Equals(changeProposal.Id)).Select(ConvertToCommentSheetViewModel).ToList();

            }
            int originalDocId = _revisionHistoryRepository.Get().First(rh => rh.ThisDocumentId.Equals(docFile.Id)).OriginalDocumentId;
            docView.Revisions = _revisionHistoryRepository.Get().Where(rh => rh.OriginalDocumentId.Equals(originalDocId)).Select(ConvertToRevisionViewModel).ToList();

            return View(docView);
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

        private RevisionHistoryViewModel ConvertToRevisionViewModel(RevisionHistory revision)
        {
            RevisionHistoryViewModel viewModel = new RevisionHistoryViewModel
            {
                DocFile = revision.DocFile,
                MeetingNumber = revision.DocFile.Meeting.Number,
                RevisionDate = revision.RevisionDate,
                RevisionNumber = revision.Revision
            };
            return viewModel;
        }

        private CommentSheetViewModel ConvertToCommentSheetViewModel(CommentSheet sheet)
        {
            CommentSheetViewModel model = new CommentSheetViewModel
            {
                AcceptedDate = sheet.AcceptedDate.Equals(CommentSheet.MinDateTime) ? "":sheet.AcceptedDate.ToShortDateString(),
                MeetingNumber = _meetingRepository.Get(sheet.MeetingId).Number,
                Name = _docFileRepository.Get(sheet.DocId).Name,
                Nation = _nationRepository.Get(sheet.NationId).Abbreviation,
                Status = Enum.GetName(typeof(CommentStatus),sheet.Status),
                SheetId = sheet.DocId
            };

            return model;
        }
	}
}