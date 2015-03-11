using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.Domain.Services.MembershipService;
using User = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.App.Web.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly RepositoryFacade _repositoryFacade;
        private readonly IMembershipService _membershipService;
        private readonly ProfileService _profileService;

        private readonly ILogger m_logger;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repositoryFacade"></param>
        /// <param name="membershipService"></param>
        /// <param name="profileService"></param>
        /// <param name="logger"></param>
        public DocumentsController(RepositoryFacade repositoryFacade, IMembershipService membershipService, ProfileService profileService, ILogger logger)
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
        [GroupSideBar("groupId")]
        public ActionResult Index(int groupId)
        {
            throw new NotImplementedException();
            // User user = _repositoryFacade.UserRepository.Get().First(u =>u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService,
            //                     _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));
            // var fullDocList = _repositoryFacade.RevisionRepository.Get(r=>r.Meeting.Group.Id == groupId &&
            //     (r.Status == RevisionStatus.Accepted || r.Document.SourceId ==user.Nationality.Id))
            //     .OrderBy(f => f.DocumentId);

            //List<DocumentsViewModel> documents = fullDocList.Skip(0).Take(20).Select(ConvertToViewModel).ToList();

            // if (documents.Any())
            // {
            //     documents.First().Group = _repositoryFacade.GroupRepository.Get(groupId).Name;
            //     documents.First().GroupId = groupId;
            //     documents.First().StartIndex = 0;
            //     documents.First().MaxCount = fullDocList.Count();
            // }
            // else
            // {
            //     documents.Add(new DocumentsViewModel
            //     {
            //         Name = "No Documents in this group available for viewing.",
            //         Group = _repositoryFacade.GroupRepository.Get(groupId).Name,
            //         GroupId = groupId
            //     });
            // }
            // return View(documents);
        }

        /// <summary>
        /// display list of pending documents
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult PendingDocuments(int groupId)
        {
            throw new NotImplementedException();
            //User user = _repositoryFacade.UserRepository.Get()
            //    .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));

            //List<PendingDocumentsViewModel> pendingDocuments = (from d in _repositoryFacade.DocumentRepository.Get()
            //                                                    join fr in _repositoryFacade.RevisionRepository.Get() on d.Id equals fr.DocumentId
            //    where fr.Meeting.GroupId.Equals(groupId) where fr.Status.Equals(RevisionStatus.Pending) where d.SourceId.Equals(user.Nationality.Id)
            //    select fr).OrderBy(fr=>fr.Id).Select(ConvertToPendingDocsViewModel).ToList();

            //if (!pendingDocuments.Any())
            //{
            //    pendingDocuments.Add(new PendingDocumentsViewModel { Name = "No Documents Pending." });
            //}
            //pendingDocuments.First().Group = _repositoryFacade.GroupRepository.Get(groupId).Name;
            //pendingDocuments.First().Nation = user.Nationality.Name;
            //pendingDocuments.First().Role = (int)_repositoryFacade.AccountRepository.Get().First(a => a.User.Equals(user)).Role;


            //return View(pendingDocuments);
        }

        /// <summary>
        /// Display document details
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        [GroupSideBar("docId", GroupSource.DocumentFileId)]
        public ActionResult Document(int docId)
        {
            //bool fileNotFound = false;
            //Cookie cookie = (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE];
            //Revision docFile = _repositoryFacade.RevisionRepository.Get(docId);
            //DocumentsViewModel docView = ConvertToViewModel(docFile);
            //docView.FileExists = true;
            //string fileName = string.Format("{0}{1}", docFile.File.Name, docFile.File.Type.FileExtension);
            //User user = _repositoryFacade.UserRepository.Get()
            //    .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));
            //try
            //{
            //    docView.Available = SharePointFileHandler.CheckDocumentAvailability(fileName, docFile.Meeting.Group.Name,
            //        user.Email, cookie, m_logger);
            //}
            //catch (ServerException ex)
            //{
            //    if (ex.ServerErrorTypeName.Equals("System.IO.FileNotFoundException"))
            //    {
            //        docView.Available = false;
            //        fileNotFound = true;
            //        docView.FileExists = false;
            //    }
            //    else
            //    {
            //        throw;
            //    }
            //}

            //docView.Revisable = !fileNotFound && (docFile.Document.SourceId.Equals(user.Nationality.Id) && docFile.Status.Equals(RevisionStatus.Accepted));
            
            //docView.Classification = _repositoryFacade.ClassificationRepository.Get(docFile.ClassificationId).Name;
            //docView.Releasability = _repositoryFacade.ReleasabilityRepository.Get(docFile.ReleasabilityId).Name;
            //docView.Title = docFile.Title;
            //docView.UserRole = (int)_repositoryFacade.AccountRepository.Get().First(a => a.User.Equals(user)).Role;

            //if (docFile.Document.DocumentType.Abbreviation.Equals("CP"))
            //{
            //    ChangeProposal cp = _repositoryFacade.DocumentRepository.Get<ChangeProposal>(docFile.DocumentId);
            //    docView.ConfigurationItem = cp.ConfigurationItem.Name;
                
            //    List<MovementHistory> movements = _repositoryFacade.MovementHistoryRepository.Get().Where(mh => mh.ChangePropId.Equals(cp.Id)).ToList();
            //    docView.Movements = new List<MovementHistoryViewModel>(movements.Count);
            //    foreach (MovementHistory movement in movements)
            //    {
            //        docView.Movements.Add(new MovementHistoryViewModel
            //        {
            //            MovementName = movement.Movemnt.Name,
            //            MeetingNumber = _repositoryFacade.MeetingRepository.Get(movement.MeetingId).Number,
            //            MovedTime = movement.MovedTime
            //        });
            //    }

            //    docView.CommentSheets = (from fr in _repositoryFacade.RevisionRepository.Get()
            //        join cs in _repositoryFacade.DocumentRepository.Get<CommentSheet>() on fr.DocumentId equals cs.Id
            //        where cs.ChangeProposalId.Equals(cp.Id)
            //        select ConvertToCommentSheetViewModel(fr)).ToList();

            //    //List<MultiDocumentGroup> multiLinks = (from fr in _repositoryFacade.RevisionRepository.Get()
            //    //    join ml in _repositoryFacade.DocumentRepository.Get<MultiDocumentGroup>() on fr.DocumentId equals ml.Id
            //    //    where ml.Id.Equals(cp.Id) select ml).ToList();

            //    //    if (multiLinks.Any())
            //    //    {
            //    //        docView.MlDocumentFiles = (from fr in _repositoryFacade.RevisionRepository.Get()
            //    //            join ml in _repositoryFacade.DocumentRepository.Get<MultiDocumentGroup>() on fr.DocumentId equals ml.Id
            //    //            where ml.GroupNumber.Equals(multiLinks.First().GroupNumber) select fr).ToList();
            //    //    }

            //}
            //docView.Revisions = _repositoryFacade.RevisionRepository.Get().Where(fr => fr.DocumentId.Equals(docFile.DocumentId))
            //        .Select(fr => ConvertToRevisionViewModel(fr, user)).ToList();

            //return View(docView);

            throw new NotImplementedException();
        }

        /// <summary>
        /// display checked out document view
        /// </summary>
        /// <param name="documentId"></param>
        /// <param name="uploaded"></param>
        /// <returns></returns>
        [GroupSideBar("documentId", GroupSource.DocumentFileId)]
        public ActionResult CheckedOutDocument(int documentId, bool uploaded)
        {
            DocumentsViewModel model = ConvertToViewModel(_repositoryFacade.RevisionRepository.Get(documentId));
            string fileLocation = string.Empty;
            string fileName = string.Format("{0}{1}", model.Name, _repositoryFacade.FileRepository.Get(documentId).Type.FileExtension);
            string result = string.Empty;

            if (!uploaded)
                result = LocalAndSharePointFileManager.CheckoutDocument(model.Group, fileName, true, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation, m_logger);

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
            Revision doc = _repositoryFacade.RevisionRepository.Get(docId);
            doc.Status=RevisionStatus.Draft;
            _repositoryFacade.RevisionRepository.Save(doc);
            return RedirectToAction("PendingDocuments", "Documents", new { groupId = _repositoryFacade.RevisionRepository.Get(docId).Meeting.GroupId });
        }

        /// <summary>
        /// request a document to be published
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        public ActionResult RequestPublish(int docId)
        {
            Revision doc = _repositoryFacade.RevisionRepository.Get(docId);
            doc.Status=RevisionStatus.Pending;
            _repositoryFacade.RevisionRepository.Save(doc);

            return RedirectToAction("Document", new { docId });
        }

        /// <summary>
        /// publish a pending document
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        public ActionResult ApproveDocument(int docId)
        {
            
            //Revision doc = _repositoryFacade.RevisionRepository.Get(docId);
            //FileType pdf = _repositoryFacade.FileTypeRepository.Get().First(ft => ft.TypeName.Equals("PDF"));
            //FileType current = _repositoryFacade.FileTypeRepository.Get(doc.Document.DocumentType.FileTypeId);
            //Cookie cookie = (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE];

            //// send existing document into the method, altered document is returned along with the result message
            //string result = LocalAndSharePointFileManager.PublishDocumentAsPdf(doc, pdf, current, cookie, out doc, m_logger);

            //if (!result.Equals(LocalAndSharePointFileManager.Success))
            //{
            //    string error = string.Format("Unable to Publish Document at this time");

            //    if (Session["error"] != null)
            //        Session["error"] = error;
            //    else
            //        Session.Add("error", error);

            //    return RedirectToAction("Error", "Home");
            //}

            //_repositoryFacade.DocumentRepository.Save(doc.Document);
            //_repositoryFacade.RevisionRepository.Save(doc);

            //if (doc.RevisionNumber > 0)
            //{
            //    Revision lastRevision = _repositoryFacade.RevisionRepository.Get()
            //        .Where(rh =>rh.DocumentId.Equals(doc.DocumentId) && rh.RevisionNumber.Equals(doc.RevisionNumber - 1))
            //        .Select(rh => rh).First();
                
            //    List<DocumentVotingLink> lastLinks = _repositoryFacade.DocumentVotingLinkRepository.Get().Where(dv => dv.RevisionId.Equals(lastRevision.Id)).ToList();

            //    if (lastLinks.Any())
            //    {
            //        DocumentVotingLink lastLink = lastLinks.First();
            //        lastLink.EndVoting();
            //        _repositoryFacade.DocumentVotingLinkRepository.Save(lastLink);
            //    }
            //}

            //if (doc.Document.DocumentType.Abbreviation.Equals("CP"))
            //{
            //    List<VotingPeriod> activeVotes = _repositoryFacade.VotingRepository.Get(doc.Meeting.Group).Where(v => v.Active).ToList();
            //    if (activeVotes.Any())
            //    {
            //        VotingPeriod vote = activeVotes.First();
            //        DocumentVotingLink link = new DocumentVotingLink(doc.Id, vote.Id, vote.PeriodEnd);
            //        _repositoryFacade.DocumentVotingLinkRepository.Save(link);
            //    }
            //}

            //return RedirectToAction("PendingDocuments", new { groupId = _repositoryFacade.RevisionRepository.Get(docId).Meeting.GroupId });
            throw new NotImplementedException();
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
            Revision docFile = _repositoryFacade.RevisionRepository.Get(docId);
            string fileLocation;
            string fileName = string.Format("{0}{1}", docFile.File.Name, docFile.File.Type.FileExtension);
            string result = LocalAndSharePointFileManager.CheckoutDocument(docFile.Meeting.Group.Name, fileName, true, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation, m_logger);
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
            Revision docFile = _repositoryFacade.RevisionRepository.Get(docId);        
            string fileLocation;
            string fileName = string.Format("{0}{1}", docFile.File.Name, docFile.File.Type.FileExtension);
            string result = LocalAndSharePointFileManager.CheckoutDocument(docFile.Meeting.Group.Name, fileName, false, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation, m_logger);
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
            Revision docFile = _repositoryFacade.RevisionRepository.Get(docId);
            ActionResult view = null;
            string result;
            string fileName = string.Format("{0}{1}", docFile.File.Name, docFile.File.Type.FileExtension);
            switch (action)
            {
                case (int)SharepointActionEnum.Discard:
                    result = LocalAndSharePointFileManager.DiscardCheckoutAndDeleteLocalFile(docFile.Meeting.Group.Name, fileName, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], m_logger);
                    view = Json(result.Equals(LocalAndSharePointFileManager.Success)
                        ? Url.Action("Index", "Documents", new { groupId = docFile.Meeting.Group.Id }) : result);
                    break;
                case (int)SharepointActionEnum.CheckIn:
                    result =
                        LocalAndSharePointFileManager.CheckInDocumentChangesWithDescription(docFile.Meeting.Group.Name, fileName, message,
                            _repositoryFacade.UserRepository.Get()
                            .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser))
                            .Email, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], m_logger);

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

            var docfile = _repositoryFacade.RevisionRepository.Get(docId);
            
            if (docfile != null)
            {
                string fileName = string.Format("{0}{1}", docfile.File.Name, docfile.File.Type.FileExtension);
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
            //IEnumerable<Revision> docs = _repositoryFacade.RevisionRepository.Get().Where(df => df.Meeting.GroupId == groupId)
            //        .Where(df => df.Status == RevisionStatus.Accepted || df.Document.SourceId.Equals(_repositoryFacade.UserRepository.Get()
            //        .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser))
            //        .Nationality.Id)).OrderBy(df => df.Id);
            //int maxCount;
            //List<ChangeProposal> changeProposals=null;
            //if (configItemId != null)
            //{
            //    changeProposals = _repositoryFacade.DocumentRepository.Get<ChangeProposal>().ToList();
            //}
            //docs = DocumentFilter.FilterDocumentsList(docTypeId, configItemId, meetingId, classificationId, docs.ToList(), startDate, endDate,changeProposals, out maxCount).Skip(startIndex).Take(20);
            //List<DocumentsViewModel> documents = docs.Select(ConvertToViewModel).ToList();

            //if (documents.Any())
            //{
            //    documents.First().MaxCount = maxCount;
            //}
            //else
            //{
            //    documents.Add(new DocumentsViewModel { Name = "No Documents in this group available for viewing." });
            //}

            //return PartialView("DisplayTemplates/_DocumentsDisplaytablePartial", documents);
            throw new NotImplementedException();
        }

        /// <summary>
        /// populates filters available for document selection
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpPost]
        public PartialViewResult PopulateFilters(int groupId)
        {
            //MultiLinkDocumentsViewModel model = new MultiLinkDocumentsViewModel
            //{
            //    DocTypes = _repositoryFacade.DocTypeRepository.Get().ToList(),
            //    Items = _repositoryFacade.ConfigItemRepository.Get().Where(ci => ci.GroupId.Equals(groupId)).ToList(),
            //    Meetings = _repositoryFacade.MeetingRepository.Get().Where(m => m.GroupId.Equals(groupId)).OrderByDescending(m => m.Start).ToList(),
            //    Classifications = _repositoryFacade.ClassificationRepository.Get().ToList(),
            //    StartDate = new DateTime(),
            //    EndDate = new DateTime()
            //};
            //return PartialView("_SelectionDropDownsPartial", model);
            throw new NotImplementedException();
        }


        #endregion

        #region Converters
        /// <summary>
        /// convert file object to DocumentsViewModel
        /// </summary>
        /// <param name="docFile"></param>
        /// <returns></returns>
        private DocumentsViewModel ConvertToViewModel(Revision docFile)
        {
            //DocumentsViewModel docView = new DocumentsViewModel
            //{
            //    Name = docFile.File.Name,
            //    Revision = docFile.RevisionNumber,
            //    Status = docFile.Status,
            //    DocTypeId = docFile.Document.DocumentTypeId,
            //    DocId = docFile.Id,
            //    Group = docFile.Meeting.Group.Name,
            //};

            //return docView;
            throw new NotImplementedException();
        }


        /// <summary>
        /// Convert file object to PendingDocumentsViewModel
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        private PendingDocumentsViewModel ConvertToPendingDocsViewModel(Revision file)
        {
            PendingDocumentsViewModel docView = new PendingDocumentsViewModel
            {
                docId = file.Id,
                Name = file.File.Name,
            };

            return docView;
        }

        /// <summary>
        /// convert revision object to RevisionViewModel
        /// </summary>
        /// <param name="revision"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private RevisionHistoryViewModel ConvertToRevisionViewModel(Revision revision, User user)
        {
            //RevisionHistoryViewModel viewModel = new RevisionHistoryViewModel
            //{
            //    DocFile = revision,
            //    MeetingNumber = revision.Meeting.Number,
            //    RevisionDate = revision.File.UploadedDate,
            //    RevisionNumber = revision.RevisionNumber,
            //    linkAvailable = false,
            //};

            //if (user.Nationality.Id == revision.Document.SourceId || revision.Status == RevisionStatus.Accepted)
            //    viewModel.linkAvailable = true;

            //return viewModel;
            throw new NotImplementedException();
        }

        /// <summary>
        /// convert comment sheet object to CommentSheetViewModel
        /// </summary>
        /// <param name="sheet"></param>
        /// <returns></returns>
        private CommentSheetViewModel ConvertToCommentSheetViewModel(Revision sheet)
        {
            //CommentSheetViewModel model = new CommentSheetViewModel
            //{
            //    AcceptedDate = sheet.AcceptedDate ==null ? "" : sheet.AcceptedDate.Value.ToShortDateString(),
            //    MeetingNumber = sheet.Meeting.Number,
            //    Name = sheet.File.Name,
            //    Nation = sheet.Document.Originator.Abbreviation,
            //    Status = Enum.GetName(typeof(CommentStatus), sheet.Status),
            //    SheetId = sheet.Id
            //};

            //return model;
            throw new NotImplementedException();
        }
        #endregion
    }
}