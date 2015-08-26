using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for handling requests for document collaboration
    /// </summary>
    public class CollaborationController : CmsController
    {
        /// <summary>
        /// Document service the controller will use
        /// </summary>
        private DocumentsService DocumentsService { get; set; }

        /// <summary>
        /// Returns view for starting a collaboration phase for the document
        /// </summary>
        /// <param name="id">Id of the document</param>
        /// <returns>View for starting collaboration</returns>
        [HttpGet]
        public ActionResult Start(int id)
        {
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
            ActionResult returnAction = PartialView("_StartCollaborationModalBody", model);

            if (ModelState.IsValid)
            {
                var document = GetRepository<Document>().Get(model.DocumentId);

                if (document.GetUnpublishedRevision() != null)
                {
                    try
                    {
                        DocumentsService.StartCollaboration(model.EndDate, document.GetUnpublishedRevision(), ConvertCollaboratorViewModels(model.Collaborators));
                        returnAction = Json(new { success = true });
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Document does not have a draft revision.  Cannot start collaboration");
                }

            }

            return returnAction;
        }

        /// <summary>
        /// Converts the provided collaborator view models into a corresponding collaborator domain object
        /// </summary>
        /// <param name="collaboratorViewModels"></param>
        /// <returns></returns>
        private IEnumerable<Collaborator> ConvertCollaboratorViewModels(IEnumerable<CollaboratorViewModel> collaboratorViewModels)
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
        /// Standard constructor
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="membershipService">Membership service to use for working with ASP.NET users.</param>
        /// <param name="profileService">Membership service to use for working with ASP.NET profiles.</param>
        public CollaborationController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService,
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            DocumentsService = new DocumentsService(unitOfWork);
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
            var revision = GetRepository<Document>().Get(documentId)
                .GetUnpublishedRevision();

            var activeUsers = GetActiveUsersMatchingSearchText(searchText);

            var collaborators = FilterUsersByReleasability(revision.Releasability, activeUsers)
                        .Select(u => new
                        {
                            id = u.Id,
                            title = u.NatoRankTitle.Name,
                            name = string.Format("{0} {1}", u.FirstName, u.LastName),
                            nation = u.Nationality.Abbreviation
                        });

            return Json(collaborators, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Filters out users who would not be able to view the document based on their releasability.
        /// </summary>
        /// <param name="releasability">Releasability to filter by</param>
        /// <param name="users">List of users to filter</param>
        /// <returns>Filtered user list</returns>
        private IEnumerable<User> FilterUsersByReleasability(Releasability releasability, IEnumerable<User> users)
        {
            return users.Where(
                u =>
                    releasability.Communities.Contains(u.Nationality.Community) ||
                    releasability.Nations.Contains(u.Nationality));
        }

        /// <summary>
        /// Returns list of users matching the supplied search text
        /// </summary>
        /// <param name="searchText"></param>
        /// <returns></returns>
        /// <remarks>Case insensitive</remarks>
        private IEnumerable<User> GetActiveUsersMatchingSearchText(string searchText)
        {
            var activeUsers = GetRepository<User>()
                .GetAllActiveUsers()
                .Where(u => string.Format("{0} {1}", u.FirstName, u.LastName)
                    .ToLower()
                    .Contains(searchText.ToLower()));
            return activeUsers;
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
                DisplayName =
                    string.Format("{0} {1} {2}, {3}", user.NatoRankTitle.Name, user.FirstName, user.LastName,
                        user.Nationality.Abbreviation),
                CollaborationRight = collaborationRight
            };
            return PartialView("_CollaboratorRow", model);
        }
    }
}