using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the group entity
    /// </summary>
    public class GroupController : Controller
    {
        /// <summary>
        /// Repository for the controller
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Service to use to work with ASP.NET membership.
        /// </summary>
        private readonly IMembershipService m_membershipService = default(IMembershipService);

        /// <summary>
        /// Service to use to work with ASP.NET profiles.
        /// </summary>
        private readonly IProfileService m_profileSerivce = default(IProfileService);

        /// <summary>
        /// Group controller constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public GroupController(RepositoryFacade repositoryFacade, IMembershipService membershipService, IProfileService profileService)
        {
            _repositoryFacade = repositoryFacade;
            m_membershipService = membershipService;
            m_profileSerivce = profileService;
        }

        /// <summary>
        /// Returns the index view for the groups
        /// </summary>
        /// <returns>View with list of all groups.</returns>
        [RequireSuperUser]
        public ActionResult Index()
        {
            var groups = _repositoryFacade.GroupRepository.Get().Select(ConvertToViewModel);
            return View("Index", groups);
        }

        /// <summary>
        /// Returns a view for creating a new Group
        /// </summary>
        /// <returns>Blank view</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            AddAvailableParentsToViewBag();
            return View("New", new GroupViewModel());
        }

        /// <summary>
        /// Adds parents available for selection to the view bag 
        /// </summary>
        private void AddAvailableParentsToViewBag()
        {
            var availableParents = _repositoryFacade.GroupRepository.Get().Select(ConvertToViewModel);
            ViewBag.ParentSelection = availableParents;
        }

        /// <summary>
        /// Creates a new group based on model. If database insert is successful also creates SharePoint site.
        /// </summary>
        /// <param name="model">Model to create</param>
        /// <returns>View</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]GroupViewModel model)
        {
            ActionResult returnResult = View(model);
            ValidateAlgorithmAndPrefixChoice(model);

            if (ModelState.IsValid)
            {
                var group = ConvertToDomainModel(model);

                try
                {
                    _repositoryFacade.GroupRepository.Save(group);

                    var sharePointHelper = new SharePointHelper((Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
                    sharePointHelper.AddSite(model.Name);

                    returnResult = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    AddAvailableParentsToViewBag();
                }
            }
            else
            {
                AddAvailableParentsToViewBag();
            }
            return returnResult;
        }

        /// <summary>
        /// Returns a view for updating the model
        /// </summary>
        /// <param name="id">Id of entity to update</param>
        /// <returns>View to update the model with</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            ActionResult view;

            try
            {
                var group = _repositoryFacade.GroupRepository.Get(id);
                var viewModel = ConvertToViewModel(group);
                AddAvailableParentsToViewBag();
                view = View("Update", viewModel);
            }
            catch (Exception)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return view;
        }

        /// <summary>
        /// Updates the model in the database
        /// </summary>
        /// <param name="model"></param>
        /// <returns>View depends on success</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireSuperUser]
        public ActionResult Update(GroupViewModel model)
        {
            ActionResult view = View(model);

            ValidateAlgorithmAndPrefixChoice(model);


            if (ModelState.IsValid)
            {
                try
                {
                    var group = ConvertToDomainModel(model);

                    var sharePointHelper = new SharePointHelper((Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
                    sharePointHelper.RenameSite(model.ExistingName, group.Name);

                    _repositoryFacade.GroupRepository.Save(group);

                    view = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    AddAvailableParentsToViewBag();
                }
            }
            else
            {
                AddAvailableParentsToViewBag();
            }
            return view;
        }

        /// <summary>
        /// Validates the users choice of algorithm for document number generation. Adds error to the model state
        /// </summary>
        /// <param name="model"></param>
        /// <remarks>Currently only CaT and User Supplied are currently supported</remarks>
        private void ValidateAlgorithmAndPrefixChoice(GroupViewModel model)
        {
            if (model.GroupType != GroupType.None && string.IsNullOrEmpty(model.DocumentPrefix))
            {
                ModelState.AddModelError("", "Only groups with no group type can have no document prefix");
            }
        }

        /// <summary>
        /// Converts a group domain object into a group view model
        /// </summary>
        /// <param name="group">Group to change</param>
        /// <returns></returns>
        private static GroupViewModel ConvertToViewModel(Group group)
        {

            var viewGroup = new GroupViewModel
            {
                Id = group.Id,
                Name = group.Name,
                ParentId = group.Parent != null ? (int?)group.Parent.Id : null,
                ParentName = group.Parent!=null ? group.Parent.Name:string.Empty,
                DocumentPrefix = @group.DocumentPrefix ?? string.Empty,
                GroupType = group.GroupType,
                SharePointUrl = SharePointHelper.GetSiteUrl(group.Name),
                ExistingName = group.Name
            };
            return viewGroup;
        }

        /// <summary>
        /// Converts from the group view model to the domain model
        /// </summary>
        /// <param name="viewModel">View model to convert</param>
        /// <returns>Convert domain object</returns>
        private Group ConvertToDomainModel(GroupViewModel viewModel)
        {
            var group = new Group(viewModel.Id, viewModel.Name)
                        {
                            GroupType = viewModel.GroupType,
                            DocumentPrefix = viewModel.DocumentPrefix ?? string.Empty
                        };

            if (viewModel.ParentId != null)
            {
                group.ChangeParent(_repositoryFacade.GroupRepository.Get(viewModel.ParentId.Value));
            }
            return group;
        }

        /// <summary>
        /// Returns a view to manage a specifice group
        /// </summary>
        /// <param name="id">Id of the group</param>
        /// <returns>View for managing a group</returns>
        [RequireUserInGroup("id")]
        public ActionResult Manage(int id)
        {
            var group = _repositoryFacade.GroupRepository.Get(id);
            var groupView = ConvertToViewModel(group);
            groupView.DocumentTypes= _repositoryFacade.DocTypeRepository.Get().Select(dt => dt).ToList();

            var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileSerivce, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository);
            groupView.CurrentUserIsManager = currentUser.UserHasRoleInGroup(Account.Roles.Manager, group);

            return View("Manage", groupView);
        }
    }
}