using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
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
            var supportStaffs = m_repositoryFacade.ParticipatingEntityRepository.Get<SupportStaff>().OrderBy(supportStaff => supportStaff.Name);
            return View("Index", supportStaffs);
        }

        /// <summary>
        /// Gets the new view to create a new Support Staff group.
        /// </summary>
        /// <returns>View containing the form to create a new Support Staff group.</returns>
        [HttpGet]
        public ViewResult New()
        {
            return View("New");
        }
    }
}