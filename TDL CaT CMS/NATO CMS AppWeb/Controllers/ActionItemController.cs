using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data;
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
            var returnable = new SaveResultViewModel();
            try
            {
                if (viewModel.ActionItemNumber == null)
                {
                    var listOfActionItemsForMeeting = repository.ActionItemRepository
                        .Get(air => air.MeetingId == viewModel.MeetingId);
                    var NextActionItemNumber = listOfActionItemsForMeeting
                        .Select(air => air.ActionItemNumber)
                        .Max() + 1 ;
                    viewModel.ActionItemNumber = NextActionItemNumber;
                }
                var actionItem = new ActionItem
                {
                    MeetingId = viewModel.MeetingId,
                    ActionItemNumber = viewModel.ActionItemNumber,

                };
                repository.ActionItemRepository.Save(actionItem);

                var meetingActionItem = new MeetingActionItem
                {
                    ActionItemId = actionItem.Id,
                    Deadline = viewModel.Deadline,
                    Description = viewModel.ActionDescription,
                    SilenceProcedure = viewModel.SilenceProcedure,
                };
                repository.MeetingActionItemRepository.Save(meetingActionItem);

                foreach (var nationExempt in viewModel.NationsExempt)
                {
                    var actionItemNation = new ActionItemNations
                    {
                        IsIncluded = false,
                        NationId = nationExempt.Id,
                        MeetingActionItemId = meetingActionItem.Id
                    };
                    repository.ActionItemNationsRepository.Save(actionItemNation);
                }

                foreach (var nationIncluded in viewModel.NationsIncluded)
                {
                    var actionItemNation = new ActionItemNations
                    {
                        IsIncluded = true,
                        NationId = nationIncluded.Id,
                        MeetingActionItemId = meetingActionItem.Id
                    };
                    repository.ActionItemNationsRepository.Save(actionItemNation);
                }

                returnable.Success = true;
            }
            catch (DataException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }
            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

    }
}