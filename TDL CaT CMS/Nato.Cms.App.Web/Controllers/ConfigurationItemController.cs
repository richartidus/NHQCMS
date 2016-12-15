using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for configuration items
    /// </summary>
    public class ConfigurationItemController : StandardMvcControllerBase<ConfigurationItemViewModel, ConfigurationItem>
    {
        public ConfigurationItemController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Returns view with list of configuration items for the group supplied
        /// </summary>
        /// <returns></returns>
        /// <param name="id">Id of the group to show configuration items for</param>
        [RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, "id")]
        [GroupSideBar("id")]
        public ActionResult Index(int id)
        {
            ActionResult view;

            try
            {
                var group = GetRepository<Group>().Get(id);
                ViewBag.GroupName = group.Name;
                ViewBag.GroupId = group.Id;
                var configurationItems = GetRepository<ConfigurationItem>().Get()
                    .Where(ci => ci.Group == group).Select(ConvertToViewModel);
                view = View("Index", configurationItems);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }

            return view;
        }

        /// <summary>
        /// Returns a view for creating a new configuration item
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, "id")]
        [GroupSideBar("id")]
        public ActionResult New(int id)
        {
            var viewModel = new ConfigurationItemViewModel { GroupId = id };
            AddAvailableCustodiansToViewBag();
            return View("New", viewModel);
        }

        /// <summary>
        /// Override the base New action so we can add attributes to it.
        /// </summary>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, "GroupId")]
        [GroupSideBar("id")]
        public override ActionResult New(ConfigurationItemViewModel model)
        {
            return base.New(model);
        }

        /// <summary>
        /// Gets the update page for a configuration item. Needs this override so we can use attributes.
        /// </summary>
        /// <param name="id">ID of the configuration ID to update.</param>
        /// <returns>View with form to update the configuration item.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "id",
            ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public override ActionResult Update(int id)
        {
            return base.Update(id);
        }

        [HttpPost]
        [RequireInGroupWithPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "id",
            ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public override ActionResult Update(ConfigurationItemViewModel model)
        {
            return base.Update(model);
        }

        /// <summary>
        /// Adds custodians to the view bag
        /// </summary>
        private void AddAvailableCustodiansToViewBag()
        {
            var custodians =
                GetRepository<DocumentOwner>()
                    .Get()
                    .OrderByDescending(custodian => custodian.GetType().ToString())
                    .ThenBy(custodian => custodian.Name);
            ViewBag.Custodians = custodians;
        }

        /// <summary>
        /// Converts a view model into a domain model
        /// </summary>
        /// <param name="model">Model to convert</param>
        /// <returns>Converted Model</returns>
        protected override ConfigurationItem ConvertToDomainModel(ConfigurationItemViewModel model)
        {
            var domainModel = default(ConfigurationItem);

            // Get related entities for assignment later.
            var custodian = GetRepository<DocumentOwner>().Get(model.CustodianId);
            var group = GetRepository<Group>().Get(model.GroupId);

            if (model.Id == default(int))
            {
                // A new item is being created, create new domain model.
                domainModel = new ConfigurationItem(model.Id, model.Name, model.Abbreviation, custodian)
                {
                    Group = group
                };
            }
            else
            {
                // An existing item is being updated, get it from the DB and update.
                domainModel = UnitOfWork.GetRepository<ConfigurationItem>().Get(model.Id);
                domainModel.Name = model.Name;
                domainModel.Abbreviation = model.Abbreviation;
                domainModel.Custodian = custodian;
            }

            return domainModel;
        }

        /// <summary>
        /// Converts the configuration item domain model into the view model
        /// </summary>
        /// <param name="item">Configuration item to convert</param>
        /// <returns></returns>
        protected override ConfigurationItemViewModel ConvertToViewModel(ConfigurationItem item)
        {
            var converter = new ConfigurationItemModelConverter(GetRepository<ConfigurationItemEdition>());
            return converter.ToViewModel(item);
        }

        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(ConfigurationItemViewModel model)
        {
            return RedirectToAction("Index", new { id = model.GroupId });
        }

        protected override ActionResult PrepareNewView(ConfigurationItemViewModel model)
        {
            AddAvailableCustodiansToViewBag();
            return View(model);
        }

        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(ConfigurationItemViewModel model)
        {
            return RedirectToAction("Index", new { id = model.GroupId });
        }

        protected override ActionResult PrepareUpdateView(ConfigurationItemViewModel model)
        {
            AddAvailableCustodiansToViewBag();
            return View(model);
        }

        /// <summary>
        /// Prepares the Delete view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareDeleteView(ConfigurationItemViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful Delete action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareDeleteActionSuccessRedirect(ConfigurationItemViewModel model)
        {
            return RedirectToAction("Index", new { id = model.GroupId });
        }
    }
}
