using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Filters.Authorization.Collaboration;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.App.Web.Models.Editors.Collaborators;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.Models.Collaborations;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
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
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Document service the controller will use.
        /// </summary>
        private readonly IDocumentCollaborationService _collaborationService;

        /// <summary>
        /// Service to work with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="userService">Service to work with <see cref="User"/> entities.</param>
        /// <param name="collaborationService">Service to use for working with collaborations.</param>
        public CollaborationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDocumentRevisionService documentRevisionService,
            IUserService userService,
            IDocumentCollaborationService collaborationService)
            : base(logger, unitOfWork)
        {
            _documentRevisionService = documentRevisionService
                ?? throw new ArgumentNullException(nameof(documentRevisionService), "Cannot be null.");
            _collaborationService = collaborationService
                ?? throw new ArgumentNullException(nameof(collaborationService), "Cannot be null.");
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null.");
        }

        /// <summary>
        /// Returns view for adding new <see cref="Collaborator"/> entities to a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="id">The id of the <see cref="DocumentCollaboration"/>.</param>
        /// <returns>A view for adding a new <see cref="Collaborator"/> to a <see cref="DocumentCollaboration"/>.</returns>
        [HttpGet]
        [RequireCollaborationOriginator("id")]
        public ActionResult AddCollaboratorsModal(int id)
        {
            var collaboration = _collaborationService.Get(id);
            var viewModel = new AddCollaboratorsViewModel(collaboration);

            return PartialView("_AddCollaboratorsModal", viewModel);
        }

        /// <summary>
        /// Processes a request to add <see cref="Collaborator"/> entities to a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="viewModel">The view model containing details to add <see cref="Collaborator"/> entities.</param>
        /// <returns>The result of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireCollaborationOriginator(nameof(AddCollaboratorsViewModel.CollaborationId))]
        public ActionResult AddCollaborators(AddCollaboratorsViewModel viewModel)
        {
            var returnResult = PartialView("_AddCollaboratorsModal", viewModel);
            Response.StatusCode = 400;
            if (ModelState.IsValid)
            {
                // Convert collaborator view models to domain models.
                var collaborators = ConvertCollaboratorViewModels(viewModel.Collaborators);
                var collaboration = _collaborationService.Get(viewModel.CollaborationId.Value);

                try
                {
                    _collaborationService.AddCollaborators(collaborators, collaboration);
                    returnResult = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Returns a modal for responding to a pending expiration of a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="id">The id of the <see cref="DocumentCollaboration"/> to respond to.</param>
        /// <returns>A modal body for responding to a <see cref="DocumentCollaboration"/>'s pending expiration.</returns>
        [HttpGet]
        [RequireCollaborationOriginator("id")]
        [RequireCollaborationWithStatus("id", DocumentCollaborationStatus.AwaitingAcknowledgement)]
        public PartialViewResult RespondToPendingExpirationModal(int id)
        {
            var document = UnitOfWork.GetRepository<DocumentCollaboration>().Get(id).Revision.Document;
            var viewModel = new RespondToCollaborationExpirationViewModel(id)
            {
                IsCheckedOutToCollaborator = _documentRevisionService.DraftCheckedOut(document.GetUnpublishedRevision()) == true &&
                GetDocumentCheckedOutTo(document.GetUnpublishedRevision()) != GetCurrentUser()
            };
            return PartialView("ExpirationResponse/_RespondToPendingExpirationModal", viewModel);
        }

        /// <summary>
        /// Return the modal for acknowledging a <see cref="DocumentCollaboration"/>'s pending expiration.
        /// </summary>
        /// <param name="id">The Id of the <see cref="DocumentCollaboration"/>.</param>
        /// <returns>A modal body for acknowledging a <see cref="DocumentCollaboration"/>'s pending expiration.</returns>
        [HttpGet]
        [RequireCollaborationOriginator("id")]
        [RequireCollaborationWithStatus("id", DocumentCollaborationStatus.AwaitingAcknowledgement)]
        public PartialViewResult AcknowledgeExpirationModal(int id)
        {
            var documentCollaboration = _collaborationService.Get(id);
            var viewModel = new AcknowledgeCollaborationViewModel(documentCollaboration);
            return PartialView("ExpirationResponse/_AcknowledgeExpirationModal", viewModel);
        }

        /// <summary>
        /// Processes the request to acknowledge the expiration of a <see cref="DocumentCollaboration"/> request.
        /// </summary>
        /// <param name="viewModel">The view model containing the details of the request.</param>
        /// <returns>The result of the requested operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireCollaborationOriginator(nameof(AcknowledgeCollaborationViewModel.CollaborationId))]
        [RequireCollaborationWithStatus(nameof(AcknowledgeCollaborationViewModel.CollaborationId), DocumentCollaborationStatus.AwaitingAcknowledgement)]
        public PartialViewResult AcknowledgeExpirationModal(AcknowledgeCollaborationViewModel viewModel)
        {
            var documentCollaboration = _collaborationService.Get(viewModel.CollaborationId);
            viewModel = new AcknowledgeCollaborationViewModel(documentCollaboration);
            var returnResult = PartialView("ExpirationResponse/_AcknowledgeExpirationModal", viewModel);
            Response.StatusCode = 400;

            if (ModelState.IsValid)
            {
                try
                {
                    _collaborationService.AcknowledgeCollaboration(documentCollaboration, GetCurrentUser());
                    returnResult = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                catch (ModelInvalidException ex)
                {
                    ModelState.AddModelErrors(ex.ModelErrors);
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Return the modal for extending a <see cref="DocumentCollaboration"/>'s expiration date.
        /// </summary>
        /// <param name="id">The Id of the <see cref="DocumentCollaboration"/> to extend.</param>
        /// <returns>A modal for setting a <see cref="DocumentCollaboration"/>'s expiration date.</returns>
        [HttpGet]
        [RequireCollaborationOriginator("id")]
        [RequireCollaborationWithStatus("id", DocumentCollaborationStatus.AwaitingAcknowledgement)]
        public PartialViewResult ExtendCollaborationModal(int id)
        {
            var documentCollaboration = _collaborationService.Get(id);

            var viewModel = new ExtendCollaborationViewModel(documentCollaboration);
            return PartialView("ExpirationResponse/_ExtendCollaborationModal", viewModel);
        }

        /// <summary>
        /// Extends a collaboration to the date set in the view model.
        /// </summary>
        /// <param name="viewModel">The view model containing details to update.</param>
        /// <returns>An <see cref="ActionResult"/>.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireCollaborationOriginator(nameof(ExtendCollaborationViewModel.Id))]
        [RequireCollaborationWithStatus(nameof(ExtendCollaborationViewModel.Id), DocumentCollaborationStatus.AwaitingAcknowledgement)]
        public PartialViewResult ExtendCollaborationModal(ExtendCollaborationViewModel viewModel)
        {
            // Assume model is invalid until proven valid.
            var returnResult = PartialView("ExpirationResponse/_ExtendCollaborationModal", viewModel);
            Response.StatusCode = 400;

            if (ModelState.IsValid)
            {
                try
                {
                    // Extend the collaboration.
                    var documentCollaboration = _collaborationService.Get(viewModel.Id.Value);
                    _collaborationService.ExtendCollaboration(
                        documentCollaboration,
                        viewModel.NewTargetEndDate,
                        GetCurrentUser());

                    // Extend successful, set success error code and return null ActionResult (since client just refreshes the page).
                    returnResult = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                catch (ModelInvalidException ex)
                {
                    // Model is invalid, add errors to model state.
                    ModelState.AddModelErrors(ex.ModelErrors);
                }
            }

            return returnResult;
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

            var viewModel = new StartCollaborationViewModel(id)
            {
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

            ActionResult returnAction = PartialView("_StartCollaborationModal", model);
            Response.StatusCode = 400;

            if (ModelState.IsValid)
            {
                var document = GetRepository<Document>().Get(model.DocumentId);

                if (CanCurrentUserStartCollaborationOnDocument(document))
                {
                    if (document.GetUnpublishedRevision() != null)
                    {
                        try
                        {
                            var currentUser = GetCurrentUser();
                            var collaborationDetails = new NewCollaborationDetails()
                            {
                                EndDate = model.EndDate,
                                Revision = document.GetUnpublishedRevision(),
                                Collaborators = ConvertCollaboratorViewModels(model.Collaborators),
                                User = currentUser,
                                Message = model.Message
                            };

                            _collaborationService.StartCollaboration(collaborationDetails, currentUser);
                            returnAction = default(ActionResult);
                            Response.StatusCode = 200;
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
            if (revision.ActiveCollaboration != null)
            {
                // If there is a collaboration, do not include users that are in the collaboration.
                eligibleUsers = eligibleUsers
                    .Where(user => revision.ActiveCollaboration.Collaborators
                        .Any(collaborator => collaborator.User.Id == user.Id) == false);
            }

            var collaborators = eligibleUsers
                .ToList()
                .Select(
                    user => new
                    {
                        id = user.Id,
                        title = user.NatoRankTitle.Name,
                        name = string.Format("{0} {1}", user.FirstName, user.LastName),
                        nation = user.Nationality.Abbreviation,
                        status = user.GetUserStatus()
                    });

            return Json(collaborators, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns a row for a <see cref="Collaborator"/>.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/>.</param>
        /// <param name="collaborationRight">The collaboration right.</param>
        /// <returns>The partial view result for a row of a <see cref="Collaborator"/>.</returns>
        public PartialViewResult GetCollaboratorRow(int userId, CollaborationRight collaborationRight)
        {
            var user = GetRepository<User>()
                .Get(userId);

            var model = new CollaboratorListViewModelItem(user, collaborationRight);

            return PartialView("_CollaboratorRow", model);
        }

        /// <summary>
        /// Produces a modal to confirm user wants to stop the collaboration.
        /// </summary>
        /// <param name="id">Id of the document to stop collaboration on.</param>
        /// <returns>View for stopping collaboration.</returns>
        [HttpGet]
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
        /// Gets the modal contents for displaying the collaboration history details of a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="DocumentCollaboration"/>.</param>
        /// <returns>Modal contents with list of collaborations.</returns>
        [HttpGet]
        [RequireInCollaboration("id")]
        public PartialViewResult CollaborationHistoryModal(int id)
        {
            var collaboration = _collaborationService.Get(id);
            return PartialView("_CollaborationHistoryModal", collaboration);
        }

        /// <summary>
        /// Stops the collaboration and produces an appropriate action result.
        /// </summary>
        /// <param name="id">Document Id.</param>
        /// <returns>A redirect result.</returns>
        public RedirectToRouteResult Stop(int id)
        {
            RequireUserCanStartCollaboration(id);

            try
            {
                var document = GetRepository<Document>().Get(id);
                if (IsRevisionCheckedOut(document.GetUnpublishedRevision()))
                {
                    _documentRevisionService.DraftCheckOutForceDiscard(document.GetUnpublishedRevision(), GetCurrentUser());
                }

                StopCollaboration(document);
            }
            catch (BuilderException exception)
            {
                try
                {
                    Logger.LogUnhandledException(exception);
                }
                catch
                {
                }

                // If the logging fails, silently fail.
            }

            return RedirectToAction("Document", "Documents", new { id });
        }

        /// <summary>
        /// Send a message to all collaborators notifying them that the originator wishes to end collaboration.
        /// </summary>
        /// <param name="id">Document Id.</param>
        /// <returns>Redirection result for the operation.</returns>
        public RedirectToRouteResult NotifyOfIntentionToStop(int id)
        {
            RequireUserCanStartCollaboration(id);

            try
            {
                var document = GetRepository<Document>().Get(id);
                NotifyIntensionToStopCollabotation(document);
            }
            catch (BuilderException exception)
            {
                try
                {
                    Logger.LogUnhandledException(exception);
                }
                catch
                {
                }

                // If the logging fails, silently fail.
            }

            return RedirectToAction("Document", "Documents", new { id });
        }

        /// <summary>
        /// Returns the modal for creating a new <see cref="CollaborationMessage"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="DocumentCollaboration"/> that the <see cref="CollaborationMessage"/> is for.</param>
        /// <returns>The modal for creating a new <see cref="CollaborationMessage"/>.</returns>
        [RequireInCollaboration("id")]
        [HttpGet]
        public ActionResult AddCollaborationMessageModal(int id)
        {
            var collaboration = GetRepository<DocumentCollaboration>().Get(id);
            var newMessageViewModel = new NewCollaborationMessageViewModel(collaboration);

            return PartialView("Messages/_NewCollaborationMessageModal", newMessageViewModel);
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
            ActionResult returnResult = PartialView("Messages/_NewCollaborationMessageModal", viewModel);
            Response.StatusCode = 400;

            if (ModelState.IsValid)
            {
                using (var transaction = GetRepository<DocumentCollaboration>().BeginTransaction())
                {
                    try
                    {
                        var collaboration = GetRepository<DocumentCollaboration>().Get(viewModel.CollaborationId);
                        _collaborationService.AddMessageToCollaboration(collaboration, viewModel.Message, GetCurrentUser());
                        transaction.Commit();

                        returnResult = default(ActionResult);
                        Response.StatusCode = 200;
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
        /// Query method that determines if current <see cref="User"/> can perform collaboration on a <see cref="Document"/>.
        /// </summary>
        /// <param name="document">The <see cref="Document"/> to check.</param>
        /// <returns>True if the current <see cref="User"/> can start a <see cref="DocumentCollaboration"/> on the given <see cref="Document"/></returns>
        protected bool CanCurrentUserStartCollaborationOnDocument(Document document)
        {
            return document.CanStartCollaborationOnDocument(GetCurrentUser());
        }

        /// <summary>
        /// Method for getting the <see cref="User"/> that the <see cref="Document"/> is checked out to.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to check.</param>
        /// <returns>The <see cref="User"/> that the <see cref="Document"/> is checked out to or null if the <see cref="Document"/> is not checked out.</returns>
        private User GetDocumentCheckedOutTo(Revision revision)
        {
            return _documentRevisionService.DraftCheckedOutTo(revision);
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
        /// Converts the provided collaborator view models into a corresponding collaborator domain object.
        /// </summary>
        /// <param name="collaboratorViewModels"></param>
        /// <returns></returns>
        private IEnumerable<Collaborator> ConvertCollaboratorViewModels(CollaboratorsListViewModel collaboratorViewModels)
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
        /// Returns a list of user who have the right accessibility access.
        /// Will also filter out users who are from the same participating entity who have access to the group already.
        /// </summary>
        /// <param name="revision">The revision to retrieve eligible users for.</param>
        /// <param name="searchText">The search text to find collaborators for.</param>
        /// <returns>Lists of users who have the right accessibility access.</returns>
        private IEnumerable<User> GetEligibleUsers(Revision revision, string searchText)
        {
            var eligibleUsers = default(IEnumerable<User>);

            if (revision.Document is CapabilityTeamDocument)
            {
                eligibleUsers = GetEligibleUsersForCapabilityTeamDocument(revision, searchText);
            }
            else if (revision.Document is ImsDocument)
            {
                eligibleUsers = GetEligibleUsersForImsDocument(revision, searchText);
            }
            else if (revision.Document is GeneralDocument)
            {
                eligibleUsers = GetEligibleUsersForGeneralDocument(revision, searchText);
            }
            else
            {
                throw new NotImplementedException(
                    string.Format("Cannot get eligible users for document type {0}.", revision.Document.GetType()));
            }

            return eligibleUsers;
        }

        /// <summary>
        /// Returns a list of user who have the right accessibility access for a capability team document.
        /// Will also filter out users who are from the same participating entity who have access to the group already.
        /// </summary>
        /// <param name="revision">The revision to get users for.</param>
        /// <param name="searchText">The search term to use when finding users.</param>
        /// <returns>List of matching users.</returns>
        private IEnumerable<User> GetEligibleUsersForCapabilityTeamDocument(Revision revision, string searchText)
        {
            // Get users whose name matches the search text.
            IEnumerable<User> eligibleUsers = _userService.SearchUsers(searchText).ToList();

            // Filter out users whose nations community prevents them from seeing the document based on releasability.
            eligibleUsers = eligibleUsers.Where(user =>
                revision.Releasability.Communities.Any(community => user.Nationality.Communities.Contains(community)) ||
                revision.Releasability.Nations.Contains(user.Nationality));

            // Filter out users who would already be able to collaborate (they are from same nation and in the group).
            return eligibleUsers.Where(user =>
                user.GetDocumentOwner(revision.Document.Group).Equals(revision.Document.Originator) == false
                || user.Accounts.Count(account => account.Group.Id == revision.Meeting.Group.Id) == 0);
        }

        /// <summary>
        /// Returns a list of user who have the right accessibility access for a <see cref="GeneralDocument"/>.
        /// Will also filter out users who are from the same participating entity who have access to the group already.
        /// </summary>
        /// <param name="revision">The revision to get users for.</param>
        /// <param name="searchText">The search term to use when finding users.</param>
        /// <returns>List of matching users.</returns>
        private IEnumerable<User> GetEligibleUsersForGeneralDocument(Revision revision, string searchText)
        {
            var document = revision.Document as GeneralDocument;

            // Get users whose name matches the search text.
            IEnumerable<User> eligibleUsers = _userService.SearchUsers(searchText).ToList();

            // Filter out users whose nations community prevents them from seeing the document based on releasability.
            eligibleUsers = eligibleUsers.Where(user =>
                revision.Releasability.Communities.Any(community => user.Nationality.Communities.Contains(community)) ||
                revision.Releasability.Nations.Contains(user.Nationality));

            // Filter out users who would already be able to collaborate (they are from same nation and in the group).
            return eligibleUsers.Where(user =>
                user.GetDocumentOwner(revision.Document.Group).Equals(revision.Document.Originator) == false
                || user.Accounts.Count(account => account.Group.Id == document.Group.Id) == 0);
        }

        /// <summary>
        /// Returns a list of user who have the right accessibility access for an IMS document.
        /// </summary>
        /// <param name="revision">The revision to get users for.</param>
        /// <param name="searchText">The search term to use when finding users.</param>
        /// <returns>List of matching users.</returns>
        private IEnumerable<User> GetEligibleUsersForImsDocument(Revision revision, string searchText)
        {
            // Get users whose name matches the search text.
            IEnumerable<User> eligibleUsers = _userService.SearchUsers(searchText).ToList();

            // Filter out users whose nations community prevents them from seeing the document based on releasability.
            eligibleUsers = eligibleUsers.Where(user =>
                revision.Releasability.Communities.Any(community => user.Nationality.Communities.Contains(community)) ||
                revision.Releasability.Nations.Contains(user.Nationality));

            // Filter out the current user.
            return eligibleUsers.Where(user => user.Id != GetCurrentUser().Id);
        }

        /// <summary>
        /// Stop collaboration on a document.
        /// </summary>
        /// <param name="document">The document to stop.</param>
        private void StopCollaboration(Document document)
        {
            var documentCollaborations = DocumentCollaborations(document);

            foreach (var documentCollaboration in documentCollaborations)
            {
                _collaborationService.EndCollaboration(
                    documentCollaboration,
                    CollaborationChangeReason.OriginatorStoppedCollaboration,
                    GetCurrentUser());
            }
        }

        /// <summary>
        /// Notify all collaborators that the originator wishes to stop collaboration.
        /// </summary>
        /// <param name="document">The document to notify about.</param>
        private void NotifyIntensionToStopCollabotation(Document document)
        {
            var documentCollaborations = DocumentCollaborations(document);

            foreach (var documentCollaboration in documentCollaborations)
            {
                _collaborationService.NotifyIntentionToStopCollaboration(
                    documentCollaboration,
                    CollaborationChangeReason.OriginatorWantsToStopCollaboration,
                    GetCurrentUser());
            }
        }

        /// <summary>
        ///  Get all revisions where status is under collaborations, take all collaborations for these revisions.
        /// </summary>
        /// <param name="document">The document to fetch.</param>
        /// <returns>The document collaboartions.</returns>
        private IEnumerable<DocumentCollaboration> DocumentCollaborations(Document document)
        {
            var documentCollaborations = document.Revisions
                .Where(r => r.Status == RevisionStatus.UnderCollaboration)
                .SelectMany(r => r.Collaborations.Where(c => c.IsClosed == false));
            return documentCollaborations;
        }

        /// <summary>
        /// Determines whether a supplied revision is checked out in SharePoint.
        /// </summary>
        /// <param name="revision">Revision make check on.</param>
        /// <returns>Whether a supplied revision is checked out in SharePoint.</returns>
        private bool IsRevisionCheckedOut(Revision revision)
        {
            return _documentRevisionService.DraftCheckedOut(revision);
        }
    }
}
