using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class ReleasabilityController : Controller
    {
        /// <summary>
        /// Repository this controller will use
        /// </summary>
        private readonly IReleasabilityRepository m_releasabilityRepository = default(IReleasabilityRepository);

        /// <summary>
        /// Repository this controller will use to get community information
        /// </summary>
        private readonly ICommunityRepository m_communityRepository = default(ICommunityRepository);

        /// <summary>
        /// Repository this controller will use to get nation information
        /// </summary>
        private readonly INationRepository m_nationRepository = default(INationRepository);

        /// <summary>
        /// Create the controller with the passed repositories
        /// </summary>
        /// <param name="releasabilityRepository">Repository for the Releasability model</param>
        /// <param name="communityRepository">Repository for the Community model</param>
        /// <param name="nationRepository">Repository for the Nation model</param>
        public ReleasabilityController(IReleasabilityRepository releasabilityRepository, ICommunityRepository communityRepository, INationRepository nationRepository)
        {
            m_releasabilityRepository = releasabilityRepository;
            m_communityRepository = communityRepository;
            m_nationRepository = nationRepository;
        }

        /// <summary>
        /// Gets the Index view.
        /// </summary>
        /// <returns>View containing the Index page.</returns>
        public ActionResult Index()
        {
            return View("Index", m_releasabilityRepository.Get());
        }

        /// <summary>
        /// Gets the New view.
        /// </summary>
        /// <returns>View containing the New page.</returns>
        public ActionResult New()
        {
            var viewModel = new ReleasabilityViewModel();

            viewModel.CommunitiesList = m_communityRepository.Get().OrderBy(community => community.Name).ToList();
            viewModel.NationsList = m_nationRepository.Get().OrderBy(nation => nation.Name).ToList();

            return View("New", viewModel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="collection"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult New(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Releasability/Update/5
        public ActionResult Update(int id)
        {
            return View();
        }

        //
        // POST: /Releasability/Update/5
        [HttpPost]
        public ActionResult Update(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
