using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Domain.Repositories.Exceptions;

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
        private readonly GenericRepository<NatoAgency> m_AgencyRepository;

        /// <summary>
        /// Document owner repository
        /// </summary>
        private readonly GenericRepository<DocumentOwner> m_documentOwnerRepository;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="controller"></param>
        public NatoAgencyController(
            GenericRepository<NatoAgency> agencyRepository,
            GenericRepository<DocumentOwner> documentOwner)
        {
            m_AgencyRepository = agencyRepository;
            m_documentOwnerRepository = documentOwner;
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
                agencies = m_AgencyRepository.Get()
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
                var agency = m_AgencyRepository.Get(id);
                var model = ConvertToViewModel(agency);
                PopulateViewModelSelectList(model);
                view = View(model);
            }
            catch (EntityNotFoundException)
            {
                ModelState.AddModelError(string.Empty, "NATO Agency not found");
                view = View();
            }
            catch (Exception exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                view = View();
            }

            return view;
        }

        /// <summary>
        /// Updates NATO agency
        /// </summary>
        /// <param name="model">Agency to update</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NatoAgencyViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                try
                {
                    var body = m_documentOwnerRepository.Get<NatoBody>(model.SeniorBodyId);
                    var domainModel = new NatoAgency(model.Name, body, model.Id);
                    m_AgencyRepository.Save(domainModel);
                    view = RedirectToActionPermanent("Index");
                }
                catch (Exception exception)
                {
                    view = View(model);
                    ModelState.AddModelError(string.Empty, exception.Message);
                    PopulateViewModelSelectList(model);
                }
            }
            else
            {
                view = View(model);
                PopulateViewModelSelectList(model);
            }

            return view;
        }

        /// <summary>
        /// Returns view to create new Agency
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult New()
        {
            var model = new NatoAgencyViewModel();
            PopulateViewModelSelectList(model);
            return View(model);
        }

        /// <summary>
        /// Creates the new agency in the sytem
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New(NatoAgencyViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                try
                {
                    var natoBody = m_documentOwnerRepository.Get<NatoBody>(model.SeniorBodyId);
                    var agency = new NatoAgency(model.Name, natoBody);
                    m_AgencyRepository.Save(agency);
                    view = RedirectToActionPermanent("Index");
                }
                catch (Exception exception)
                {
                    view = View(model);
                    PopulateViewModelSelectList(model);
                    ModelState.AddModelError(string.Empty, exception.Message);
                }
            }
            else
            {
                view = View(model);
                PopulateViewModelSelectList(model);
            }

            return view;
        }

        /// <summary>
        /// Populates the view model with the appropriate select list data
        /// </summary>
        /// <param name="model"></param>
        private void PopulateViewModelSelectList(NatoAgencyViewModel model)
        {
            var natoBodies = m_documentOwnerRepository.Get<NatoBody>();

            if (natoBodies.Any())
            {
                model.NatoBodies = new SelectList(natoBodies, "Id", "Name");
            }
            else
            {
                throw new ApplicationException(
                    "No active NATO Bodies found. Required to make modifications to NATO Agency List");
            }
        }

        /// <summary>
        /// Return view for archiving an Agency
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Archive(int id)
        {
            ActionResult view;

            try
            {
                var agency = m_AgencyRepository.Get(id);
                var model = new NatoAgencyViewModel()
                {
                    Id = agency.Id,
                    Name = agency.Name,
                };
                view = View(model);
            }
            catch (EntityNotFoundException)
            {
                ModelState.AddModelError(string.Empty, "NATO agency not found");
                view = View();
            }
            catch (Exception exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                view = View();
            }

            return view;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Archive(NatoAgencyViewModel model)
        {
            ActionResult view;

            try
            {
                var agency = m_AgencyRepository.Get(model.Id);
                m_AgencyRepository.Archive(agency.Id);
                view = RedirectToActionPermanent("Index");
            }
            catch (EntityNotFoundException)
            {
                ModelState.AddModelError(string.Empty, "NATO Agency not found");
                view = View(model);
            }
            catch (Exception exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                view = View(model);
            }

            return view;
        }
    }
}
