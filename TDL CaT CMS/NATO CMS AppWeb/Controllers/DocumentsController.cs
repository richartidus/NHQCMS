using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly RepositoryFacade _repositoryFacade;
        private readonly MembershipService _membershipService;
        private readonly ProfileService _profileService;

        private readonly ILogger m_logger;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repositoryFacade"></param>
        /// <param name="membershipService"></param>
        /// <param name="profileService"></param>
        /// <param name="logger"></param>
        public DocumentsController(RepositoryFacade repositoryFacade, MembershipService membershipService, ProfileService profileService, ILogger logger)
        {
            _repositoryFacade = repositoryFacade;
            _membershipService = membershipService;
            _profileService = profileService;
            m_logger = logger;
        }

        #region View Actions
        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public ActionResult Index(int groupId)
        {
            User user = _repositoryFacade.UserRepository.Get().First(u =>u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService,
                                _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));
            var fullDocList = _repositoryFacade.FileBaseRepository.Get<FileRevision>().Where(f => f.Meeting.GroupId.Equals(groupId))
                .Where(f => f.Status.Equals(FileStatus.Accepted) || f.Doc.OriginatorId.Equals(user.Nationality.Id)).OrderBy(f => f.DocumentId);

           List<DocumentsViewModel> documents = fullDocList.Skip(0).Take(20).Select(ConvertToViewModel).ToList();

            if (documents.Any())
            {
                documents.First().Group = _repositoryFacade.FileBaseRepository.Get<FileRevision>().First(fr => fr.Meeting.GroupId.Equals(groupId)).Meeting.Group.Name;
                documents.First().GroupId = groupId;
                documents.First().StartIndex = 0;
                documents.First().MaxCount = fullDocList.Count();
            }
            else
            {
                documents.Add(new DocumentsViewModel { Name = "No Documents in this group available for viewing." });
            }
            return View(documents);
        }

        /// <summary>
        /// display list of pending documents
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public ActionResult PendingDocuments(int groupId)
        {
            User user = _repositoryFacade.UserRepository.Get()
                .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));
            List<PendingDocumentsViewModel> pendingDocuments = _repositoryFacade.DocumentRepository.Get().Where(df =>_repositoryFacade.FileBaseRepository.Get<FileRevision>()
                                .Where(fb => fb.Meeting.GroupId.Equals(groupId)).Select(f => f.Id).ToList().Contains(df.Id))
                                .Where(df => _repositoryFacade.FileBaseRepository.Get().Where(fb=>fb.Status.Equals(FileStatus.Pending)).Select(fb=>fb.Id).ToList()
                                    .Contains(df.Id) && df.OriginatorId.Equals(user.Nationality.Id)).OrderBy(df => df.Id).Select(ConvertToPendingDocsViewModel).ToList();

            if (!pendingDocuments.Any())
            {
                pendingDocuments.Add(new PendingDocumentsViewModel { Name = "No Documents Pending." });
            }
            pendingDocuments.First().Group = _repositoryFacade.GroupRepository.Get(groupId).Name;
            pendingDocuments.First().Nation = user.Nationality.Name;
            pendingDocuments.First().Role = (int)_repositoryFacade.AccountRepository.Get().First(a => a.User.Equals(user)).Role;


            return View(pendingDocuments);
        }

        /// <summary>
        /// display document details
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        public ActionResult Document(int docId)
        {
            Cookie cookie = (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE];
            FileRevision docFile = _repositoryFacade.FileBaseRepository.Get<FileRevision>(docId);
            DocumentsViewModel docView = ConvertToViewModel(docFile);
            User user = _repositoryFacade.UserRepository.Get()
                .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));
            docView.Available = SharePointFileHandler.CheckDocumentAvailability(docFile.Name, docFile.Meeting.Group.Name,user.Email,cookie, m_logger);
            docView.Revisable = docFile.Doc.OriginatorId.Equals(user.Nationality.Id) && docFile.Status.Equals(FileStatus.Accepted);
            
            docView.Classification = _repositoryFacade.ClassificationRepository.Get(docFile.ClassificationId).Name;
            docView.Releasability = _repositoryFacade.ReleasabilityRepository.Get(docFile.ReleasabilityId).Name;
            docView.Title = docFile.Title;
            docView.UserRole = (int)_repositoryFacade.AccountRepository.Get().First(a => a.User.Equals(user)).Role;

            if (docFile.Doc.DocType.Abbreviation.Equals("CP"))
            {
                ChangeProposal cp = _repositoryFacade.DocumentRepository.Get<ChangeProposal>(docFile.DocumentId);
                docView.ConfigurationItem = cp.ConfigItem.Name;
                
                var movements = _repositoryFacade.MovementHistoryRepository.Get().Where(mh => mh.ChangePropId.Equals(cp.Id)).ToList();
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
                //docView.CommentSheets = _repositoryFacade.DocumentRepository.Get<ChangeProposal>().Where(cs => cs.ChangeProposalNumber.Equals(cp.Id)).Select(ConvertToCommentSheetViewModel).ToList();
                docView.CommentSheets = (from fr in _repositoryFacade.FileBaseRepository.Get<FileRevision>()
                    join cs in _repositoryFacade.DocumentRepository.Get<CommentSheet>() on fr.DocumentId equals cs.Id
                    where cs.ChangePropId.Equals(cp.Id)
                    select ConvertToCommentSheetViewModel(fr)).ToList();

                //    var multiLinks = _repositoryFacade.MultiLinkDocumentsRepository.Get().Where(mld => mld.ChangeProp.DocFileId.Equals(docId)).ToList();
                var multiLinks = (from fr in _repositoryFacade.FileBaseRepository.Get<FileRevision>()
                    join ml in _repositoryFacade.DocumentRepository.Get<MultiLinkDocument>() on fr.DocumentId equals ml.Id
                    where ml.Id.Equals(cp.Id) select fr).ToList();
                    if (multiLinks.Any())
                    {
                        //var linkedDocuments = _repositoryFacade.MultiDocumentsDocumentLinkRepository.Get()
                        //    .Where(mddfl => mddfl.MlNumberId.Equals(multiLinks.First().MlNumberId)).ToList();
                        //docView.LinkedDocuments = new List<Document>(linkedDocuments.Count);
                        //linkedDocuments.ForEach(ld => docView.LinkedDocuments.Add(_repositoryFacade.DocumentRepository.Get(ld.DocFileId)));

                        //docView.MlDocuments = _repositoryFacade.MultiLinkDocumentsRepository.Get().Where(mld => mld.MlNumberId.Equals(multiLinks.First().MlNumberId))
                        //    .Select(mld => mld.ChangeProp.DocFile).ToList();
                    }

            }
            //int originalDocId = _repositoryFacade.RevisionHistoryRepository.Get().First(rh => rh.ThisDocumentId.Equals(docFile.Id)).OriginalDocumentId;
            //docView.Revisions = _repositoryFacade.RevisionHistoryRepository.Get().Where(rh => rh.OriginalDocumentId.Equals(originalDocId))
            //    .Select(rh => ConvertToRevisionViewModel(rh, user)).ToList();
            docView.Revisions = _repositoryFacade.FileBaseRepository.Get<FileRevision>().Where(fr => fr.DocumentId.Equals(docFile.DocumentId))
                    .Select(fr => ConvertToRevisionViewModel(fr, user)).ToList();

            return View(docView);
        }

        /// <summary>
        /// display checked out document view
        /// </summary>
        /// <param name="documentId"></param>
        /// <param name="uploaded"></param>
        /// <returns></returns>
        public ActionResult CheckedOutDocument(int documentId, bool uploaded)
        {
            DocumentsViewModel model = ConvertToViewModel(_repositoryFacade.FileBaseRepository.Get<FileRevision>(documentId));
            string fileLocation = string.Empty;
            string fileName = string.Format("{0}{1}", model.Name, _repositoryFacade.FileBaseRepository.Get(documentId).FileType.FileExtension);
            string result = string.Empty;

            if (!uploaded)
             result= LocalAndSharePointFileManager.CheckoutDocument(model.Group, fileName, true, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation, m_logger);

            ViewBag.DocLocation = result.Equals(LocalAndSharePointFileManager.Success) ? fileLocation : result;

            return View(model);
        }

        /// <summary>
        /// reject a pending document
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        public ActionResult RejectDocument(int docId)
        {
            Document doc = _repositoryFacade.DocumentRepository.Get(docId);
            //doc.Status = FileStatus.Draft;
            _repositoryFacade.DocumentRepository.Save(doc);
            return RedirectToAction("PendingDocuments", "Documents", new { groupId = _repositoryFacade.FileBaseRepository.Get<FileRevision>().First(fr => fr.DocumentId.Equals(docId)).Meeting.GroupId });
        }

        /// <summary>
        /// request a document to be published
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        public ActionResult RequestPublish(int docId)
        {
            Document doc = _repositoryFacade.DocumentRepository.Get(docId);
            //doc.Status = FileStatus.Pending;
            _repositoryFacade.DocumentRepository.Save(doc);

            return RedirectToAction("Document", new { docId });
        }

        /// <summary>
        /// publish a pending document
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        public ActionResult ApproveDocument(int docId)
        {
            FileRevision doc = _repositoryFacade.FileBaseRepository.Get<FileRevision>(docId);
            FileType pdf = _repositoryFacade.FileTypeRepository.Get().First(ft => ft.TypeName.Equals("PDF"));
            FileType current = _repositoryFacade.FileTypeRepository.Get(doc.Doc.DocType.FileTypeId);
            Cookie cookie = (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE];

            // send existing document into the method, altered document is returned along with the result message
            string result = LocalAndSharePointFileManager.PublishDocumentAsPdf(doc, pdf, current, cookie, out doc, m_logger);

            if (!result.Equals(LocalAndSharePointFileManager.Success))
            {
                string error = string.Format("Unable to Publish Document at this time");

                if (Session["error"] != null)
                    Session["error"] = error;
                else
                    Session.Add("error", error);

                return RedirectToAction("Error", "Home");
            }

            _repositoryFacade.DocumentRepository.Save(doc.Doc);
            _repositoryFacade.FileBaseRepository.Save(doc);

            //if (doc.RevisionNumber > 0)
            //{
            //    int origDocId = _repositoryFacade.RevisionHistoryRepository.Get().Where(rh => rh.ThisDocumentId.Equals(doc.Id))
            //            .Select(rh => rh.OriginalDocumentId).First();

            //    Document lastRevision = _repositoryFacade.RevisionHistoryRepository.Get().Where(rh => rh.OriginalDocumentId.Equals(origDocId) && rh.Revision.Equals(doc.RevisionNumber - 1))
            //        .Select(rh => rh.DocFile).First();

            //    List<DocumentVotingLink> lastLinks = _repositoryFacade.DocumentVotingLinkRepository.Get().Where(dv => dv.DocumentId.Equals(lastRevision.Id)).ToList();
            //    if (lastLinks.Any())
            //    {
            //        DocumentVotingLink lastLink = lastLinks.First();
            //        lastLink.EndVoting();
            //        _repositoryFacade.DocumentVotingLinkRepository.Save(lastLink);
            //    }
            //}
            //if (doc.DocType.Abbreviation.Equals("CP"))
            //{
            //List<VotingPeriod> activeVotes = _repositoryFacade.VotingRepository.Get(doc.Meeting.Group).Where(v => v.Active).ToList();
            //if (activeVotes.Any())
            //{
            //    VotingPeriod vote = activeVotes.First();
            //    DocumentVotingLink link = new DocumentVotingLink(doc.Id, vote.Id, vote.PeriodEnd);
            //    _repositoryFacade.DocumentVotingLinkRepository.Save(link);
            //    }
            //}

            return RedirectToAction("PendingDocuments", new { groupId = _repositoryFacade.FileBaseRepository.Get<FileRevision>().First(fr=>fr.DocumentId.Equals(docId)).Meeting.GroupId });
        }
        #endregion

        #region PostBacks
        /// <summary>
        /// 
        /// </summary>
        /// <param name="docName"></param>
        /// <param name="docId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult EditDocument(string docName, int docId)
        {
            FileRevision docFile = _repositoryFacade.FileBaseRepository.Get<FileRevision>().First(fr => fr.DocumentId.Equals(docId));
            string fileLocation;
            string result = LocalAndSharePointFileManager.CheckoutDocument(docFile.Meeting.Group.Name, docName, true, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation, m_logger);
            ActionResult view = Json(new { view = Url.Action("CheckedOutDocument", "Documents", new { documentId = docId, uploaded = false }) });
            if (!result.Equals(LocalAndSharePointFileManager.Success))
            {
                view = Json(result);
            }

            return view;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="docName"></param>
        /// <param name="docId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ViewDocument(string docName, int docId)
        {
            FileRevision docFile = _repositoryFacade.FileBaseRepository.Get<FileRevision>().First(fr => fr.DocumentId.Equals(docId));        
            string fileLocation;
            string result = LocalAndSharePointFileManager.CheckoutDocument(docFile.Meeting.Group.Name, docName, false, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation, m_logger);
            ActionResult view = Json(new { filePath = fileLocation });
            if (!result.Equals(LocalAndSharePointFileManager.Success))
            {
                view = Json(result);
            }

            return view;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="docId"></param>
        /// <param name="action"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ButtonAction(int docId, int action, string message)
        {
            FileRevision docFile = _repositoryFacade.FileBaseRepository.Get<FileRevision>().First(fr => fr.DocumentId.Equals(docId));
            ActionResult view = null;
            string result;

            switch (action)
            {
                case (int)SharepointActionEnum.Discard:
                    result = LocalAndSharePointFileManager.DiscardCheckoutAndDeleteLocalFile(docFile.Meeting.Group.Name, docFile.Name, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], m_logger);
                    view = Json(result.Equals(LocalAndSharePointFileManager.Success)
                        ? Url.Action("Index", "Documents", new { groupId = docFile.Meeting.Group.Id }) : result);
                    break;
                case (int)SharepointActionEnum.CheckIn:
                    result =
                        LocalAndSharePointFileManager.CheckInDocumentChangesWithDescription(docFile.Meeting.Group.Name,
                            docFile.Name, message,
                            _repositoryFacade.UserRepository.Get()
                            .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser))
                            .Email, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE],m_logger);

                    view = Json(result.Equals(LocalAndSharePointFileManager.Success)
                            ? Url.Action("Index", "Documents", new { groupId = docFile.Meeting.Group.Id }) : result);
                    break;
            }

            return view;
        }



        /// <summary>
        /// upload updated document
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Upload(DocumentsViewModel model)
        {
            int docId = model.DocId;
            if (Request.Files.Count <= 0)
                return RedirectToAction("CheckedOutDocument", new { documentId = docId, uploaded = true });

            HttpPostedFileBase file = Request.Files[0];

            if (file == null || file.ContentLength <= 0)
                return RedirectToAction("CheckedOutDocument", new { documentId = docId, uploaded = true });

            string fileName = _repositoryFacade.FileBaseRepository.Get<FileRevision>().First(fr => fr.DocumentId.Equals(docId)).Name;
            if (fileName != null)
            {
                string truePath = Path.Combine(Server.MapPath(LocalAndSharePointFileManager.LocalPath), fileName);
                string path = Path.Combine(truePath + ".temp");
                file.SaveAs(path);
                System.IO.File.Delete(truePath);
                System.IO.File.Move(path, truePath);
            }


            return RedirectToAction("CheckedOutDocument", new { documentId = docId, uploaded = true });
        }

        /// <summary>
        /// filter the documents list by the arguments
        /// </summary>
        /// <param name="docTypeId"></param>
        /// <param name="configItemId"></param>
        /// <param name="meetingId"></param>
        /// <param name="classificationId"></param>
        /// <param name="groupId"></param>
        /// <param name="startIndex"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpPost]
        public PartialViewResult FilterDocuments(int? docTypeId, int? configItemId, int? meetingId, int? classificationId, int groupId, int startIndex, DateTime? startDate, DateTime? endDate)
        {
            IEnumerable<FileRevision> docs = _repositoryFacade.FileBaseRepository.Get<FileRevision>().Where(df => df.Meeting.GroupId == groupId)
                    .Where(df => df.Status == FileStatus.Accepted || df.Doc.OriginatorId.Equals(_repositoryFacade.UserRepository.Get()
                    .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser))
                    .Nationality.Id)).OrderBy(df => df.Id);
            int maxCount;
            List<ChangeProposal> changeProposals=null;
            if (configItemId != null)
            {
                changeProposals = _repositoryFacade.DocumentRepository.Get<ChangeProposal>().ToList();
            }
            docs = DocumentFilter.FilterDocumentsList(docTypeId, configItemId, meetingId, classificationId, docs.ToList(), startDate, endDate,changeProposals, out maxCount).Skip(startIndex).Take(20);
            List<DocumentsViewModel> documents = docs.Select(ConvertToViewModel).ToList();

            if (documents.Any())
            {
                documents.First().MaxCount = maxCount;
            }
            else
            {
                documents.Add(new DocumentsViewModel { Name = "No Documents in this group available for viewing." });
            }

            return PartialView("DisplayTemplates/_DocumentsDisplaytablePartial", documents);
        }

        /// <summary>
        /// populates filters available for document selection
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpPost]
        public PartialViewResult PopulateFilters(int groupId)
        {
            MultiLinkDocumentsViewModel model = new MultiLinkDocumentsViewModel
            {
                DocTypes = _repositoryFacade.DocTypeRepository.Get().ToList(),
                Items = _repositoryFacade.ConfigItemRepository.Get().Where(ci => ci.GroupId.Equals(groupId)).ToList(),
                Meetings = _repositoryFacade.MeetingRepository.Get().Where(m => m.GroupId.Equals(groupId)).OrderByDescending(m => m.Start).ToList(),
                Classifications = _repositoryFacade.ClassificationRepository.Get().ToList(),
                StartDate = new DateTime(),
                EndDate = new DateTime()
            };
            return PartialView("_SelectionDropDownsPartial", model);
        }


        #endregion

        #region Converters
        /// <summary>
        /// convert file object to DocumentsViewModel
        /// </summary>
        /// <param name="docFile"></param>
        /// <returns></returns>
        private DocumentsViewModel ConvertToViewModel(FileRevision docFile)
        {
            DocumentsViewModel docView = new DocumentsViewModel
            {
                Name = docFile.Name,
                Revision = docFile.RevisionNumber,
                Status = docFile.Status,
                DocTypeId = docFile.Doc.DocTypeId,
                DocId = docFile.Id,
                Group = docFile.Meeting.Group.Name,
            };

            return docView;
        }


        /// <summary>
        /// Convert file object to PendingDocumentsViewModel
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        private PendingDocumentsViewModel ConvertToPendingDocsViewModel(Document file)
        {
            PendingDocumentsViewModel docView = new PendingDocumentsViewModel
            {
                docId = file.Id,
                //Name = file.Name,
            };

            return docView;
        }

        /// <summary>
        /// convert revision object to RevisionViewModel
        /// </summary>
        /// <param name="revision"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private RevisionHistoryViewModel ConvertToRevisionViewModel(FileRevision revision, User user)
        {
            RevisionHistoryViewModel viewModel = new RevisionHistoryViewModel
            {
                //DocFile = revision.DocFile,
               // MeetingNumber = revision.DocFile.Meeting.Number,
               // RevisionDate = revision.RevisionDate,
               // RevisionNumber = revision.Revision,
                linkAvailable = false,
            };

            //if (user.Nationality.Id == revision.DocFile.NationId || revision.DocFile.Status == FileStatus.Accepted)
                viewModel.linkAvailable = true;

            return viewModel;
        }

        /// <summary>
        /// convert comment sheet object to CommentSheetViewModel
        /// </summary>
        /// <param name="sheet"></param>
        /// <returns></returns>
        private CommentSheetViewModel ConvertToCommentSheetViewModel(FileRevision sheet)
        {
            CommentSheetViewModel model = new CommentSheetViewModel
            {
                AcceptedDate = sheet.AcceptedDate.Equals(FileBase.MinDateTime) ? "" : sheet.AcceptedDate.ToShortDateString(),
                MeetingNumber = _repositoryFacade.MeetingRepository.Get(sheet.MeetingId).Number,
                Name = _repositoryFacade.FileBaseRepository.Get<FileRevision>(sheet.Id).Name,
                Nation = _repositoryFacade.ParticipatingEntityRepository.Get(sheet.Doc.OriginatorId).Abbreviation,
                Status = Enum.GetName(typeof(CommentStatus), sheet.Status),
                SheetId = sheet.Id
            };

            return model;
        }
        #endregion
    }
}