using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class ActionItemController : Controller
    {
        /// <summary>
        /// Repository this controller will use.
        /// </summary>
        private readonly RepositoryFacade repository = default(RepositoryFacade);

        /// <summary>
        /// Constructor with simple repository pattern.
        /// </summary>
        /// <param name="repository"></param>
        public ActionItemController(RepositoryFacade repository)
        {
            this.repository = repository;
        }

        /// <summary>
        /// Nations can be either excluded or included in the Action Item.
        /// </summary>
        /// <returns>Returns the nation names and id's in JSON format.</returns>
        public JsonResult GetListOfNations()
        {
            var returnable = new List<DocumentOwnerViewModel>();
            var documentOwners = repository.DocumentOwnerRepository.Get();
            foreach (var documentOwner in documentOwners)
            {
                returnable.Add(
                    new DocumentOwnerViewModel
                    {
                        Abbreviation = documentOwner.Abbreviation,
                        Id = documentOwner.Id
                    });
            }
            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveActionItem(ActionItemViewModel viewModel)
        {
            throw new NotImplementedException();
        }

	}
}