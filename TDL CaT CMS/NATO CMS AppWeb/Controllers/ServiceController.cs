using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Filters;

namespace Nato.Cms.App.Web.Controllers
{
    [RequireSuperUser]
    public class ServiceController : Controller
    {
        /// <summary>
        /// Repository this controller will use
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default (RepositoryFacade);
        
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="repository">Repository to use.</param>
        public ServiceController(RepositoryFacade repository)
        {
            _repositoryFacade = repository;
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all services</returns>      
        public ActionResult Index()
        {
            var services = _repositoryFacade.ServiceRepository.Get().OrderBy(service => service.Name);
            return View("Index", services);
        }

        /// <summary>
        /// Returns view with a form to create a new service.
        /// </summary>
        /// <returns>View with a new service form.</returns>
        [HttpGet]
        public ActionResult New()
        {
            var model = new ServiceViewModel();

            return View("New", model);
        }

        /// <summary>
        /// Creates a new service.
        /// </summary>
        /// <param name="model">Service model.</param>
        /// <returns>View with errors, or redirection to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]ServiceViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    _repositoryFacade.ServiceRepository.Save(ConvertToEntity(model));
                    returnResult = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Gets page to update a Service.
        /// </summary>
        /// <param name="id">ID of the service to update.</param>
        /// <returns>View with update form.</returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            ActionResult view;
            
            try
            {
                var service = _repositoryFacade.ServiceRepository.Get(id);

                var model = new ServiceViewModel
                {
                    Id = service.Id,
                    Name = service.Name
                };

                view = View(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Updates a service.
        /// </summary>
        /// <param name="model">Submitted service.</param>
        /// <returns>View with errors or redirection to index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(ServiceViewModel model)
        {
            ActionResult returnView = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var service = ConvertToEntity(model);
                    _repositoryFacade.ServiceRepository.Save(service);

                    returnView = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return returnView;
        }

        /// <summary>
        /// Converts a ServiceViewModel to a Service entity
        /// </summary>
        /// <param name="model">ServiceViewModel to convert</param>
        /// <returns>Service entity</returns>
        private static Service ConvertToEntity(ServiceViewModel model)
        {
            var service = new Service(model.Name, model.Id);

            return service;
        }
    }
}
