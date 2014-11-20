using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System.Net;

namespace Nato.Cms.App.Web.Controllers
{
    public class MovementsController : Controller
    {
        private readonly RepositoryFacade _repositoryFacade = default (RepositoryFacade);

        public MovementsController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

        public ActionResult Index()
        {
            List<MovementsViewModel> movements = _repositoryFacade.MovementRepository.Get().Select(ConvertToToViewModel).OrderBy(m=>m.MovementOrder).ToList();
            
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
                    List<int> movements = _repositoryFacade.MovementRepository.Get().Select(m=>m.MovementOrder).OrderBy(m => m).ToList();
                    int[] range = Enumerable.Range(1, movements.Count + 1).Where(i => !movements.Contains(i)).ToArray();
                    movement.ChangeOrder(range.First());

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

        [HttpGet]
        public ActionResult Update(int Id)
        {
            ActionResult view;
            try
            {
                Movement movement = _repositoryFacade.MovementRepository.Get(Id);
                List<MovementsViewModel> movements = _repositoryFacade.MovementRepository.Get().Select(ConvertToToViewModel).OrderBy(m => m.MovementOrder).ToList();
                int[] range = Enumerable.Range(1, movements.Max(m => m.MovementOrder) + 1).Where(i => !movements.Exists(m => m.MovementOrder.Equals(i))).ToArray();
                MovementsViewModel viewModel = ConvertToToViewModel(movement);
                viewModel.AlternativeOrders = range;
                view = View("Update",viewModel);
            }
            catch (Exception)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return view;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(MovementsViewModel mvm)
        {
            ActionResult view = View(mvm);
            if (ModelState.IsValid)
            {
                try
                {
                    Movement movement = ConvertToDomainModel(mvm);
                    _repositoryFacade.MovementRepository.Save(movement);

                    view = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return view;
        }

        private static MovementsViewModel ConvertToToViewModel(Movement movement)
        {
            MovementsViewModel movementsView= new MovementsViewModel
            {
                MovementId = movement.Id,
                MovementName = movement.Name,
                MovementOrder=movement.MovementOrder,
            };

            return movementsView;
        }

        private static Movement ConvertToDomainModel(MovementsViewModel mvm)
        {
            return new Movement(mvm.MovementName,mvm.MovementOrder,mvm.MovementId);
        }
    }
}