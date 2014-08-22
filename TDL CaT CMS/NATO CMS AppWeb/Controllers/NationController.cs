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
        /// private member variable for <see cref="Repository"/> property
        /// </summary>
        private NationRepository m_repository = null;

        /// <summary>
        /// Nation repository controller will use
        /// </summary>
        private NationRepository Repository
        {
            get
            {
                if (m_repository == null)
                {
                    var factory = new EntityFrameworkRepositoryFactory<NationRepository>();
                    m_repository = factory.CreateRepository("CmsContext");
                }
                return m_repository;
            }
        }
       
        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all nations</returns>      
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult New()
        {
            return View("New", new NationViewModel());
        }

        /// <summary>
        /// Creates a new Nation
        /// </summary>
        /// <param name="model">Nation model</param>
        /// <returns></returns>
        public ActionResult Create([Bind(Exclude="Id")]NationViewModel model)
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
                    Repository.Save(nation);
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