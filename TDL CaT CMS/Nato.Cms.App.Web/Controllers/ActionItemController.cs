using System;
using System.Collections.Generic;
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
            return FormulateActionItemViewModel(meetingActionItems);
        }

        /// <summary>
        /// Creates an Action Item View Model with Nations.
        /// </summary>
        /// <param name="meetingActionItems"></param>
        /// <returns></returns>
        private List<ActionItemViewModel> FormulateActionItemViewModel(
            IEnumerable<AgendaActionItem> meetingActionItems)
        {
            var response = new List<ActionItemViewModel>();
            foreach (var meetingActionItem in meetingActionItems)
            {
                var actionItemViewModel = CreateActionItemViewModel(meetingActionItem);
                response.Add(actionItemViewModel);
            }

            return response;
        }

        /// <summary>
        /// Creates an Action Item View Model without Nations. Used in <see cref="FormulateActionItemViewModel"/>.
        /// </summary>
        /// <param name="meetingActionItem"></param>
        /// <returns></returns>
        private ActionItemViewModel CreateActionItemViewModel(
            AgendaActionItem meetingActionItem)
        {
            var actionItemViewModel = new ActionItemViewModel
            {
                Id = meetingActionItem.Id,
                ActionItemId = meetingActionItem.Id,
                MeetingId = meetingActionItem.Meeting.Id,
                ActionItemNumber = meetingActionItem.Number,
                ActionDescription = meetingActionItem.Action,
                Deadline = Convert.ToDateTime(meetingActionItem.Deadline).ToShortDateString(),
                Nations = CreateNationsViewModel(meetingActionItem),
                SilenceProcedure = meetingActionItem.SilentProcedure,
                FormattedNumber = meetingActionItem.FormattedNumber
            };
            return actionItemViewModel;
        }

        /// <summary>
        /// Converts Action Item Nations domain model into a document owner view model.
        /// </summary>
        /// <param name="agendaActionItem"></param>
        /// <returns></returns>
        private List<ActioneeInclusionViewModel> CreateNationsViewModel(AgendaActionItem agendaActionItem)
        {
            var actioneeInclusionViewModels = new List<ActioneeInclusionViewModel>();

            if (agendaActionItem.IncludeAllActionees)
            {
                actioneeInclusionViewModels.AddRange(GetAllActioneesForActionItem(agendaActionItem).Select(
                    actionee => new ActioneeInclusionViewModel(actionee, true)));
            }
            else
            {
                actioneeInclusionViewModels.AddRange(agendaActionItem.ExplicitlyIncludedActionees.Select(
                    explicitlyIncludedActionee => new ActioneeInclusionViewModel(explicitlyIncludedActionee, true)));
            }

            actioneeInclusionViewModels.AddRange(agendaActionItem.SelfExemptedActionees.Select(
                    selfExemptActionee => new ActioneeInclusionViewModel(selfExemptActionee, false)));

            return actioneeInclusionViewModels;
        }

        private IEnumerable<AgendaActionItem> GetAgendaActionItems(int? meetingId, int? agendaItemId)
        {
            var meetingActionItems = GetRepository<AgendaActionItem>()
                .Get()
                .Where(mai => mai.Meeting.Id == meetingId);
            if (agendaItemId != 0)
            {
                meetingActionItems = meetingActionItems.Where(m => m.AgendaItem.Id == agendaItemId);
            }

            return meetingActionItems;
        }

        /// <summary>
        /// Gets a list of all possible actionees for an action item.
        /// </summary>
        /// <param name="actionItem">Item to get possible actionees for.</param>
        /// <returns>All actionees.</returns>
        private IEnumerable<DocumentOwner> GetAllActioneesForActionItem(BaseActionItem actionItem)
        {
            var allActionees = new List<DocumentOwner>();

            allActionees.AddRange(UnitOfWork.GetRepository<NatoBody>().Get());
            allActionees.Add(actionItem.Meeting.Group.SupportStaff);
            allActionees.AddRange(actionItem.Meeting.Releasability.AllNations);

            return allActionees;
        }
    }
}
