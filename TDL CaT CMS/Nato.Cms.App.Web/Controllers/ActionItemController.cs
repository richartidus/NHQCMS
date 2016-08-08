using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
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
            var returnable = new List<DocumentOwnerViewModel>();
            var documentOwners = GetRepository<DocumentOwner>().Get();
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
            var existingActionItem = GetRepository<MeetingActionItem>().Get(viewModel.ActionItemId);
            existingActionItem.Deadline = Convert.ToDateTime(viewModel.Deadline);
            existingActionItem.Description = viewModel.ActionDescription;
            existingActionItem.SilenceProcedure = viewModel.SilenceProcedure;
            existingActionItem.All = viewModel.All;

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
                GetRepository<ActionItemActionees>().Delete(viewModel.Id);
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
            MeetingActionItem meetingActionItem)
        {
            viewModel.Deadline = viewModel.Deadline;
            meetingActionItem.Deadline = meetingActionItem.Deadline.AddDays(1).AddSeconds(-1);
            try
            {
                GetRepository<MeetingActionItem>().Save(meetingActionItem);
                if (viewModel.Nations != null)
                {
                    foreach (var nation in viewModel.Nations)
                    {
                        var nationItem =
                            GetRepository<ActionItemActionees>().Get(air => air.Id == nation.Id).FirstOrDefault();
                        if (nationItem == null)
                        {
                            nationItem = new ActionItemActionees()
                            {
                                NationId = nation.Id,
                                IsIncluded = nation.IsIncluded,
                                MeetingActionItemId = meetingActionItem.Id
                            };
                        }

                        nationItem.IsIncluded = nation.IsIncluded;
                        GetRepository<ActionItemActionees>().Save(nationItem);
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", GroupIdSource.MeetingActionItemId)]
        public JsonResult DeleteMeetingActionItem(ActionItemViewModel viewModel)
        {
            var result = new SaveResultViewModel();
            try
            {
                GetRepository<MeetingActionItem>().Delete(viewModel.Id);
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingActionItemId)]
        public JsonResult GetActionItemForEditing(int id)
        {
            var returnable = new ActionItemViewModel();
            try
            {
                var meetingActionItem = GetMeetingActionItem(id);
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
            MeetingActionItem meetingActionItem,
            List<DocumentOwnerViewModel> nationsViewModel)
        {
            returnable.Id = meetingActionItem.Id;
            returnable.ActionDescription = meetingActionItem.Description;
            returnable.ActionItemId = meetingActionItem.ActionItemId;
            returnable.ActionItemNumber = (int?)meetingActionItem.ActionItem.Number;
            returnable.Deadline = meetingActionItem.Deadline.ToString();
            returnable.SilenceProcedure = meetingActionItem.SilenceProcedure;
            returnable.Nations = nationsViewModel;
            returnable.Success = true;
            returnable.Deadline = Convert.ToDateTime(returnable.Deadline).ToShortDateString();
            returnable.All = meetingActionItem.All;
            returnable.OpenClosed = meetingActionItem.OpenClosed;
        }

        private static List<DocumentOwnerViewModel> ConvertNationsToViewModel(IEnumerable<ActionItemActionees> nations)
        {
            var nationsViewModel = new List<DocumentOwnerViewModel>();
            foreach (var nation in nations)
            {
                nationsViewModel.Add(
                    new DocumentOwnerViewModel
                    {
                        Abbreviation = nation.Actionee.Abbreviation,
                        Id = nation.Id,
                        IsIncluded = nation.IsIncluded
                    });
            }

            return nationsViewModel;
        }

        private IEnumerable<ActionItemActionees> GetNationsForMeetingActionItem(MeetingActionItem meetingActionItem)
        {
            var nations = GetRepository<ActionItemActionees>().Get(n => n.MeetingActionItemId == meetingActionItem.Id);
            return nations;
        }

        private MeetingActionItem GetMeetingActionItem(int id)
        {
            var meetingActionItem = GetRepository<MeetingActionItem>().Get(mai => mai.Id == id).FirstOrDefault();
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
            IEnumerable<MeetingActionItem> meetingActionItems,
            IEnumerable<ActionItemActionees> meetingActionItemNations)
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
            MeetingActionItem meetingActionItem,
            List<DocumentOwnerViewModel> nationsViewModel)
        {
            var actionItemViewModel = new ActionItemViewModel
            {
                Id = meetingActionItem.Id,
                ActionItemId = meetingActionItem.ActionItemId,
                MeetingId = meetingActionItem.ActionItem.Report.Meeting.Id,
                ActionItemNumber = (int?)meetingActionItem.ActionItem.Number,
                ActionDescription = meetingActionItem.Description,
                Deadline = Convert.ToDateTime(meetingActionItem.Deadline).ToShortDateString(),
                Nations = nationsViewModel,
                SilenceProcedure = meetingActionItem.SilenceProcedure,
                MeetingNumber = meetingActionItem.ActionItem.Report.Meeting.Number,
                All = meetingActionItem.All,
                Status = meetingActionItem.Status,
                OpenClosed = meetingActionItem.OpenClosed,
                Checked = meetingActionItem.CarryOver ? "checked" : string.Empty
            };
            return actionItemViewModel;
        }

        /// <summary>
        /// Returns all the nations for a given Meeting Action Item Id.
        /// </summary>
        /// <param name="meetingActionItemNations"></param>
        /// <param name="meetingActionItem"></param>
        /// <returns></returns>
        private static IEnumerable<ActionItemActionees> GetNationsBasedOnMeetingActionItemId(
            IEnumerable<ActionItemActionees> meetingActionItemNations,
            MeetingActionItem meetingActionItem)
        {
            var nations = meetingActionItemNations
                .Where(main => main.MeetingActionItemId == meetingActionItem.Id);
            return nations;
        }

        /// <summary>
        /// Converts Action Item Nations domain model into a document owner view model.
        /// </summary>
        /// <param name="nations"></param>
        /// <returns></returns>
        private static List<DocumentOwnerViewModel> CreateNationsViewModel(IEnumerable<ActionItemActionees> nations)
        {
            var nationsViewModel = new List<DocumentOwnerViewModel>();
            foreach (var nation in nations)
            {
                var nationViewModel = new DocumentOwnerViewModel
                {
                    Id = nation.NationId,
                    IsIncluded = nation.IsIncluded,
                    Abbreviation = nation.Actionee.Abbreviation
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
        private IEnumerable<ActionItemActionees> GetMeetingActionItemsNations(int meetingId)
        {
            var meetingActionItemNations = GetRepository<ActionItemActionees>()
                .Get(ai => ai.MeetingActionItem.MeetingId == meetingId);
            return meetingActionItemNations;
        }

        private IEnumerable<MeetingActionItem> GetAgendaActionItems(int? meetingId, int? agendaItemId)
        {
            var meetingActionItems = GetRepository<MeetingActionItem>()
                .Get(mai => mai.MeetingId == meetingId);
            if (agendaItemId != 0)
            {
                meetingActionItems = meetingActionItems.Where(m => m.AgendaItemId == agendaItemId);
            }

            return meetingActionItems;
        }
    }
}
