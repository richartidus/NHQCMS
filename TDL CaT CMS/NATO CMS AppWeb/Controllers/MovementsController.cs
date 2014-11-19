using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class MovementsController : Controller
    {
        private readonly RepositoryFacade _repositoryFacade = default (RepositoryFacade);

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public MovementsController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>Index View</returns>
        public ActionResult Index()
        {
            List<MovementsViewModel> movements = _repositoryFacade.MovementRepository.Get().Select(ConvertToToViewModel).ToList();

            return View(movements);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>New movement View</returns>
        [HttpGet]
        public ActionResult New()
        {
            return View("New", new MovementsViewModel());
        }

        /// <summary>
        /// Create New Movements
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] MovementsViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    Movement movement = ConvertToDomainModel(model);
                    _repositoryFacade.MovementRepository.Save(movement);
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty,ex.Message);
                }
            }
            return returnResult;
        }

        /// <summary>
        /// convert Movement to MovementViewModel
        /// </summary>
        /// <param name="movement"></param>
        /// <returns></returns>
        private static MovementsViewModel ConvertToToViewModel(Movement movement)
        {
            MovementsViewModel movementsView= new MovementsViewModel
            {
                MovementId = movement.Id,
                MovementName = movement.Name
            };

            return movementsView;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mvm"></param>
        /// <returns></returns>
        private static Movement ConvertToDomainModel(MovementsViewModel mvm)
        {
            return new Movement(mvm.MovementName,mvm.MovementId);
        }
    }
}