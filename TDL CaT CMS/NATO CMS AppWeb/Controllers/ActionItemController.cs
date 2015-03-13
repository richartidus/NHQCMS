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
            var actionItem = new ActionItem();
            try
            {
                actionItem.MeetingId = viewModel.MeetingId;
                if (viewModel.ActionItemNumber == null)
                {
                    var listOfActionItemsForMeeting = repository.ActionItemRepository
                        .Get(air => air.MeetingId == viewModel.MeetingId);
                    int NextActionItemNumber = 1;
                    if (listOfActionItemsForMeeting.Count() > uint.MinValue)
                    {
                        NextActionItemNumber = listOfActionItemsForMeeting
                            .Select(air => air.ActionItemNumber)
                            .Max() + 1;
                    }
                    actionItem.ActionItemNumber = NextActionItemNumber;
                    repository.ActionItemRepository.Save(actionItem);
                }
                else
                {
                    actionItem = repository.ActionItemRepository.Get(ai => ai.MeetingId == viewModel.MeetingId && ai.ActionItemNumber == viewModel.ActionItemNumber).SingleOrDefault();
                }

                

                var meetingActionItem = new MeetingActionItem
                {
                    ActionItemId = actionItem.Id,
                    Deadline = Convert.ToDateTime(viewModel.Deadline),
                    Description = viewModel.ActionDescription,
                    SilenceProcedure = viewModel.SilenceProcedure,
                };
                repository.MeetingActionItemRepository.Save(meetingActionItem);

                foreach (var nation in viewModel.Nations)
                {
                    var actionItemNation = new ActionItemNations
                    {
                        IsIncluded = nation.IsIncluded,
                        NationId = nation.Id,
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

        public JsonResult GetPreviousMeetingActions(ActionItemViewModel viewModel)
        {
            var previousMeetingId = viewModel.MeetingId - 1;

            var meetingActionItems = repository.MeetingActionItemRepository
                .Get(mai => mai.ActionItem.MeetingId == previousMeetingId);

            var meetingActionItemNations = repository.ActionItemNationsRepository
                .Get(ai => ai.MeetingActionItem.ActionItem.MeetingId == previousMeetingId);

            // Create view model for returning to the view.
            var response = new List<ActionItemViewModel>();
            foreach (var meetingActionItem in meetingActionItems)
            {
                var nations = meetingActionItemNations
                    .Where(main => main.MeetingActionItemId == meetingActionItem.Id);
                var nationsViewModel = new List<DocumentOwnerViewModel>();
                foreach (var nation in nations)
	            {
                    var nationViewModel = new DocumentOwnerViewModel
                    {
                        Id = nation.Id,
                        IsIncluded = nation.IsIncluded,
                        Abbreviation = nation.DocumentOwner.Abbreviation
                    };
                    nationsViewModel.Add(nationViewModel);
	            }

                var actionItemViewModel = new ActionItemViewModel
                {
                    ActionItemId = meetingActionItem.ActionItemId,
                    MeetingId = meetingActionItem.ActionItem.MeetingId,
                    ActionItemNumber = meetingActionItem.ActionItem.ActionItemNumber,
                    ActionDescription = meetingActionItem.Description,
                    Deadline = Convert.ToString(meetingActionItem.Deadline),
                    Nations = nationsViewModel,
                    SilenceProcedure = meetingActionItem.SilenceProcedure,
                    MeetingNumber = meetingActionItem.ActionItem.Meeting.Number
                };

                response.Add(actionItemViewModel);
            }

            response = response.OrderBy(r => r.ActionItemNumber).ToList();
            return Json(response, JsonRequestBehavior.AllowGet);
        }

    }
}