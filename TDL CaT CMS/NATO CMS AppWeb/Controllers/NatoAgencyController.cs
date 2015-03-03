using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Handles requests from views for the NATO Agency object
    /// </summary>
    [RequireSuperUser]
    public class NatoAgencyController : Controller
    {
        /// <summary>
        /// Agency repository
        /// </summary>
        private INatoAgencyRepository m_agencyRepository;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="controller"></param>
        public NatoAgencyController(INatoAgencyRepository repository)
        {
            m_agencyRepository = repository;
        }

        /// <summary>
        /// Returns view with all the agencies currently stored
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Index()
        {
            IEnumerable<NatoAgencyViewModel> agencies = new List<NatoAgencyViewModel>();
            try
            {
                agencies = m_agencyRepository.Get()
                    .Select(ConvertToViewModel);
            }
            catch (Exception exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
            }

            return View(agencies);
        }

        private NatoAgencyViewModel ConvertToViewModel(NatoAgency agency)
        {
            return new NatoAgencyViewModel()
            {
                Id = agency.Id,
                Name = agency.Name,
                SeniorBodyId = agency.SeniorNatoBody.Id,
                SeniorBodyName = agency.SeniorNatoBody.Name,
            };
        }

        /// <summary>
        /// Gets the details of the Nato Agency
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            ActionResult view;

            try
            {
                var agency = m_agencyRepository.Get(id);
                var model = ConvertToViewModel(agency);
                view = View(model);
            }
            catch (Exception exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                view = View();
            }
            return view;
        }
    }
}