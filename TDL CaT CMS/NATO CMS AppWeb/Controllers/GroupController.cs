using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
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
        /// Creates a new group based on model
        /// </summary>
        /// <param name="model">Model to create</param>
        /// <returns>View</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        
        public ActionResult New([Bind(Exclude = "Id")]GroupViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                var group = ConvertToDomainModel(model);

                try
                {
                    m_Repository.Save(group);

                    var spContext = new ClientContext("http://192.168.3.21/");
                    spContext.AuthenticationMode = ClientAuthenticationMode.FormsAuthentication;
                    spContext.FormsAuthenticationLoginInfo = new FormsAuthenticationLoginInfo("admin", "B0rw3ll!");

                    var groupSiteInfo = new WebCreationInformation() { Title = model.Name, Url = model.Name.Replace(' ', '_') };
                    var groupSite = spContext.Web.Webs.Add(groupSiteInfo);

                    spContext.Load(spContext.Web.Navigation.QuickLaunch);
                    spContext.ExecuteQuery();

                    var temp = spContext.Web.Navigation.QuickLaunch.ToList();
                    var navNodeInfo = new NavigationNodeCreationInformation(){ Title = model.Name, Url = model.Name.Replace(' ', '_'), AsLastNode = true };
                    spContext.Web.Navigation.QuickLaunch.Where(ql => ql.Title == "Subsites").First().Children.Add(navNodeInfo);

                    spContext.ExecuteQuery();

                    returnResult = RedirectToAction("Index", new { SPHostUrl = SharePointContext.GetSPHostUrl(HttpContext.Request).AbsoluteUri });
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
            catch(Exception)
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

            if (ModelState.IsValid)
            {
                try
                {
                    var group = ConvertToDomainModel(model);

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
        /// Converts a group domain object into a group view model
        /// </summary>
        /// <param name="group">Group to change</param>
        /// <returns></returns>
        private GroupViewModel ConvertToViewModel(Nato.Cms.Models.Domain.Group group)
        {

            var viewGroup = new GroupViewModel()
            {
                Id = group.Id,
                Name = group.Name,
                ParentId = group.Parent!=null?(int?)group.Parent.Id:null,
                ParentName = group.Parent!=null?group.Parent.Name:string.Empty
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
            var group = new Nato.Cms.Models.Domain.Group(viewModel.Id, viewModel.Name);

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