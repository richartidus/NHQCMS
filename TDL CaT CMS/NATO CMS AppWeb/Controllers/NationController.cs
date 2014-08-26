using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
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
            return View();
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
        public ActionResult New([Bind(Exclude="Id")]NationViewModel model)
        {
            ViewResult returnView = View("new",model);
            
            if(ModelState.IsValid)
            {
                var nation = new Nation(model.Name);
                nation.Name = model.Name;
                nation.Abbreviation = model.Abbreviation;
                nation.ShortAbbreviation = model.ShortAbbreviation;

                try
                {
                    m_repository.Save(nation);
                    returnView = View("index");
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