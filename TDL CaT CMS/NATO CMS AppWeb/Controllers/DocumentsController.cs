using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Group = Nato.Cms.Models.Domain.Group;
using User = Nato.Cms.Models.Domain.User;
using SharePointFile = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with existing documents.
    /// </summary>
    public class DocumentsController : CmsController
    {
        private readonly IMailHandler m_mailHandler;
        private readonly IUrlService m_urlService;

        /// <summary>
        /// Creates a new instance of the Documents controller.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for working with DB data.</param>
        /// <param name="membershipService">Service to use for interacting with ASP.NET membership.</param>
        /// <param name="profileService">Service to use for interacting with ASP.NET profiles.</param>
        /// <param name="mailHandler">Service to use for sending emails.</param>
        /// <param name="urlService">Service to use for creating URLs to the system.</param>
        public DocumentsController(ILogger logger, UnitOfWork unitOfWork,
            IMembershipService membershipService, IProfileService profileService,
            IMailHandler mailHandler, IUrlService urlService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            m_mailHandler = mailHandler;
            m_urlService = urlService;
        }

        /// <summary>
        /// Gets a view containing a table of draft documents.
        /// </summary>
        /// <param name="id">Database ID of the group to get the drafts for.</param>
        /// <returns>View containing a table of draft documents the current user can view.</returns>
        [HttpGet]
        [RequireUserInGroup("id")]
        [GroupSideBar("id")]
        public ActionResult Drafts(int id)
        {
            var result = default(ActionResult);

            var group = GetRepository<Group>().Get(id);
            var currentUser = GetCurrentUser();
            var userRole = currentUser.GetRoleInGroup(group);

            var draftRevisions = GetRepository<Revision>().Get(revision =>
                revision.Status == RevisionStatus.Draft
                && revision.Meeting.Group.Id == group.Id);

            switch (userRole)
            {
                case Account.Roles.Administrator:
                case Account.Roles.Manager:
                    //Group administrators / managers can see all draft documents for the group, no filtering needed.
                    break;
                case Account.Roles.HeadOfDelegation:
                case Account.Roles.User:
                    //HoDs and users can only see drafts for their own nationality; filter results here.
                    draftRevisions = draftRevisions.Where(revision =>
                        revision.Document.Originator.Id == currentUser.CmsUser.GetParticipatingEntity().Id);
                    break;
                default:
                    throw new NotImplementedException(string.Format("Current users role ({0}) is not implemented.", userRole));
            }

            draftRevisions = draftRevisions.OrderBy(revision => revision.Document.Title);

            result = View("Drafts", GetDocumentDraftListViewModel(group, draftRevisions));

            return result;
        }

        /// <summary>
        /// Gets the view model for the Drafts table view.
        /// </summary>
        /// <param name="group">The group the drafts table is for.</param>
        /// <param name="draftRevisions">Draft revisions to use in the table.</param>
        /// <returns>View model containing passed draft revisions.</returns>
        private DocumentDraftListViewModel GetDocumentDraftListViewModel(Group group, IEnumerable<Revision> draftRevisions)
        {
            var viewModel = new DocumentDraftListViewModel
            {
                Group = group.Name,
                Drafts = ConvertRevisionsToDocumentDraftViewModels(draftRevisions)
            };

            return viewModel;
        }

        /// <summary>
        /// Gets an enumerable of view models for a specific entry in the draft documents list.
        /// </summary>
        /// <param name="draftRevisions">Draft revisions to convert to view models.</param>
        /// <returns>IEnumerable of view models for each draft revision.</returns>
        private IEnumerable<DocumentDraftListItemViewModel> ConvertRevisionsToDocumentDraftViewModels(IEnumerable<Revision> draftRevisions)
        {
            var viewModels = draftRevisions.Select(revision => new DocumentDraftListItemViewModel
            {
                DocumentId = revision.Document.Id,
                Title = revision.Document.Title,
                DraftDocumentNumber = string.Format("{0}-R{1}", revision.Document.DocumentNumberBase, revision.RevisionNumber),
                Classification = revision.Classification.Name,
                Owner = revision.Document.Originator.Abbreviation,
                Type = revision.Document.Type.Name
            });

            return viewModels;
        }

        private IEnumerable<User> GetDraftUsers(Group group, DocumentOwner owner)
        {
            var users = GetRepository<Account>().Get(account =>
                account.Group.Id == group.Id
                && account.Status == Account.AccountStatus.Activated
                && account.Role != Account.Roles.Administrator
                && account.Role != Account.Roles.Manager)
                .Select(account => account.User).ToList();

            var draftUsers = users.Where(user => user.GetParticipatingEntity().Id == owner.Id).ToList();

            return draftUsers;
        }

        private bool UserCanEditDrafts(SystemUser user, Group group, DocumentOwner participatingEntity)
        {
            var userCanEditDrafts = false;

            var userRoleInGroup = user.GetRoleInGroup(group);

            switch (userRoleInGroup)
            {
                case Account.Roles.Administrator:
                case Account.Roles.Manager:
                    userCanEditDrafts = true;
                    break;
                case Account.Roles.HeadOfDelegation:
                case Account.Roles.User:
                    userCanEditDrafts = user.CmsUser.GetParticipatingEntity().Id == participatingEntity.Id;
                    break;
            }

            return userCanEditDrafts;
        }

        /// <summary>
        /// Checks the draft revision of a document out of SharePoint to the current user.
        /// </summary>
        /// <param name="id">The ID of the document within the database.</param>
        /// <returns>Redirect to Document details page with success message in TempData. Error view otherwise.</returns>
        [HttpGet]
        [RequireUserInGroupFromDocumentId("id")]
        public ActionResult DraftCheckOut(int id)
        {
            var result = default(ActionResult);

            try
            {
                var document = GetRepository<Document>().Get(id);
                var revision = document.GetDraft();

                if (revision == null)
                {
                    throw new Exception("No draft revision.");
                }

                if (!UserCanEditDrafts(GetCurrentUser(), revision.Meeting.Group, document.Originator))
                {
                    throw new UnauthorizedAccessException(
                        "User does not have the correct permissions to check out the draft.");
                }

                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), Logger);
                var context = sharePointFactory.GetSharePointContext();

                var documentSharePointConnector = new DocumentSharePointConnector(context);
                documentSharePointConnector.CheckOutDraft(revision);

                var notificationService = new NotificationService(GetRepository<Notification>(), m_mailHandler, m_urlService);
                var usersToNotify = GetDraftUsers(revision.Meeting.Group, revision.Document.Originator);
                foreach (var user in usersToNotify)
                {
                    notificationService.CreateNotification(user, Notification.Categories.Information,
                        string.Format("Draft document '{0}' has been checked out by {1} {2}.",
                        document.Title, GetCurrentUser().FirstName, GetCurrentUser().LastName), "Documents", "Document", document.Id);
                }

                TempData["CheckOutSuccess"] = true;
                result = RedirectToAction("Document", new { id });
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode == SharePointErrorCode.FILE_CHECKED_OUT)
                {
                    var errorView = new ErrorAlertView
                    {
                        Title = "Document Not Checked Out",
                        Message = "The draft cannot be checked out as it has already been checked out."
                    };
                    result = errorView.ErrorViewResult;
                }
                else
                {
                    throw;
                }
            }
            catch (EntityNotFoundException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Document Not Found",
                    Message = "The requested document does not exist within the system."
                };
                result = errorView.ErrorViewResult;
            }

            return result;
        }

        [HttpGet]
        [RequireUserInGroupFromDocumentId("id")]
        public ActionResult DraftDiscardCheckOut(int id)
        {
            var result = default(ActionResult);

            try
            {
                var document = GetRepository<Document>().Get(id);
                var revision = document.GetDraft();

                if (revision == null)
                {
                    throw new Exception("No draft revision.");
                }

                if (!UserCanEditDrafts(GetCurrentUser(), revision.Meeting.Group, document.Originator))
                {
                    throw new UnauthorizedAccessException(
                        "User does not have the correct permissions to check out the draft.");
                }

                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), Logger);
                var context = sharePointFactory.GetSharePointContext();

                var documentSharePointConnector = new DocumentSharePointConnector(context);
                documentSharePointConnector.DraftDiscardCheckOut(revision);

                var notificationService = new NotificationService(GetRepository<Notification>(), m_mailHandler, m_urlService);
                var usersToNotify = GetDraftUsers(revision.Meeting.Group, revision.Document.Originator);
                foreach (var user in usersToNotify)
                {
                    notificationService.CreateNotification(user, Notification.Categories.Information,
                        string.Format("The check out on draft document '{0}' has been discarded by {1} {2}.",
                        document.Title, GetCurrentUser().FirstName, GetCurrentUser().LastName), "Documents", "Document", document.Id);
                }

                TempData["DiscardCheckOutSuccess"] = true;
                result = RedirectToAction("Document", new { id });
            }
            catch (EntityNotFoundException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Document Not Found",
                    Message = "The requested document does not exist within the system."
                };
                result = errorView.ErrorViewResult;
            }

            return result;
        }

        [HttpGet]
        [RequireUserInGroupFromDocumentId("id")]
        public ActionResult ViewDraft(int id)
        {
            var result = default(ActionResult);

            try
            {
                var document = GetRepository<Document>().Get(id);
                var revision = document.GetDraft();

                if (revision == null)
                {
                    throw new Exception("No draft revision.");
                }

                if (!UserCanEditDrafts(GetCurrentUser(), revision.Meeting.Group, document.Originator))
                {
                    throw new UnauthorizedAccessException("User does not have the correct permissions to download the draft.");
                }

                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), Logger);
                var context = sharePointFactory.GetSharePointContext();

                var documentSharePointConnector = new DocumentSharePointConnector(context);
                var documentStream = documentSharePointConnector.GetDraftStream(revision);

                result = new FileStreamResult(documentStream, BaseDocumentCreator.WORD_DOCUMENT_CONTENT_TYPE)
                {
                    FileDownloadName = revision.File.FullFileName
                };
            }
            catch (EntityNotFoundException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Document Not Found",
                    Message = "The requested document does not exist within the system."
                };
                result = errorView.ErrorViewResult;
            }

            return result;
        }

        [HttpPost]
        [RequireUserInGroupFromDocumentId("Id")]
        public ActionResult CheckInDraft(DocumentCheckInViewModel model)
        {
            var result = default(ActionResult);

            try
            {
                var document = GetRepository<Document>().Get(model.Id);
                var revision = document.GetDraft();

                if (revision == null)
                {
                    throw new Exception("No draft revision.");
                }

                if (!UserCanEditDrafts(GetCurrentUser(), revision.Meeting.Group, document.Originator))
                {
                    throw new UnauthorizedAccessException("User does not have the correct permissions to check in the draft.");
                }

                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), Logger);
                var context = sharePointFactory.GetSharePointContext();

                var documentSharePointConnector = new DocumentSharePointConnector(context);
                documentSharePointConnector.CheckInDraft(revision, model.Document.InputStream, model.CheckInMessage, UnitOfWork, GetCurrentUser());

                var notificationService = new NotificationService(GetRepository<Notification>(), m_mailHandler, m_urlService);
                var usersToNotify = GetDraftUsers(revision.Meeting.Group, revision.Document.Originator);
                foreach (var user in usersToNotify)
                { 
                    notificationService.CreateNotification(user, Notification.Categories.Information,
                        string.Format("Draft document {0} has been checked in by {1} {2}.",
                        document.Title, GetCurrentUser().FirstName, GetCurrentUser().LastName), "Documents", "Document", document.Id);
                }

                TempData["CheckInSuccess"] = true;
                result = RedirectToAction("Document", new { id = model.Id });
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode == SharePointErrorCode.FILE_NOT_CHECKED_OUT_TO_USER)
                {
                    var errorView = new ErrorAlertView
                    {
                        Title = "Document Not Checked In",
                        Message = "The draft cannot be checked in as it has already been checked in."
                    };
                    result = errorView.ErrorViewResult;
                }
                else
                {
                    throw;
                }
            }
            catch (EntityNotFoundException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Document Not Found",
                    Message = "The requested document does not exist within the system."
                };
                result = errorView.ErrorViewResult;
            }

            return result;
        }

        #region View Actions

        /// <summary>
        /// display list of pending documents
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult PendingDocuments(int groupId)
        {
            var user = GetCurrentUser();

            var pendingDocuments = new PendingDocumentsViewModel();
            var group = GetRepository<Group>().Get(groupId);
            pendingDocuments.Group = group.Name;
            pendingDocuments.Nation = user.Nationality.Name;
            pendingDocuments.UserRole = user.GetRoleInGroup(group);

            var userRepresentingEntityId = user.CmsUser.GetParticipatingEntity().Id;

            var pendingDocumentDetails = GetRepository<Revision>()
                .Get(r => r.Meeting.Group.Id == groupId
                          && r.Status == RevisionStatus.ApprovalPending &&
                          r.Document.Originator.Id == userRepresentingEntityId).Select(ConvertToPendingDocsViewModel);


            pendingDocuments.PendingDocuments = pendingDocumentDetails;
            return View(pendingDocuments);
        }

        /// <summary>
        /// Display document details
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [GroupSideBar("id", GroupSource.DocumentFileId)]
        public ActionResult Document(int id)
        {
            var document = GetRepository<Document>().Get(id);
            var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), Logger);

            var builderFactory = new DocumentViewModelBuilderFactory();
            var builder = builderFactory.GetBuilder(document);
            var viewModel = builder.Build(document, GetCurrentUser(),
                sharePointFactory.GetSharePointContext(), MembershipService, ProfileService, UnitOfWork);

            return View(builder.ViewName, viewModel);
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
            DocumentsViewModel model = ConvertToViewModel(GetRepository<Revision>().Get(documentId));
            string fileLocation = string.Empty;
            var extension = GetRepository<Cms.Models.Domain.File>().Get(documentId).Type.Extension;
            string fileName = string.Format("{0}{1}", model.Name, extension);
            string result = string.Empty;

            if (!uploaded)
                result = LocalAndSharePointFileManager.CheckoutDocument(model.Group, fileName, true, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation, Logger);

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
            Revision doc = GetRepository<Revision>().Get(docId);
            doc.Status = RevisionStatus.Draft;
            GetRepository<Revision>().Save(doc);
            return RedirectToAction("PendingDocuments", "Documents", new { groupId = GetRepository<Revision>().Get(docId).Meeting.GroupId });
        }

        /// <summary>
        /// request a document to be published
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        public ActionResult RequestPublish(int docId)
        {
            Revision doc = GetRepository<Revision>().Get(docId);
            doc.Status = RevisionStatus.ApprovalPending;
            GetRepository<Revision>().Save(doc);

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
            Revision docFile = GetRepository<Revision>().Get(docId);
            string fileLocation;
            string fileName = string.Format("{0}{1}", docFile.File.Name, docFile.File.Type.Extension);
            string result = LocalAndSharePointFileManager.CheckoutDocument(docFile.Meeting.Group.Name, fileName, true, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation, Logger);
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
            Revision docFile = GetRepository<Revision>().Get(docId);
            string fileLocation;
            string fileName = string.Format("{0}{1}", docFile.File.Name, docFile.File.Type.Extension);
            string result = LocalAndSharePointFileManager.CheckoutDocument(docFile.Meeting.Group.Name, fileName, false, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], out fileLocation, Logger);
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
            Revision docFile = GetRepository<Revision>().Get(docId);
            ActionResult view = null;
            string result;
            string fileName = string.Format("{0}{1}", docFile.File.Name, docFile.File.Type.Extension);
            switch (action)
            {
                case (int)SharepointActionEnum.Discard:
                    result = LocalAndSharePointFileManager.DiscardCheckoutAndDeleteLocalFile(docFile.Meeting.Group.Name, fileName, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], Logger);
                    view = Json(result.Equals(LocalAndSharePointFileManager.Success)
                        ? Url.Action("Index", "Documents", new { groupId = docFile.Meeting.Group.Id }) : result);
                    break;
                case (int)SharepointActionEnum.CheckIn:
                    result =
                        LocalAndSharePointFileManager.CheckInDocumentChangesWithDescription(docFile.Meeting.Group.Name, fileName, message,
                            GetRepository<User>().Get()
                            .First(u => u.Equals(GetCurrentUser().CmsUser))
                            .Email, (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE], Logger);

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

            var docfile = GetRepository<Revision>().Get(docId);

            if (docfile != null)
            {
                string fileName = string.Format("{0}{1}", docfile.File.Name, docfile.File.Type.Extension);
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
            //DocTypes = _repositoryFacade.DocumentTypeRepository.Get().ToList(),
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
        private PendingDocumentDetailsViewModel ConvertToPendingDocsViewModel(Revision file)
        {
            PendingDocumentDetailsViewModel docView = new PendingDocumentDetailsViewModel
            {
                Id = file.Id,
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