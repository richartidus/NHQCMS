using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using Nato.Cms.Common;

namespace Nato.Cms.App.Web.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        public DocumentsController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

        public ActionResult Index(int groupId)
        {
            SharePointHelper sharePointHelper = new SharePointHelper((Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
            List<DocumentsViewModel> documents = _repositoryFacade.DocFileRepository.Get().Where(df => df.Meeting.GroupId == groupId)
                .Where(df => df.Status == FileStatus.Accepted || df.NationId.Equals(_repositoryFacade.UserRepository.Get()
                    .First(u => u.Email.Equals(sharePointHelper.GetUserEmail())).Nationality.Id)).OrderBy(df => df.Id).Select(ConvertToViewModel).ToList();

            if (documents.Any())
            {
                documents.First().Group = _repositoryFacade.DocFileRepository.Get().Where(df => df.Meeting.GroupId == groupId)
                    .Select(df => df.Meeting.Group.Name).First();
            }
            else
            {
                documents.Add(new DocumentsViewModel { Name = "No Documents in this group available for viewing." });
            }
            return View(documents);
        }

        public ActionResult PendingDocuments(int groupId)
        {
            SharePointHelper sharePointHelper = new SharePointHelper((Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
            Nation userNation = _repositoryFacade.UserRepository.Get().First(u => u.Email.Equals(sharePointHelper.GetUserEmail())).Nationality;
            List<PendingDocumentsViewModel> pendingDocuments = _repositoryFacade.DocFileRepository.Get().Where(df => df.Meeting.GroupId.Equals(groupId))
                .Where(df => df.Status.Equals(FileStatus.Pending) && df.NationId.Equals(userNation.Id)).OrderBy(df => df.Id).Select(ConvertToPendingDocsViewModel).ToList();

            if (!pendingDocuments.Any())
            {
                pendingDocuments.Add(new PendingDocumentsViewModel { Name = "No Documents Pending." });
            }
            pendingDocuments.First().Group = _repositoryFacade.GroupRepository.Get(groupId).Name;
            pendingDocuments.First().Nation = userNation.Name;


            return View(pendingDocuments);
        }

        public ActionResult Document(int docId)
        {
            DocumentFile docFile = _repositoryFacade.DocFileRepository.Get(docId);
            DocumentsViewModel docView = ConvertToViewModel(docFile);
            docView.ConfigurationItem = _repositoryFacade.ConfigItemRepository.Get(docFile.ConfigItemId).Name;
            docView.Classification = _repositoryFacade.ClassificationRepository.Get(docFile.ClassificationId).Name;
            docView.Releasability = _repositoryFacade.ReleasabilityRepository.Get(docFile.ReleasabilityId).Name;
            docView.Title = docFile.Title;

            var changeProposals = _repositoryFacade.ChangeProposalRepository.Get().ToList();
            if (changeProposals.Exists(cp => cp.DocFileId.Equals(docId)))
            {
                var changeProposal = changeProposals.First(cp => cp.DocFileId.Equals(docId));
                var movements = _repositoryFacade.MovementHistoryRepository.Get().Where(mh => mh.ChangePropId.Equals(changeProposal.Id)).ToList();
                docView.Movements = new List<MovementHistoryViewModel>(movements.Count);
                foreach (var movement in movements)
                {
                    docView.Movements.Add(new MovementHistoryViewModel
                    {
                        MovementName = movement.Movemnt.Name,
                        MeetingNumber = _repositoryFacade.MeetingRepository.Get(movement.MeetingId).Number,
                        MovedTime = movement.MovedTime
                    });
                }
                docView.CommentSheets = _repositoryFacade.CommentSheetRepository.Get().Where(cs => cs.ChangePropId.Equals(changeProposal.Id)).Select(ConvertToCommentSheetViewModel).ToList();

                var multiLinks = _repositoryFacade.MultiLinkDocumentsRepository.Get().Where(mld => mld.ChangeProp.DocFileId.Equals(docId)).ToList();
                if (multiLinks.Any())
                {
                    var linkedDocuments = _repositoryFacade.MultiDocumentsDocumentFileLinkRepository.Get()
                        .Where(mddfl => mddfl.MlNumberId.Equals(multiLinks.First().MlNumberId)).ToList();
                    docView.LinkedDocumentFiles = new List<DocumentFile>(linkedDocuments.Count);
                    linkedDocuments.ForEach(ld => docView.LinkedDocumentFiles.Add(_repositoryFacade.DocFileRepository.Get(ld.DocFileId)));

                    docView.MlDocumentFiles = _repositoryFacade.MultiLinkDocumentsRepository.Get().Where(mld => mld.MlNumberId.Equals(multiLinks.First().MlNumberId))
                        .Select(mld => mld.ChangeProp.DocFile).ToList();
                }

            }
            int originalDocId = _repositoryFacade.RevisionHistoryRepository.Get().First(rh => rh.ThisDocumentId.Equals(docFile.Id)).OriginalDocumentId;
            docView.Revisions = _repositoryFacade.RevisionHistoryRepository.Get().Where(rh => rh.OriginalDocumentId.Equals(originalDocId)).Select(ConvertToRevisionViewModel).ToList();

            return View(docView);
        }

        [HttpPost]
        public ActionResult EditDocument(string docName, int docId)
        {
            DocumentFile docFile = _repositoryFacade.DocFileRepository.Get(docId);
            string fileLocation;
            string result = LocalAndSharePointFileManager.CheckoutDocument(docFile.Meeting.Group.Name, docName, true, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation);
            ActionResult view = Json(new { view = Url.Action("CheckedOutDocument", "Documents", new { documentId = docId }) });
            if (!result.Equals(LocalAndSharePointFileManager.Success))
            {
                view = Json(result);
            }

            return view;
        }

        [HttpPost]
        public ActionResult ViewDocument(string docName, int docId)
        {
            DocumentFile docFile = _repositoryFacade.DocFileRepository.Get(docId);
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
        public ActionResult ButtonAction(int docId, int action, string message)
        {
            DocumentFile docFile = _repositoryFacade.DocFileRepository.Get(docId);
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
                    result =
                        LocalAndSharePointFileManager.CheckInDocumentChangesWithDescription(docFile.Meeting.Group.Name,
                            docFile.Name, message,
                            _repositoryFacade.UserRepository.Get().First(u => u.Email.Equals(sharePointHelper.GetUserEmail())).Email, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);

                    view = Json(result.Equals(LocalAndSharePointFileManager.Success)
                            ? Url.Action("Index", "Documents", new { groupId = docFile.Meeting.Group.Id }) : result);
                    break;
            }

            return view;
        }

        public ActionResult CheckedOutDocument(int documentId)
        {
            DocumentsViewModel model = ConvertToViewModel(_repositoryFacade.DocFileRepository.Get(documentId));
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
                return RedirectToAction("CheckedOutDocument", new { documentId = docId, upload = "upload Complete" });

            HttpPostedFileBase file = Request.Files[0];

            if (file == null || file.ContentLength <= 0)
                return RedirectToAction("CheckedOutDocument", new { documentId = docId, upload = "upload Complete" });

            string fileName = Path.GetFileName(file.FileName);
            string path = Path.Combine(Server.MapPath(LocalAndSharePointFileManager.LocalPath), fileName);
            file.SaveAs(path);

            LocalAndSharePointFileManager.CommitChanges(
                _repositoryFacade.DocFileRepository.Get(docId).Meeting.Group.Name, file.FileName, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);

            return RedirectToAction("CheckedOutDocument", new { documentId = docId, upload = "upload Complete" });
        }

        [HttpPost]
        public PartialViewResult FilterDocuments(int? docTypeId, int? configItemId, int? meetingId, int? classificationId, int groupId)
        {
            IEnumerable<DocumentFile> docs = _repositoryFacade.DocFileRepository.Get().Where(df => df.Meeting.GroupId.Equals(groupId));
            docs = DocumentFilter.FilterDocumentsList(docTypeId, configItemId, meetingId, classificationId, docs);
            return PartialView("DisplayTemplates/_DocumentsDisplaytablePartial", docs.Select(ConvertToViewModel));
        }

        [HttpPost]
        public PartialViewResult PopulateFilters(int groupId)
        {
            MultiLinkDocumentsViewModel model = new MultiLinkDocumentsViewModel
            {
                DocTypes = _repositoryFacade.DocTypeRepository.Get().ToList(),
                Items = _repositoryFacade.ConfigItemRepository.Get().Where(ci => ci.GroupId.Equals(groupId)).ToList(),
                Meetings = _repositoryFacade.MeetingRepository.Get().Where(m => m.GroupId.Equals(groupId)).ToList(),
                Classifications = _repositoryFacade.ClassificationRepository.Get().ToList()
            };
            return PartialView("_SelectionDropDownsPartial", model);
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
                Available = SharePointFileHandler.CheckDocumentAvailability(docFile.Name, docFile.Meeting.Group.Name,
                    _repositoryFacade.UserRepository.Get().First(u => u.Email.Equals(sharePointHelper.GetUserEmail())).Email,
                    (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE])
            };

            return docView;
        }

        private PendingDocumentsViewModel ConvertToPendingDocsViewModel(DocumentFile file)
        {
            PendingDocumentsViewModel docView = new PendingDocumentsViewModel
            {
                docId = file.Id,
                Name=file.Name,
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
                AcceptedDate = sheet.AcceptedDate.Equals(CommentSheet.MinDateTime) ? "" : sheet.AcceptedDate.ToShortDateString(),
                MeetingNumber = _repositoryFacade.MeetingRepository.Get(sheet.MeetingId).Number,
                Name = _repositoryFacade.DocFileRepository.Get(sheet.DocId).Name,
                Nation = _repositoryFacade.NationRepository.Get(sheet.NationId).Abbreviation,
                Status = Enum.GetName(typeof(CommentStatus), sheet.Status),
                SheetId = sheet.DocId
            };

            return model;
        }
    }
}