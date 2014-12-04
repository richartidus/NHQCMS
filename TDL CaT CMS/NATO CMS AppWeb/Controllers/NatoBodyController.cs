using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller used for managing partcipating entities
    /// </summary>
    public class NatoBodyController : Controller
    {
        /// <summary>
        /// Repository for modifying participating entities
        /// </summary>
        private readonly IParticipatingEntityRepository m_participatingEntityRepository;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="participatingEntityRepository">Repositroy this controller will use to store entity</param>
        public NatoBodyController(IParticipatingEntityRepository participatingEntityRepository)
        {
            m_participatingEntityRepository = participatingEntityRepository;
        }


        /// <summary>
        /// Returns view for managing all Nato bodies
        /// </summary>
        /// <returns>Returns view with all </returns>
        public ActionResult Index()
        {          
            var natoBodies = m_participatingEntityRepository.Get<NatoBody>().Select(m=>new NatoBodyViewModel(){Id = m.Id,Name = m.Name,Abbreviation = m.Abbreviation} );
            return View(natoBodies);
        }


	}
}