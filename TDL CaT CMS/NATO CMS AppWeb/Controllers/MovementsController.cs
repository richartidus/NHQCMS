using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class MovementsController : Controller
    {
        private readonly IMovementRepository _movementRepository = default (IMovementRepository);

        public MovementsController(IMovementRepository movementRepository)
        {
            _movementRepository = movementRepository;
        }

        public ActionResult Index()
        {
            List<MovementsViewModel> movements = _movementRepository.Get().Select(ConvertToToViewModel).ToList();

            return View(movements);
        }

        [HttpGet]
        public ActionResult New()
        {
            return View("New", new MovementsViewModel());
        }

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
                    _movementRepository.Save(movement);
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty,ex.Message);
                }
            }
            return returnResult;
        }

        private static MovementsViewModel ConvertToToViewModel(Movement movement)
        {
            MovementsViewModel movementsView= new MovementsViewModel
            {
                MovementId = movement.Id,
                MovementName = movement.Name
            };

            return movementsView;
        }

        private static Movement ConvertToDomainModel(MovementsViewModel mvm)
        {
            return new Movement(mvm.MovementName,mvm.MovementId);
        }
    }
}