using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for managing Support Staff.
    /// </summary>
    public class SupportStaffController : Controller
    {
        /// <summary>
        /// Repository facade to use for database access.
        /// </summary>
        private RepositoryFacade m_repositoryFacade;

        /// <summary>
        /// Creates a new SupportStaffController with the passed parameters.
        /// </summary>
        /// <param name="repositoryFacade">The repositories to use for data access.</param>
        public SupportStaffController(RepositoryFacade repositoryFacade)
        {
            m_repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Gets a list of Support Staff within the system.
        /// </summary>
        /// <returns>View containing a table of support staff.</returns>
        public ActionResult Index()
        {
            var supportStaffs = m_repositoryFacade.ParticipatingEntityRepository.Get<SupportStaff>();
            return View("Index", supportStaffs);
        }

        /// <summary>
        /// Gets the new view to create a new Support Staff group.
        /// </summary>
        /// <returns>View containing the form to create a new Support Staff group.</returns>
        [HttpGet]
        public ActionResult New()
        {
            return View("New");
        }

        /// <summary>
        /// Processes data from the new view form.
        /// </summary>
        /// <param name="viewModel">Form data from the view.</param>
        /// <returns>View containing the saving result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]SupportStaffViewModel viewModel)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = ConvertToDomainModel(viewModel);
                    m_repositoryFacade.ParticipatingEntityRepository.Save(domainModel);

                    result = RedirectToAction("Index");
                }
                catch (DbUpdateException ex)
                {
                    if (SqlErrorHandler.CheckForUniqueError(ex))
                    {
                        ModelState.AddModelError(string.Empty, "One or more fields contain a value that is already used within the system.");
                        result = View("New", viewModel);
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            else
            {
                result = View("New", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Converts a support staff view model to a domain model.
        /// </summary>
        /// <param name="viewModel">The view model to convert from.</param>
        /// <returns>Domain model for the passed view model.</returns>
        private SupportStaff ConvertToDomainModel(SupportStaffViewModel viewModel)
        {
            var domainModel = new SupportStaff(viewModel.Name, viewModel.Id)
            {
                Abbreviation = viewModel.Abbreviation
            };

            return domainModel;
        }
    }
}