using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class ReleasabilityController : Controller
    {
        //
        // GET: /Releasability/
        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /Releasability/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /Releasability/Create
        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Releasability/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Releasability/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /Releasability/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Releasability/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Releasability/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
