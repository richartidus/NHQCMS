using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    [RequireSuperUser]
    public class MovementsController : CmsController
    {
        

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        public MovementsController(UnitOfWork unitOfWork):base(unitOfWork)
        {
           
        }
     
        #region Movement History
        [HttpGet]
        [GroupSideBar("docId", GroupSource.DocumentFileId)]
        public ActionResult UpdateMovementHistory(int docId)
        {
            //ChangeProposal doc = _repositoryFacade.DocumentRepository.Get<ChangeProposal>().First(cp=>cp.Id.Equals(docId));
            FileRevision doc = GetRepository<FileRevision>().Get(docId);

            Meeting currentMeeting = GetRepository<Meeting>().Get().First(m => DateTime.Compare(m.End,DateTime.UtcNow)>=0);
            MovementHistoryViewModel viewModel = new MovementHistoryViewModel
            {
                Movements=GetRepository<Movement>().Get().ToList(),
                RecentMeetingNumbers = GetRepository<Meeting>().Get().Where(m=>(currentMeeting.Id-2)<=m.Id && m.Id<currentMeeting.Id).ToList(),
                DocumentId=doc.Id,
                DocumentName = doc.Name,
                MovedTime = DateTime.UtcNow,
                MeetingNumber=currentMeeting.Number,
                ChangePropId =doc.DocumentId,
                MovementId=GetRepository<MovementHistory>().Get().Last(mh => mh.ChangePropId.Equals(doc.DocumentId)).MovementId,
            };
            viewModel.RecentMeetingNumbers.Add(currentMeeting);
            viewModel.MeetingId = currentMeeting.Id;
            return View("ChangeMovement",viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [GroupSideBar("DocumentId", GroupSource.DocumentFileId)]
        public ActionResult UpdateMovementHistory(MovementHistoryViewModel model)
        {
            ActionResult view = View("ChangeMovement",model);

            if (ModelState.IsValid)
            {
                try
                {
                    MovementHistory history = ConvertToMovementHistory(model);
                    history.Movemnt = GetRepository<Movement>().Get(history.MovementId);
                    history.ChangeProp = GetRepository<ChangeProposal>().Get(history.ChangePropId);
                    
                    GetRepository<MovementHistory>().Save(history);

                    view = RedirectToAction("Document", "Documents", new { docId = model.DocumentId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            
            return view;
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