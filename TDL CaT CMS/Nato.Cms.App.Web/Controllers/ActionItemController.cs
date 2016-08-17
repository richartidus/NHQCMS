using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    public class ActionItemController : CmsController
    {
        /// <summary>
        /// Constructor with simple repository pattern.
        /// </summary>
        public ActionItemController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Nations can be either excluded or included in the Action Item.
        /// </summary>
        /// <returns>Returns the nation names and id's in JSON format.</returns>
        public JsonResult GetListOfNations()
        {
            var returnable = GetRepository<DocumentOwner>().Get()
                .Select(documentOwner => new ActioneeViewModel(documentOwner));

            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Changes a Meeting Action Item's Status.
        /// </summary>
        /// <param name="id">The Id of the Meeting Action Item.</param>
        /// <returns>Whether or not the update was successful</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", GroupIdSource.ReportActionId)]
        public JsonResult UpdateActionStatus(int id, string status)
        {
            var response = new SaveResultViewModel();
            try
            {
                var meetingAction = GetRepository<ReportAction>().Get(mai => mai.Id == id).FirstOrDefault();
                meetingAction.Status = status;
                GetRepository<ReportAction>().Save(meetingAction);
                response.Success = true;
            }
            catch (DbUpdateException ex)
            {
                response.ExceptionMessage = ex.Message;
            }

            return Json(response, JsonRequestBehavior.AllowGet);
        }

        [RequireInGroupWithPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
        public JsonResult SaveAgendaActionItem(ActionItemViewModel viewModel)
        {
            var returnable = new SaveResultViewModel();
            var existingActionItem = GetRepository<AgendaActionItem>().Get(viewModel.ActionItemId);
            existingActionItem.Deadline = Convert.ToDateTime(viewModel.Deadline);
            existingActionItem.Action = viewModel.ActionDescription;
            existingActionItem.SilentProcedure = viewModel.SilenceProcedure;

            EditActionItem(viewModel, returnable, existingActionItem);
            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Removes an Actionee from the Action Item Nations Table.
        /// </summary>
        /// <param name="viewModel">Containing the MeetingId and the Id of the element to delete.</param>
        /// <returns>Whether this action was successful or not.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
        public JsonResult DeleteActionee(ActionItemViewModel viewModel)
        {
            var returnable = new SaveResultViewModel();
            try
            {
                GetRepository<ActionItemActionee>().Delete(viewModel.Id);
                returnable.Success = true;
            }

            // If the Actionee was added but then removed without saving then the delete will throw
            // a not found exception. This is expected behavior, send Success = true to allow the JS
            // to remove the Actionee from the list anyway as they don't yet exist.
            catch (EntityNotFoundException)
            {
            }
            catch (EntityException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }

            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        private void EditActionItem(
            ActionItemViewModel viewModel,
            SaveResultViewModel returnable,
            AgendaActionItem meetingActionItem)
        {
            viewModel.Deadline = viewModel.Deadline;
            meetingActionItem.Deadline = meetingActionItem.Deadline.AddDays(1).AddSeconds(-1);
            try
            {
                GetRepository<AgendaActionItem>().Save(meetingActionItem);
                if (viewModel.Nations != null)
                {
                    foreach (var nation in viewModel.Nations)
                    {
                        var nationItem =
                            GetRepository<ActionItemActionee>().Get(air => air.Id == nation.Id).FirstOrDefault();
                        if (nationItem == null)
                        {
                            var actionee = GetRepository<DocumentOwner>().Get(nation.Id);
                            var inclusionType = ActioneeInclusionType.SelfExempt;
                            if (nation.IsIncluded)
                            {
                                inclusionType = ActioneeInclusionType.ExplictlyIncluded;
                            }

                            nationItem = new ActionItemActionee(meetingActionItem, actionee, inclusionType);
                        }

                        if (nation.IsIncluded)
                        {
                            nationItem.InclusionType = ActioneeInclusionType.ExplictlyIncluded;
                        }
                        else
                        {
                            nationItem.InclusionType = ActioneeInclusionType.SelfExempt;
                        }

                        GetRepository<ActionItemActionee>().Save(nationItem);
                    }
                }

                returnable.Success = true;
            }
            catch (DbUpdateException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }
        }

        /// <summary>
        /// Delete a Meeting Action Item
        /// </summary>
        /// <param name="viewModel">View model containing the Meeting Action Item Id to delete</param>
        /// <returns>Json data describing the success of the operation</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", GroupIdSource.BaseActionItemId)]
        public JsonResult DeleteMeetingActionItem(ActionItemViewModel viewModel)
        {
            var result = new SaveResultViewModel();
            try
            {
                GetRepository<AgendaActionItem>().Delete(viewModel.Id);
                result.Success = true;
            }
            catch (DbUpdateException ex)
            {
                result.ExceptionMessage = ex.Message;
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns a requested Action Item.
        /// </summary>
        /// <param name="id">The Id of the Action Item to be returned.</param>
        /// <returns>Json formated Meeting Action Item with the nations attached too.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", GroupIdSource.BaseActionItemId)]
        public JsonResult GetActionItemForEditing(int id)
        {
            var returnable = new ActionItemViewModel();
            try
            {
                var meetingActionItem = GetAgendaActionItem(id);
                var nations = GetNationsForMeetingActionItem(meetingActionItem);
                var nationsViewModel = ConvertNationsToViewModel(nations);
                PopulateActionItemViewModel(returnable, meetingActionItem, nationsViewModel);
            }
            catch (EntityNotFoundException)
            {
                returnable.Success = false;
            }

            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        private static void PopulateActionItemViewModel(
            ActionItemViewModel returnable,
            AgendaActionItem meetingActionItem,
            List<ActioneeInclusionViewModel> nationsViewModel)
        {
            returnable.Id = meetingActionItem.Id;
            returnable.ActionDescription = meetingActionItem.Action;
            returnable.ActionItemId = meetingActionItem.Id;
            returnable.ActionItemNumber = meetingActionItem.Number;
            returnable.Deadline = meetingActionItem.Deadline.ToString();
            returnable.SilenceProcedure = meetingActionItem.SilentProcedure;
            returnable.Nations = nationsViewModel;
            returnable.Success = true;
            returnable.Deadline = Convert.ToDateTime(returnable.Deadline).ToShortDateString();
            returnable.OpenClosed = meetingActionItem.Status == ActionItemStatus.Open;
        }

        private static List<ActioneeInclusionViewModel> ConvertNationsToViewModel(IEnumerable<ActionItemActionee> nations)
        {
            var nationsViewModel = new List<ActioneeInclusionViewModel>();
            foreach (var nation in nations)
            {
                nationsViewModel.Add(new ActioneeInclusionViewModel(nation.Actionee)
                {
                    IsIncluded = nation.InclusionType == ActioneeInclusionType.ExplictlyIncluded
                });
            }

            return nationsViewModel;
        }

        private IEnumerable<ActionItemActionee> GetNationsForMeetingActionItem(AgendaActionItem meetingActionItem)
        {
            var nations = GetRepository<ActionItemActionee>().Get(n => n.ActionItem.Id == meetingActionItem.Id);
            return nations;
        }

        private AgendaActionItem GetAgendaActionItem(int id)
        {
            var meetingActionItem = GetRepository<AgendaActionItem>().Get(mai => mai.Id == id).FirstOrDefault();
            return meetingActionItem;
        }

        /// <summary>
        /// Orders the list from the view based on the Action Item Number.
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static List<ActionItemViewModel> OrderMeetingActions(List<ActionItemViewModel> response)
        {
            return response.OrderBy(r => r.ActionItemNumber).ToList();
        }

        [RequireInGroupWithPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
        public JsonResult GetAgendaActions(ActionItemViewModel viewModel)
        {
            var response = FindMeetingActionsForAgenda(viewModel);
            response = OrderMeetingActions(response);
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        private List<ActionItemViewModel> FindMeetingActionsForAgenda(ActionItemViewModel viewModel)
        {
            var meetingActionItems = GetAgendaActionItems(viewModel.MeetingId, viewModel.AgendaItemId);
            var meetingActionItemNations = GetMeetingActionItemsNations(viewModel.MeetingId);
            var response = FormulateActionItemViewModel(meetingActionItems, meetingActionItemNations);
            return response;
        }

        /// <summary>
        /// Creates an Action Item View Model with Nations.
        /// </summary>
        /// <param name="meetingActionItems"></param>
        /// <param name="meetingActionItemNations"></param>
        /// <returns></returns>
        private static List<ActionItemViewModel> FormulateActionItemViewModel(
            IEnumerable<AgendaActionItem> meetingActionItems,
            IEnumerable<ActionItemActionee> meetingActionItemNations)
        {
            var response = new List<ActionItemViewModel>();
            foreach (var meetingActionItem in meetingActionItems)
            {
                var nations = GetNationsBasedOnMeetingActionItemId(meetingActionItemNations, meetingActionItem);
                var nationsViewModel = CreateNationsViewModel(nations);
                var actionItemViewModel = CreateActionItemViewModel(meetingActionItem, nationsViewModel);
                response.Add(actionItemViewModel);
            }

            return response;
        }

        /// <summary>
        /// Creates an Action Item View Model without Nations. Used in <see cref="FormulateActionItemViewModel"/>.
        /// </summary>
        /// <param name="meetingActionItem"></param>
        /// <param name="nationsViewModel"></param>
        /// <returns></returns>
        private static ActionItemViewModel CreateActionItemViewModel(
            AgendaActionItem meetingActionItem,
            List<ActioneeInclusionViewModel> nationsViewModel)
        {
            var actionItemViewModel = new ActionItemViewModel
            {
                Id = meetingActionItem.Id,
                ActionItemId = meetingActionItem.Id,
                MeetingId = meetingActionItem.Meeting.Id,
                ActionItemNumber = meetingActionItem.Number,
                ActionDescription = meetingActionItem.Action,
                Deadline = Convert.ToDateTime(meetingActionItem.Deadline).ToShortDateString(),
                Nations = nationsViewModel,
                SilenceProcedure = meetingActionItem.SilentProcedure,
                MeetingNumber = meetingActionItem.Meeting.Number,
                Status = meetingActionItem.Status.ToString()
            };
            return actionItemViewModel;
        }

        /// <summary>
        /// Returns all the nations for a given Meeting Action Item Id.
        /// </summary>
        /// <param name="meetingActionItemNations"></param>
        /// <param name="meetingActionItem"></param>
        /// <returns></returns>
        private static IEnumerable<ActionItemActionee> GetNationsBasedOnMeetingActionItemId(
            IEnumerable<ActionItemActionee> meetingActionItemNations,
            AgendaActionItem meetingActionItem)
        {
            var nations = meetingActionItemNations
                .Where(main => main.ActionItem.Id == meetingActionItem.Id);
            return nations;
        }

        /// <summary>
        /// Converts Action Item Nations domain model into a document owner view model.
        /// </summary>
        /// <param name="nations"></param>
        /// <returns></returns>
        private static List<ActioneeInclusionViewModel> CreateNationsViewModel(IEnumerable<ActionItemActionee> nations)
        {
            var nationsViewModel = new List<ActioneeInclusionViewModel>();
            foreach (var nation in nations)
            {
                var nationViewModel = new ActioneeInclusionViewModel(nation.Actionee)
                {
                    IsIncluded = nation.InclusionType == ActioneeInclusionType.ExplictlyIncluded
                };
                nationsViewModel.Add(nationViewModel);
            }

            return nationsViewModel;
        }

        /// <summary>
        /// Get all the Nations for a Meeting.
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        private IEnumerable<ActionItemActionee> GetMeetingActionItemsNations(int meetingId)
        {
            var meetingActionItemNations = GetRepository<ActionItemActionee>()
                .Get(ai => ai.ActionItem.Meeting.Id == meetingId);
            return meetingActionItemNations;
        }

        private IEnumerable<AgendaActionItem> GetAgendaActionItems(int? meetingId, int? agendaItemId)
        {
            var meetingActionItems = GetRepository<AgendaActionItem>()
                .Get(mai => mai.Meeting.Id == meetingId);
            if (agendaItemId != 0)
            {
                meetingActionItems = meetingActionItems.Where(m => m.AgendaItemId == agendaItemId);
            }

            return meetingActionItems;
        }
    }
}
