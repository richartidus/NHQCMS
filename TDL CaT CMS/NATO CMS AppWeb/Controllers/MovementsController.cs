using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Filters;
using System.Net;

namespace Nato.Cms.App.Web.Controllers
{
    [RequireSuperUser]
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
            List<MovementsViewModel> movements = _repositoryFacade.MovementRepository.Get().Select(ConvertToToViewModel).OrderBy(m=>m.MovementOrder).ToList();
            
            return View(movements);
        }
        #region New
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
        #endregion
        #region Update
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
                    Movement oldMovement = _repositoryFacade.MovementRepository.Get(mvm.MovementId);
                    Movement newMovement = new Movement(mvm.MovementName,mvm.MovementOrder,oldMovement.AllowRevisions,oldMovement.AllowVote,mvm.MovementId);
                    _repositoryFacade.MovementRepository.Save(newMovement);

                    view = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return view;
        }
        #endregion
        #region Movement History
        [HttpGet]
        public ActionResult UpdateMovementHistory(int docId)
        {
            ChangeProposal doc = _repositoryFacade.ChangeProposalRepository.Get().First(cp=>cp.DocFileId.Equals(docId));
            Meeting currentMeeting = _repositoryFacade.MeetingRepository.Get().First(m => DateTime.Compare(m.End,DateTime.UtcNow)>=0);
            MovementHistoryViewModel viewModel = new MovementHistoryViewModel
            {
                Movements=_repositoryFacade.MovementRepository.Get().ToList(),
                RecentMeetingNumbers = _repositoryFacade.MeetingRepository.Get().Where(m=>(currentMeeting.Id-2)<=m.Id && m.Id<currentMeeting.Id).ToList(),
                DocumentId=doc.DocFile.Id,
                DocumentName = doc.DocFile.Name,
                MovedTime = DateTime.UtcNow,
                MeetingNumber=currentMeeting.Number,
                ChangePropId =doc.Id,
                MovementId=_repositoryFacade.MovementHistoryRepository.Get().Last(mh => mh.ChangePropId.Equals(doc.Id)).MovementId,
            };
            viewModel.RecentMeetingNumbers.Add(currentMeeting);
            viewModel.MeetingId = currentMeeting.Id;
            return View("ChangeMovement",viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateMovementHistory(MovementHistoryViewModel model)
        {
            ActionResult view = View("ChangeMovement",model);

            if (ModelState.IsValid)
            {
                try
                {
                    MovementHistory history = ConvertToMovementHistory(model);
                    history.Movemnt = _repositoryFacade.MovementRepository.Get(history.MovementId);
                    history.ChangeProp = _repositoryFacade.ChangeProposalRepository.Get(history.ChangePropId);
                    
                    _repositoryFacade.MovementHistoryRepository.Save(history);

                    view = RedirectToAction("Document", "Documents", new { docId = model.DocumentId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            
            return view;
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
                MovementName = movement.Name,
                MovementOrder=movement.MovementOrder,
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
            return new Movement(mvm.MovementName,mvm.MovementOrder,true,true,mvm.MovementId);
        }

        private static MovementHistory ConvertToMovementHistory(MovementHistoryViewModel movehist)
        {
            MovementHistory history = new MovementHistory(movehist.ChangePropId, movehist.MovementId, movehist.MeetingId);
            history.ChangeTime(movehist.MovedTime);

            return history;
        }
        #endregion
    }
}