using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Filters;

namespace Nato.Cms.App.Web.Controllers
{
    [RequireSuperUser]
    public class MovementsController : Controller
    {
        private readonly RepositoryFacade _repositoryFacade = default (RepositoryFacade);

        public MovementsController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

        public ActionResult Index()
        {
            List<MovementsViewModel> movements = _repositoryFacade.MovementRepository.Get().Select(ConvertToToViewModel).ToList();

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