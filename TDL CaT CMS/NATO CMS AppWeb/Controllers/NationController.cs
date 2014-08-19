using Nato.Cms.App.Web.Models;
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
        /// Repository to be used by controller
        /// </summary>
        private NationRepository m_repository = null;
        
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


        private void SetUpContext()
        {
            var connection = new SqlConnection("Server=localhost;Database=cms;Trusted_Connection=True;");
            m_repository =  NationRepository.Create(connection);
        }


        public ActionResult Create([Bind(Exclude="Id")]NationViewModel model)
        {
            if(ModelState.IsValid)
            {
                SetUpContext();
                var nation = new Nation(model.Name);
                nation.Name = model.Name;
                nation.Abbreviation = model.Abbreviation;
                nation.ShortAbbreviation = model.ShortAbbreviation;
                m_repository.Save(nation);
            }

            return View("New",model);
        }
	}
}