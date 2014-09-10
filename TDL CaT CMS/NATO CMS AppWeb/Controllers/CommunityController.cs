using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Community actions
    /// </summary>
    public class CommunityController : Controller
    {
        /// <summary>
        /// Repository for the controller
        /// </summary>
        private readonly ICommunityRepository m_repository = default(ICommunityRepository);

        /// <summary>
        /// Create the controller with the passed repository
        /// </summary>
        /// <param name="repository">The repository to use</param>
        public CommunityController(ICommunityRepository repository)
        {
            m_repository = repository;
        }

        /// <summary>
        /// Default action
        /// </summary>
        /// <returns>View with all communities listed</returns>
        public ActionResult Index()
        {
            var communities = m_repository.Get();
            var view = View("Index", communities);
            
            return view;
        }

        /// <summary>
        /// Get the new community view
        /// </summary>
        /// <returns>View with form to create a new community</returns>
        public ActionResult New()
        {
            return View("New");
        }

        /// <summary>
        /// Create a new community using POST data
        /// </summary>
        /// <param name="model">Model the form will bind to</param>
        /// <returns>The same form if model is invalid or redirect to index</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]CommunityViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var community = ConvertToEntity(model);
                    m_repository.Save(community);

                    returnResult = RedirectToAction("index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return returnResult;
        }

        //
        // GET: /Community/Update/5
        public ActionResult Update(int id)
        {
            var view = default(ActionResult);

            try
            {
                var community = m_repository.Get(id);
                view = View("Update", community);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        //
        // POST: /Community/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(CommunityViewModel model)
        {
            ActionResult returnView = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var community = ConvertToEntity(model);

                    m_repository.Save(community);
                    returnView = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return returnView;
        }

        //
        // GET: /Community/Delete/5
        public ActionResult Delete(int id)
        {
            return View("Delete", m_repository.Get(id));
        }

        //
        // POST: /Community/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                m_repository.Delete(id);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        /// <summary>
        /// Converts a CommunityViewModel to a Community entity
        /// </summary>
        /// <param name="model">CommunityViewModel to convert</param>
        /// <returns>Community entity</returns>
        private static Community ConvertToEntity(CommunityViewModel model)
        {
            var community = new Community(model.Name, model.Id);

            return community;
        }
    }
}
