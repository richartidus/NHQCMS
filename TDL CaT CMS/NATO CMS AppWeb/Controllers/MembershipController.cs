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
    /// Controller for Membership actions
    /// </summary>
    public class MembershipController : Controller
    {
        /// <summary>
        /// Repository for the controller
        /// </summary>
        private readonly IMembershipRepository m_repository = default(IMembershipRepository);

        /// <summary>
        /// Create the controller with the passed repository
        /// </summary>
        /// <param name="repository">The repository to use</param>
        public MembershipController(IMembershipRepository repository)
        {
            m_repository = repository;
        }

        /// <summary>
        /// Default action
        /// </summary>
        /// <returns>View with all memberships listed</returns>
        public ActionResult Index()
        {
            return View(m_repository.Get());
        }

        /// <summary>
        /// Get the new membership view
        /// </summary>
        /// <returns>View with form to create a new membership</returns>
        public ActionResult New()
        {
            return View();
        }

        /// <summary>
        /// Create a new membership using POST data
        /// </summary>
        /// <param name="model">Model the form will bind to</param>
        /// <returns>The same form if model is invalid or redirect to index</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]MembershipViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var membership = ConvertToEntity(model);
                    m_repository.Save(membership);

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
        // GET: /Membership/Update/5
        public ActionResult Update(int id)
        {
            var view = default(ActionResult);

            try
            {
                var membership = m_repository.Get(id);
                view = View(membership);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        //
        // POST: /Membership/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(MembershipViewModel model)
        {
            ActionResult returnView = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var membership = ConvertToEntity(model);

                    m_repository.Save(membership);
                    returnView = RedirectToAction("index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return returnView;
        }

        //
        // GET: /Membership/Delete/5
        [HttpGet]
        public ActionResult Delete(int id)
        {
            return View(m_repository.Get(id));
        }

        //
        // POST: /Membership/Delete/5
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

        private static Membership ConvertToEntity(MembershipViewModel model)
        {
            var membership = new Membership(model.Name, model.Id);

            return membership;
        }
    }
}
