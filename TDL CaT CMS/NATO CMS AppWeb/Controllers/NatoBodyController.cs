using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller used for managing partcipating entities
    /// </summary>
    [RequireSuperUser]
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
            var natoBodies = m_participatingEntityRepository.Get<NatoBody>().Select(m => new NatoBodyViewModel() { Id = m.Id, Name = m.Name, Abbreviation = m.Abbreviation });
            return View(natoBodies);
        }

        /// <summary>
        /// Returns a view for setting 
        /// </summary>
        /// <returns>View for creating new </returns>
        [HttpGet]
        public ActionResult New()
        {
            var model = new NatoBodyViewModel();
            return View(model);
        }

        /// <summary>
        /// Creates a new NATO body based on the view model supplied
        /// </summary>
        /// <param name="model">NATO body to create</param>
        /// <returns>View depending on action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]NatoBodyViewModel model)
        {
            ActionResult view;
            if (ModelState.IsValid)
            {
                try
                {
                    var natoBody = new NatoBody(model.Name, model.Id)
                    {Abbreviation = model.Abbreviation};
                    m_participatingEntityRepository.Save(natoBody);
                    view = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    view = View(model);
                    ModelState.AddModelError("",ex.Message);
                }
                
            }
            else
            {
                view = View(model);
            }
            return view;

        }

        /// <summary>
        /// Returns a view for editing a NATO body matching the specified id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            ActionResult view = default(ActionResult);

            try
            {
                var natoBody = m_participatingEntityRepository.Get<NatoBody>(id);
                var viewModel = new NatoBodyViewModel()
                {
                    Id = natoBody.Id,
                    Name = natoBody.Name,
                    Abbreviation = natoBody.Abbreviation,
                };
                view = View(viewModel);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }
            return view;

        }

        /// <summary>
        /// Carries out an update action with the supplied model
        /// </summary>
        /// <param name="model">Model to update</param>
        /// <returns>Depending on success a different action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NatoBodyViewModel model)
        {
            ActionResult returnResult;

            if (ModelState.IsValid)
            {
                try
                {
                    var natoBody = new NatoBody(model.Name, model.Id) { Abbreviation = model.Abbreviation };
                    m_participatingEntityRepository.Save(natoBody);
                    returnResult = RedirectToAction("Index");
                }
                catch (Exception)
                {

                    returnResult = View(model);
                }
                
            }
            else
            {
                returnResult = View(model);
            }
            return returnResult;
        }

        /// <summary>
        /// Returns a view for deleting the specified Nato body
        /// </summary>
        /// <param name="id">Id of the NATO body to delete</param>
        /// <returns>Result of the action.</returns>
        [HttpGet]
        public ActionResult Delete(int id)
        {
            ActionResult returnView = default(ActionResult);

            try
            {
                var natoBody = m_participatingEntityRepository.Get<NatoBody>(id);
                var viewModel = new NatoBodyViewModel()
                {
                    Id = natoBody.Id,
                    Name = natoBody.Name,
                    Abbreviation = natoBody.Abbreviation,
                };

                returnView = View(viewModel);
            }
            catch (EntityNotFoundException)
            {
                returnView = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                var errorMessage = new ErrorAlertView()
                {
                    Description = "There was an error deleting the NATO body",
                    Message = ex.Message,
                    Title = "Delete Error",
                };

                returnView = errorMessage.ErrorViewResult;
            }
            
            return returnView;
        }

        /// <summary>
        /// Deletes the supplied models from the system views
        /// </summary>
        /// <param name="model">NATO body to delete</param>
        /// <returns>Result dependant on the view</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(NatoBodyViewModel model)
        {
            var returnView = default(ActionResult);

            try
            {
                m_participatingEntityRepository.Archive(model.Id);
                returnView = RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                returnView = View(model);               
            }
            return returnView;
        }



    }
}