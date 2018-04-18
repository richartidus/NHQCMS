using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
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

        [HttpGet]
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
        /// The My Collaborations view.
        /// </summary>
        /// <returns>The documents a user is collaborating on and the documents a user has opened for collaboration</returns>
        public ActionResult MyCollaborations()
        {
            return View(GetCollaborationViewModel());
        }

        public ActionResult TravelersInfo()
        {
            return View();
        }

        public ActionResult Disclaimer()
        {
            return View();
        }

        public ActionResult Error()
        {
            ViewBag.Error = Session["error"];
            return View();
        }

        [HttpGet]
        [RequireSuperUser]
        public ActionResult Edit()
        {
            var viewModel = HomeViewHelper.ConvertToViewModel(
                GetRepository<HomeGroupModel>().Get(
                    m => m.Group == null).FirstOrDefault());

            return View(viewModel);
        }

        [HttpPost]
        [RequireSuperUser]
        public ActionResult Edit(HomeGroupViewModel model)
        {
            var homeLinksRepo = GetRepository<HomeGroupLinkModel>();
            if (ModelState.IsValid)
            {
                var domainModel = model.ConvertToDomainModel();
                foreach (var link in domainModel.QuickLinks)
                {
                    homeLinksRepo.Save(link);
                }

                GetRepository<HomeGroupModel>().Save(domainModel);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        [RequireSuperUser]
        public PartialViewResult AddLink(string linkText, string linkUrl)
        {
            var model = GetRepository<HomeGroupModel>().Get(m => m.GroupId == null).First();
            if (!string.IsNullOrWhiteSpace(linkText) || !string.IsNullOrWhiteSpace(linkUrl))
            {
                var newLink = new HomeGroupLinkModel()
                {
                    DisplayText = linkText,
                    RedirectLink = linkUrl
                };
                model.QuickLinks.Add(newLink);
                GetRepository<HomeGroupModel>().Save(model);
            }

            var viewModel = HomeViewHelper.ConvertToViewModel(model);
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", viewModel);
        }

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
