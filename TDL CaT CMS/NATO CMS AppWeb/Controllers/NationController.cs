using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for Nation views
    /// </summary>
    public class NationController : Controller
    {
        /// <summary>
        /// Repository this controller will use
        /// </summary>
        private readonly INationRepository m_repository = default(INationRepository);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="repository">Repository to use </param>
        public NationController(INationRepository repository)
        {
            m_repository = repository;
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all nations</returns>      
        public ActionResult Index()
        {
            
            var nations = m_repository.Get().Select(nation => new NationViewModel() { Id = nation.Id, Name = nation.Name, Abbreviation = nation.Abbreviation, ShortAbbreviation = nation.ShortAbbreviation }).OrderBy(nation => nation.Name);
            return View("Index", nations);
        }

        [HttpGet]
        public ActionResult New()
        {
            return View("New", new NationViewModel());
        }

        /// <summary>
        /// Creates a new Nation
        /// </summary>
        /// <param name="model">Nation model</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]NationViewModel model)
        {
            ActionResult returnResult = View(model);
            
            if (ModelState.IsValid)
            {
                var nation = ConvertToEntity(model);

                try
                {
                    m_repository.Save(nation);
                    returnResult = RedirectToAction("index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return returnResult;
        }

        /// <summary>
        /// Converts view model to entity
        /// </summary>
        /// <param name="model">View Model to convert</param>
        /// <returns>Nation entity</returns>
        private static Nation ConvertToEntity(NationViewModel model)
        {
            var nation = new Nation(model.Name, model.Id);
            nation.Abbreviation = model.Abbreviation;
            nation.ShortAbbreviation = model.ShortAbbreviation;
            return nation;
        }

        /// <summary>
        /// Returns edit view for Nation matching supplied Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            var view = default(ActionResult);           
            try
            {
                var nation = m_repository.Get(id);

                var model = new NationViewModel()
                {
                    Id=nation.Id,
                    Name = nation.Name,
                    Abbreviation = nation.Abbreviation,
                    ShortAbbreviation=nation.ShortAbbreviation                  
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
        /// Updates a Nation based on the returned Nation view model
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NationViewModel model)
        {
            ActionResult returnView = View(model);

            if(ModelState.IsValid)
            {
                var nation = ConvertToEntity(model);

                try
                {

                    m_repository.Save(nation);
                    returnView = RedirectToAction("index");
                }
                catch(Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return returnView;
        }
  
    }
}