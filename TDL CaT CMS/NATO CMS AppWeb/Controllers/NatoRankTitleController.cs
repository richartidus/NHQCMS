using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Antlr.Runtime;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class NatoRankTitleController : Controller
    {
        /// <summary>
        /// Repository this controller will use
        /// </summary>
        private readonly INatoRankTitleRepository m_natoRankTitleRepository = default(INatoRankTitleRepository);
        
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="repository">Repository to use.</param>
        public NatoRankTitleController(INatoRankTitleRepository repository)
        {
            m_natoRankTitleRepository = repository;
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all NATO Ranks and Titles</returns>      
        public ActionResult Index()
        {
            var ranks = m_natoRankTitleRepository.Get().OrderBy(natoRankTitle => natoRankTitle.Name);
            return View("Index", ranks);
        }

        /// <summary>
        /// Returns view with a form to create a new NATO Rank or Title.
        /// </summary>
        /// <returns>View with a new NATO rank or title form.</returns>
        [HttpGet]
        public ActionResult New()
        {
            var model = new NatoRankTitleViewModel();

            return View("New", model);
        }

        /// <summary>
        /// Creates a new NATO rank or title.
        /// </summary>
        /// <param name="model">NatoRankTitle model.</param>
        /// <returns>View with errors, or redirection to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]NatoRankTitleViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    m_natoRankTitleRepository.Save(ConvertToEntity(model));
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
        /// Gets page to update a NATO rank or title.
        /// </summary>
        /// <param name="id">ID of the rank/title to update.</param>
        /// <returns>View with update form.</returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            var view = default(ActionResult);
            
            try
            {
                var natoRankTitle = m_natoRankTitleRepository.Get(id);

                var model = new NatoRankTitleViewModel
                {
                    Id = natoRankTitle.Id,
                    Name = natoRankTitle.Name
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
        /// Updates a NATO rank or title.
        /// </summary>
        /// <param name="model">Submitted NATO rank or title.</param>
        /// <returns>View with errors or redirection to index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NatoRankTitleViewModel model)
        {
            ActionResult returnView = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var natoRankTitle = ConvertToEntity(model);
                    m_natoRankTitleRepository.Save(natoRankTitle);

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
        /// Converts a NatoRankTitleViewModel to a NatoRankTitle entity
        /// </summary>
        /// <param name="model">NatoRankTitleViewModel to convert</param>
        /// <returns>NatoRankTitle entity</returns>
        private static NatoRankTitle ConvertToEntity(NatoRankTitleViewModel model)
        {
            var natoRankTitle = new NatoRankTitle(model.Name, model.Id);

            return natoRankTitle;
        }
    }
}
