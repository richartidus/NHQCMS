using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Logging;
using RegularExpressions = System.Text.RegularExpressions;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the Home landing page.
    /// </summary>
    public class HomeController : CmsController
    {
        /// <summary>
        /// Service for working with <see cref="DocumentCollaboration"/> entities.
        /// </summary>
        private readonly IDocumentCollaborationService _documentCollaborationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Unit of Work for interaction with the database.</param>
        /// <param name="documentCollaborationService">Service for working with <see cref="DocumentCollaboration"/> entities.</param>
        public HomeController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDocumentCollaborationService documentCollaborationService)
            : base(logger, unitOfWork)
        {
            _documentCollaborationService = documentCollaborationService ?? throw new System.ArgumentNullException(nameof(documentCollaborationService));
        }

        /// <summary>
        /// Returns the Index view.
        /// </summary>
        /// <returns>The index view result.</returns>
        [HttpGet]
        [Authorize]
        public ActionResult Index()
        {
            HomeGroupModel homeModel;
            homeModel = GetRepository<HomeGroupModel>().Get(m => m.GroupId == null).FirstOrDefault() as HomeGroupModel;
            if (homeModel != null)
            {
                homeModel.WelcomeMessage = HomeViewHelper.ParseBBCode(homeModel.WelcomeMessage);
            }
            else
            {
                homeModel = HomeGroupModel.CreateInstance();
                GetRepository<HomeGroupModel>().Save(homeModel);
            }

            var viewModel = HomeViewHelper.ConvertToViewModel(homeModel);

            viewModel.CollaborationsViewModel = GetCollaborationViewModel();

            return View(viewModel);
        }

        /// <summary>
        /// Returns the My Collaborations view.
        /// </summary>
        /// <returns>The documents a user is collaborating on and the documents a user has opened for collaboration</returns>
        public ActionResult MyCollaborations()
        {
            return View(GetCollaborationViewModel());
        }

        /// <summary>
        /// Returns the Travelers Information view.
        /// </summary>
        /// <returns>The Travelers Information view.</returns>
        public ActionResult TravelersInfo()
        {
            return View();
        }

        /// <summary>
        /// Returns the Disclaimer view.
        /// </summary>
        /// <returns>The Disclaimer view.</returns>
        public ActionResult Disclaimer()
        {
            return View();
        }

        /// <summary>
        /// Returns the error view with an error set in the ViewBag.
        /// </summary>
        /// <returns>The error view with an error set in the ViewBag.</returns>
        public ActionResult Error()
        {
            ViewBag.Error = Session["error"];
            return View();
        }

        /// <summary>
        /// Returns the Edit view for the Home Landing page.
        /// </summary>
        /// <returns>The Edit view for the Home Landing page.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Edit()
        {
            var viewModel = HomeViewHelper.ConvertToViewModel(
                GetRepository<HomeGroupModel>().Get(
                    m => m.Group == null).FirstOrDefault());

            return View(viewModel);
        }

        /// <summary>
        /// Processes the request to edit the Home Landing page.
        /// </summary>
        /// <param name="model">The model for the request.</param>
        /// <returns>The result of the operation.</returns>
        [HttpPost]
        [RequireSuperUser]
        public ActionResult Edit(HomeGroupViewModel model)
        {
            var homeLinksRepo = GetRepository<HomeGroupLinkModel>();
            if (ModelState.IsValid)
            {
                var domainModel = model.ConvertToDomainModel();
                var regexPattern = @"(?i)javascript\:[a-z\d_]+\(\S*\)";

                foreach (var link in domainModel.QuickLinks)
                {
                    if (!string.IsNullOrWhiteSpace(link.DisplayText)
                        && !string.IsNullOrWhiteSpace(link.RedirectLink)
                        && Uri.IsWellFormedUriString(link.RedirectLink, UriKind.RelativeOrAbsolute)
                        && !RegularExpressions.Regex.IsMatch(link.RedirectLink, regexPattern))
                    {
                        homeLinksRepo.Save(link);
                    }
                }

                GetRepository<HomeGroupModel>().Save(domainModel);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Processes a request to add a for adding a <see cref="HomeGroupLinkModel"/> to the Home Landing Page.
        /// </summary>
        /// <param name="vm">The <see cref="HomeGroupLinkViewModel"/>.</param>
        /// <returns>The result of the request.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireSuperUser]
        public PartialViewResult AddLink(HomeGroupLinkViewModel vm)
        {
            var model = GetRepository<HomeGroupModel>().Get(m => m.GroupId == null).First();
            if (ModelState.IsValid)
            {
                var regexPattern = @"(?i)javascript\:[a-z\d_]+\(\S*\)";

                if (!string.IsNullOrWhiteSpace(vm.DisplayText)
                    && !string.IsNullOrWhiteSpace(vm.RedirectLink)
                    && Uri.IsWellFormedUriString(vm.RedirectLink, UriKind.RelativeOrAbsolute)
                    && !RegularExpressions.Regex.IsMatch(vm.RedirectLink, regexPattern))
                {
                    var newLink = new HomeGroupLinkModel()
                    {
                        DisplayText = vm.DisplayText,
                        RedirectLink = vm.RedirectLink
                    };
                    model.QuickLinks.Add(newLink);
                    GetRepository<HomeGroupModel>().Save(model);
                }
            }

            var viewModel = HomeViewHelper.ConvertToViewModel(model);
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", viewModel);
        }

        /// <summary>
        /// Processes a request to remove a <see cref="HomeGroupLinkModel"/>
        /// </summary>
        /// <param name="linkID">The id of the <see cref="HomeGroupLinkModel"/> to remove.</param>
        /// <returns>The result of the request.</returns>
        [HttpGet]
        [RequireSuperUser]
        public PartialViewResult RemoveLink(int linkID)
        {
            try
            {
                GetRepository<HomeGroupLinkModel>().Delete(linkID);
            }
            catch (EntityNotFoundException)
            {
            }

            var domainModel = GetRepository<HomeGroupModel>().Get(m => m.GroupId == null).First();
            var viewModel = HomeViewHelper.ConvertToViewModel(domainModel);
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", viewModel);
        }

        /// <summary>
        /// Generate the Collaborations View Model
        /// </summary>
        /// <returns>View Model containing the documents as an originator and a collaborator</returns>
        private MyCollaborationViewModel GetCollaborationViewModel()
        {
            var user = GetCurrentUser();
            var documentsAsCollaborator = _documentCollaborationService.GetActiveForUserAsCollaborator(user).ToList();
            var documentsAsOriginator = _documentCollaborationService.GetActiveForUserAsOriginator(user).ToList();

            return new MyCollaborationViewModel
            {
                DocumentsAsCollaborators = documentsAsCollaborator,
                DocumentsAsOriginators = documentsAsOriginator,
                UsersEmail = GetCurrentUser().Email
            };
        }
    }
}
