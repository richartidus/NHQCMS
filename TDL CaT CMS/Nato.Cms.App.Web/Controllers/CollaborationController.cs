using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Logging;
using User = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for handling requests for document collaboration
    /// </summary>
    public class CollaborationController : CmsController
    {
        /// <summary>
        /// Service for interacting with SharePoint files.
        /// </summary>
        private readonly IDocumentService _sharePointDocumentService;

        /// <summary>
        /// Document service the controller will use
        /// </summary>
        private readonly CollaborationService _collaborationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="notificationService">Service to use for creating notifications.</param>
        /// <param name="sharePointDocumentService">Service to use when interacting with SharePoint files.</param>
        public CollaborationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            INotificationService notificationService,
            IDocumentService sharePointDocumentService)
            : base(logger, unitOfWork)
        {
            _sharePointDocumentService = sharePointDocumentService;
            _collaborationService = new CollaborationService(unitOfWork, new CollaborationMailSender(notificationService), logger);
        }

        /// <summary>
        /// Returns view for starting a collaboration phase for the document
        /// </summary>
        /// <param name="id">Id of the document</param>
        /// <returns>View for starting collaboration</returns>
        [HttpGet]
        public ActionResult Start(int id)
        {
            RequireUserCanStartCollaboration(id);

            var viewModel = new StartCollaborationViewModel()
            {
                DocumentId = id,
                EndDate = DateTime.UtcNow.Date
            };
            return PartialView("_StartCollaborationModal", viewModel);
        }

        /// <summary>
        /// Starts a collaboration phase using the data returned in the model.
        /// </summary>
        /// <param name="model">Model being returned to the controller</param>
        /// <returns>Result of the start collaboration action</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Start(StartCollaborationViewModel model)
        {
            RequireUserCanStartCollaboration(model.DocumentId);

            ActionResult returnAction = PartialView("_StartCollaborationModalBody", model);

            if (ModelState.IsValid)
            {
                var document = GetRepository<Document>().Get(model.DocumentId);

                if (CanCurrentUserStartCollaborationOnDocument(document))
                {
                    if (document.GetUnpublishedRevision() != null)
                    {
                        try
                        {
                            _collaborationService.StartCollaboration(
                                model.EndDate,
                                document.GetUnpublishedRevision(),
                                ConvertCollaboratorViewModels(model.Collaborators),
                                GetCurrentUser(),
                                model.Message);
                            returnAction = Json(new { success = true });
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError(string.Empty, ex.Message);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            "Document does not have a draft revision.  Cannot start collaboration");
                    }
                }
                else
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "You don't have permission to start collaboration on this document");
                }
            }

            return returnAction;
        }

        /// <summary>
        /// Query method that determines if current user can perform collaboration on a document
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        protected bool CanCurrentUserStartCollaborationOnDocument(Document document)
        {
            return document.CanStartCollaborationOnDocument(GetCurrentUser());
        }

        /// <summary>
        /// Requires that the current user can collaborate on a document.
        /// </summary>
        /// <param name="documentId">The database ID of the document to perform a collaboration action on.</param>
        private void RequireUserCanStartCollaboration(int documentId)
        {
            var document = GetRepository<Document>().Get(documentId);

            if (!CanCurrentUserStartCollaborationOnDocument(document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to start collaboration on the document.");
            }
        }

        /// <summary>
        /// Converts the provided collaborator view models into a corresponding collaborator domain object
        /// </summary>
        /// <param name="collaboratorViewModels"></param>
        /// <returns></returns>
        private IEnumerable<Collaborator> ConvertCollaboratorViewModels(
            IEnumerable<CollaboratorViewModel> collaboratorViewModels)
        {
            var collaborators = new List<Collaborator>();

            foreach (var collaboratorViewModel in collaboratorViewModels)
            {
                var user = GetRepository<User>().Get(collaboratorViewModel.UserId);
                var collaborator = new Collaborator(user, collaboratorViewModel.CollaborationRight);
                collaborators.Add(collaborator);
            }

            return collaborators;
        }

        /// <summary>
        /// Search list of users for names matching search text
        /// Filters out users who would not be able to work on the document due to releasability clauses
        /// </summary>
        /// <param name="documentId">Document to be collaborated on</param>
        /// <param name="searchText">Text to search for</param>
        /// <returns>Results of the search</returns>
        [HttpPost]
        public JsonResult SearchForCollaborator(int documentId, string searchText)
        {
            RequireUserCanStartCollaboration(documentId);

            var revision = GetRepository<Document>().Get(documentId).GetUnpublishedRevision();

            var eligibleUsers = GetEligibleUsers(revision, searchText);

            var collaborators = eligibleUsers
                .Select(
                    u => new
                    {
                        id = u.Id,
                        title = u.NatoRankTitle.Name,
                        name = string.Format("{0} {1}", u.FirstName, u.LastName),
                        nation = u.Nationality.Abbreviation
                    });

            return Json(collaborators, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns a list of user who have the right accessibility access.
        /// Will also filter out users who are from the same participating entity who have access to the group already
        /// </summary>
        /// <param name="revision"></param>
        /// <param name="searchText"></param>
        /// <returns></returns>
        private IEnumerable<User> GetEligibleUsers(Revision revision, string searchText)
        {
            var elgiblieUsers = default(IEnumerable<User>);

            if (revision.Document is CapabilityTeamDocument)
            {
                elgiblieUsers = GetEligibleUsersForCapabilityTeamDocument(revision, searchText);
            }
            else if (revision.Document is ImsDocument)
            {
                elgiblieUsers = GetEligibleUsersForImsDocument(revision, searchText);
            }
            else
            {
                throw new NotImplementedException(
                    string.Format("Cannot get eligible users for document type {0}.", revision.Document.GetType()));
            }

            return elgiblieUsers;
        }

        /// <summary>
        /// Returns a list of user who have the right accessibility access for a capability team document.
        /// Will also filter out users who are from the same participating entity who have access to the group already
        /// </summary>
        /// <param name="revision">The revision to get users for.</param>
        /// <param name="searchText">The search term to use when finding users.</param>
        /// <returns>List of matching users.</returns>
        private IEnumerable<User> GetEligibleUsersForCapabilityTeamDocument(Revision revision, string searchText)
        {
            var elgiblieUsers = GetRepository<User>().GetAllActiveUsers()
                .Where(
                    u =>
                        string.Format("{0} {1}", u.FirstName, u.LastName).ToLower().Contains(searchText.ToLower()))

                // filter out users whose name don't match
                .Where(
                    u => revision.Releasability.Communities.Any(community => u.Nationality.Communities.Contains(community)) ||
                         revision.Releasability.Nations.Contains(u.Nationality))

                // filter out users whose nations community prevents them from seeing the document based on releasability
                .Where(
                    u => !u.GetParticipatingEntity().Equals(revision.Document.Originator)
                         || u.Accounts.Count(a => a.Group.Id == revision.Meeting.Group.Id) == 0);

            // filter out users who would already be able to collaborate (they are from same nation and in the group)
            return elgiblieUsers;
        }

        /// <summary>
        /// Returns a list of user who have the right accessibility access for an IMS document.
        /// </summary>
        /// <param name="revision">The revision to get users for.</param>
        /// <param name="searchText">The search term to use when finding users.</param>
        /// <returns>List of matching users.</returns>
        private IEnumerable<User> GetEligibleUsersForImsDocument(Revision revision, string searchText)
        {
            var elgiblieUsers = GetRepository<User>().GetAllActiveUsers()
                .Where(
                    user =>

                        // Filter out users whose name don't match.
                        string.Format("{0} {1}", user.FirstName, user.LastName).ToLower().Contains(searchText.ToLower()))
                .Where(
                    user =>

                        // Filter out users whose nations community prevents them from seeing the document based on releasability.
                        revision.Releasability.Communities.Any(community => user.Nationality.Communities.Contains(community)) ||
                        revision.Releasability.Nations.Contains(user.Nationality))
                .Where(
                    user =>

                        // Filter out the current user.
                        user.Id != GetCurrentUser().Id);

            return elgiblieUsers;
        }

        /// <summary>
        /// Returns a row for a collaborator
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public PartialViewResult GetCollaboratorRow(int userId, CollaborationRight collaborationRight)
        {
            var user = GetRepository<User>()
                .Get(userId);

            var model = new CollaboratorViewModel()
            {
                UserId = user.Id,
                DisplayName = user.DisplayName,
                CollaborationRight = collaborationRight
            };
            return PartialView("_CollaboratorRow", model);
        }

        /// <summary>
        /// End collaboration on any Documents where the target end date is less than the current date
        /// </summary>
        [AllowAnonymous]
        public void EndElapsedCollaborations()
        {
            try
            {
                if (Request.IsLocal)
                {
                    _collaborationService.EndElapsedCollaborations();
                }
                else
                {
                    Logger.Info("End Elapsed Collaborations was accessed externally");
                }
            }
            catch (Exception exception)
            {
                try
                {
                    _collaborationService.AlertSuperUsersOfFailure();
                    Logger.LogUnhandledException(exception);
                }
                catch
                {
                }

                // If the logging fails, silently fail
            }
        }

        /// <summary>
        /// Produces a modal to confirm user wants to stop the collaboration
        /// </summary>
        /// <param name="id">Id of the document to stop collaboration on</param>
        /// <returns>View for stopping collaboration</returns>
        public ActionResult ConfirmStopModal(int id)
        {
            RequireUserCanStartCollaboration(id);

            var document = GetRepository<Document>().Get(id);
            var revision = document.GetUnpublishedRevision();

            var result = default(PartialViewResult);

            var viewModel = new StopCollaborationViewModel()
            {
                DocumentId = document.Id
            };

            if (IsRevisionCheckedOut(revision))
            {
                result = PartialView("_StopCollaborationRevisionCheckedOutModal", viewModel);
            }
            else
            {
                result = PartialView("_StopCollaborationRevisionNotCheckedOutModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Retrieves the history details view for a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="id">The ID of the <see cref="DocumentCollaboration"/> to view.</param>
        /// <returns>History details view for a <see cref="DocumentCollaboration"/>.</returns>
        [HttpGet]
        public ActionResult CollaborationHistory(int id)
        {
            var view = default(ActionResult);
            if (UserCanViewCollaborationHistory(id))
            {
                var collaboration = GetRepository<DocumentCollaboration>().Get(id);
                view = View("CollaborationHistory", collaboration);
            }
            else
            {
                view = BaseAuthorizeAttribute.GetAccessDeniedResult();
            }

            return view;
        }

        /// <summary>
        /// Stops the collaboration and produces an appropriate action result
        /// </summary>
        /// <param name="id">Document Id</param>
        public RedirectToRouteResult Stop(int id)
        {
            RequireUserCanStartCollaboration(id);

            try
            {
                var document = GetRepository<Document>().Get(id);
                if (IsRevisionCheckedOut(document.GetUnpublishedRevision()))
                {
                    _sharePointDocumentService.DraftCheckOutForceDiscard(document.GetUnpublishedRevision(), GetCurrentUser());
                }

                StopCollaboration(document);
            }
            catch (NullReferenceException exception)
            {
                try
                {
                    Logger.LogUnhandledException(exception);
                }
                catch
                {
                }

                // If the logging fails, silently fail
            }

            return RedirectToAction("Document", "Documents", new { id });
        }

        /// <summary>
        /// Send a message to all collaborators notifying them that the originator wishes to end collaboration
        /// </summary>
        /// <param name="id">Document Id</param>
        public RedirectToRouteResult NotifyOfIntentionToStop(int id)
        {
            RequireUserCanStartCollaboration(id);

            try
            {
                var document = GetRepository<Document>().Get(id);
                NotifyIntensionToStopCollabotation(document);
            }
            catch (NullReferenceException exception)
            {
                try
                {
                    Logger.LogUnhandledException(exception);
                }
                catch
                {
                }

                // If the logging fails, silently fail
            }

            return RedirectToAction("Document", "Documents", new { id });
        }

        /// <summary>
        /// Add a message to a collaboration.
        /// </summary>
        /// <param name="viewModel">View model containing information that will construct the message.</param>
        /// <returns>View or JSON data containing the success or failures of the request.</returns>
        [RequireInCollaboration("CollaborationId")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddMessage(NewCollaborationMessageViewModel viewModel)
        {
            ActionResult returnResult = PartialView("~/Views/Collaboration/Messages/_NewCollaborationMessageModalBody.cshtml", viewModel);
            if (ModelState.IsValid)
            {
                using (var transaction = GetRepository<DocumentCollaboration>().BeginTransaction())
                {
                    try
                    {
                        var collaboration = GetRepository<DocumentCollaboration>().Get(viewModel.CollaborationId);
                        _collaborationService.AddMessageToCollaboration(collaboration, viewModel.Message, GetCurrentUser());
                        returnResult = Json(new { success = true });
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        var errorReference = Logger.LogUnhandledException(ex);
                        ModelState.AddModelError(
                            string.Empty,
                            $"An error has occurred. Please contact your System Administrator.\nError Reference - {errorReference}");
                        transaction.Rollback();
                    }
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Return a boolean value as to whether the current user can view the history of a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="DocumentCollaboration"/>.</param>
        /// <returns>Boolean value as to whether the current user can view the history of a <see cref="DocumentCollaboration"/>.</returns>
        private bool UserCanViewCollaborationHistory(int id)
        {
            var collaboration = GetRepository<DocumentCollaboration>().Get(id);

            return UserIsInCollaborationGroup(collaboration) || UserIsPartOfCollaboration(collaboration);
        }

        /// <summary>
        /// Return a boolean value as to whether the current <see cref="User"/> is part of a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="collaboration">Collaboration to determine whether the current user is in the <see cref="DocumentCollaboration"/>'s group.</param>
        /// <returns>
        /// Boolean value as to whether the current <see cref="User"/> is included within the <see cref="DocumentCollaboration"/>'s group.
        /// </returns>
        /// <remarks>
        /// If the document is an <see cref="ImsDocument"/>, then a check is performed to see if the user is a member of a NATO Support Staff.
        /// </remarks>
        private bool UserIsInCollaborationGroup(DocumentCollaboration collaboration)
        {
            var isInCollaborationGroup = false;
            if (collaboration.Revision.Document is ImsDocument)
            {
                isInCollaborationGroup = GetCurrentUser().IsNatoSupportStaff();
            }
            else
            {
                var group = collaboration.Revision.Meeting.Group;
                isInCollaborationGroup = GetCurrentUser().GetActiveGroups().Contains(group);
            }

            return isInCollaborationGroup;
        }

        /// <summary>
        /// Return a boolean value as to whether the current <see cref="User"/> is part of a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="collaboration">Collaboration to determine whether the current <see cref="User"/> is part of.</param>
        /// <returns>Boolean value as to whether the current <see cref="User"/> is part of a <see cref="DocumentCollaboration"/>.</returns>
        private bool UserIsPartOfCollaboration(DocumentCollaboration collaboration)
        {
            var currentUserId = GetCurrentUser().Id;
            return collaboration.Collaborators.Any(collaborator => collaborator.User.Id == currentUserId)
                || collaboration.OriginatorUser.Id == currentUserId;
        }

        /// <summary>
        /// Stop collaboration on a document
        /// </summary>
        /// <param name="document"></param>
        private void StopCollaboration(Document document)
        {
            var documentCollaborations = DocumentCollaborations(document);

            foreach (var documentCollaboration in documentCollaborations)
            {
                _collaborationService.EndCollaboration(
                    documentCollaboration,
                    CollaborationChangeReason.OriginatorStoppedCollaboration);
            }
        }

        /// <summary>
        /// Notify all collaborators that the originator wishes to stop collaboration
        /// </summary>
        /// <param name="document"></param>
        private void NotifyIntensionToStopCollabotation(Document document)
        {
            var documentCollaborations = DocumentCollaborations(document);

            var sharePointContext = GetSharePointContext();
            var documentLoader = new DocumentLoader(sharePointContext, UnitOfWork, Logger);

            foreach (var documentCollaboration in documentCollaborations)
            {
                var sharePointFile = documentLoader.GetRevisionDraftSharePointFile(documentCollaboration.Revision);
                sharePointContext.Load(sharePointFile, file => file.CheckedOutByUser);
                sharePointContext.ExecuteQuery();
                var cmsUser = GetRepository<User>()
                    .GetByUsername(sharePointFile.CheckedOutByUser.Email);

                _collaborationService.NotifyIntentionToStopCollaboration(
                    documentCollaboration,
                    CollaborationChangeReason.OriginatorWantsToStopCollaboration,
                    cmsUser);
            }
        }

        /// <summary>
        ///  Get all revisions where status is under collaborations, take all collaborations for these revisions
        /// </summary>
        private IEnumerable<DocumentCollaboration> DocumentCollaborations(Document document)
        {
            var documentCollaborations = document.Revisions
                .Where(r => r.Status == RevisionStatus.UnderCollaboration)
                .SelectMany(r => r.Collaborations.Where(c => c.EndDate == null));
            return documentCollaborations;
        }

        /// <summary>
        /// Determines whether a supplied revision is checked out in SharePoint
        /// </summary>
        /// <param name="revision">Revision make check on</param>
        /// <returns></returns>
        private bool IsRevisionCheckedOut(Revision revision)
        {
            var documentLoader = new DocumentLoader(GetSharePointContext(), UnitOfWork, Logger);
            var sharePointFile = documentLoader.GetRevisionDraftSharePointFile(revision);
            return sharePointFile.CheckOutType != CheckOutType.None;
        }
    }
}
