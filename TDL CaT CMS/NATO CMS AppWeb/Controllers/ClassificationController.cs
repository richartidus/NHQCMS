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
    /// Controller for Classification actions
    /// </summary>
    public class ClassificationController : Controller
    {
        /// <summary>
        /// Repository this controller will use
        /// </summary>
        private readonly IClassificationRepository m_repository = default(IClassificationRepository);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="repository">Repository to use</param>
        public ClassificationController(IClassificationRepository repository)
        {
            m_repository = repository;
        }

        //
        // GET: /Classification/
        public ActionResult Index()
        {
            var classifications = m_repository.Get()
                .Select(classification => new ClassificationViewModel()
                {
                    Id = classification.Id,
                    Name = classification.Name,
                    InternetTransmissible = classification.InternetTransmissible
                })
                .OrderBy(classification => classification.Name);
            return View("Index", classifications);
        }

        //
        // GET: /Classification/New
        public ActionResult New()
        {
            return View("New", new ClassificationViewModel());
        }

        //
        // POST: /Classification/New
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]ClassificationViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                var classification = ConvertToEntity(model);

                try
                {
                    m_repository.Save(classification);
                    returnResult = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return returnResult;
        }

        //
        // GET: /Classification/Update/5
        public ActionResult Update(int id)
        {
            var view = default(ActionResult);

            try
            {
                var classification = m_repository.Get(id);

                var viewModel = new ClassificationViewModel()
                {
                    Id = classification.Id,
                    Name = classification.Name,
                    InternetTransmissible = classification.InternetTransmissible
                };

                view = View("Update", viewModel);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        //
        // POST: /Classification/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(ClassificationViewModel model)
        {
            ActionResult returnView = View("Update", model);

            if (ModelState.IsValid)
            {
                var classificaiton = ConvertToEntity(model);

                try
                {
                    m_repository.Save(classificaiton);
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
        /// Converts a ClassificationViewModel to a Classification model
        /// </summary>
        /// <param name="model">The view model to convert form</param>
        /// <returns>Classification model</returns>
        private static Classification ConvertToEntity(ClassificationViewModel model)
        {
            var classification = new Classification(model.Name, model.InternetTransmissible, model.Id);
            return classification;
        }
    }
}
