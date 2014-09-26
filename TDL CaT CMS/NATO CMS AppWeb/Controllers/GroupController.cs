using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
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
        IGroupRepository m_Repository = default(IGroupRepository);

        /// <summary>
        /// Group controller constructor
        /// </summary>
        /// <param name="repository">Repository to be used by the controller</param>
        public GroupController(IGroupRepository repository)
        {
            this.m_Repository = repository;
        }

        /// <summary>
        /// Returns the index view for the groups
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var groups = m_Repository.Get()
                .Select(group => ConvertToViewModel(group));
            return View("Index", groups);
        }

        /// <summary>
        /// Returns a view for creating a new Group
        /// </summary>
        /// <returns>Blank view</returns>
        [HttpGet]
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
            var availableParents = m_Repository.Get().Select(group => ConvertToViewModel(group));
            ViewBag.ParentSelection = availableParents;
        }

        /// <summary>
        /// Creates a new group based on model. If database insert is successful also creates SharePoint site.
        /// </summary>
        /// <param name="model">Model to create</param>
        /// <returns>View</returns>
        [HttpPost]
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
                    m_Repository.Save(group);

                    SharePointHelper.AddSite(model.Name);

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
        public ActionResult Update(int id)
        {
            var view = default(ActionResult);

            try
            {
                var group = m_Repository.Get(id);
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
        public ActionResult Update(GroupViewModel model)
        {
            ActionResult view = View(model);

            ValidateAlgorithmAndPrefixChoice(model);


            if (ModelState.IsValid)
            {
                try
                {
                    var group = ConvertToDomainModel(model);

                    SharePointHelper.RenameSite(model.ExistingName, group.Name);

                    m_Repository.Save(group);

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
            if (model.GroupType != GroupType.None && (model.DocumentPrefix == string.Empty || model.DocumentPrefix == null))
            {
                ModelState.AddModelError("", "Only groups with no group type can have no document prefix");
            }
        }

        /// <summary>
        /// Converts a group domain object into a group view model
        /// </summary>
        /// <param name="group">Group to change</param>
        /// <returns></returns>
        private GroupViewModel ConvertToViewModel(Group group)
        {

            var viewGroup = new GroupViewModel()
            {
                Id = group.Id,
                Name = group.Name,
                ParentId = group.Parent != null ? (int?)group.Parent.Id : null,
                ParentName = group.Parent!=null ? group.Parent.Name:string.Empty,
                DocumentPrefix = group.DocumentPrefix != null ? group.DocumentPrefix : string.Empty,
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
        private Nato.Cms.Models.Domain.Group ConvertToDomainModel(GroupViewModel viewModel)
        {
            var group = new Group(viewModel.Id, viewModel.Name)
                        {
                            GroupType = viewModel.GroupType,
                            DocumentPrefix = viewModel.DocumentPrefix != null ? viewModel.DocumentPrefix : string.Empty
                        };

            if (viewModel.ParentId != null)
            {
                group.ChangeParent(m_Repository.Get(viewModel.ParentId.Value));
            }
            return group;
        }

        /// <summary>
        /// Returns a view to manage a specifice group
        /// </summary>
        /// <param name="id">Id of the group</param>
        /// <returns>View for managing a group</returns>
        public ActionResult Manage(int id)
        {
            var group = m_Repository.Get(id);
            var groupView = ConvertToViewModel(group);
            return View("Manage", groupView);
        }
    }
}