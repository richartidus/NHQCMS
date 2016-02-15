using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    public class ActionItemController : CmsController
    {
        /// <summary>
        /// Constructor with simple repository pattern.
        /// </summary>
        public ActionItemController(
            ILogger logger, 
            UnitOfWork unitOfWork, 
            IMembershipService membershipService, 
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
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

        private void SetActionItemCarryOver(int Id, bool Value)
        {
            var meetingActionItem = GetRepository<MeetingActionItem>().Get(ai => ai.Id == Id).FirstOrDefault();
            meetingActionItem.CarryOver = Value;
            GetRepository<MeetingActionItem>().Save(meetingActionItem);
        }

        /// <summary>
        /// Saves a new Meeting Action Item with a new Action Item, or carries forward a 
        /// previous meetings Action Item with either the same Meeting Action Item or 
        /// new/updated Meeting Action Item.
        /// <see cref="MeetingActionItem"/> and <see cref="ActionItem"/> in the database.
        /// </summary>
        /// <param name="viewModel">
        /// If the action item number is null, the <see cref="MeetingActionItem"/> is new,
        /// the <see cref="NextMeetingActionItemNumber"/> will be automatically incremented
        /// based on the previous Meeting Action Item data.
        /// If the action item number is NOT null, then the actionItem is fetched from the 
        /// Database as the Meeting Action Item should belong to the existing Action Item.
        /// </param>
        /// <returns>A <see cref="SaveResultViewModel"/> that reflects the progress of the action in JSON format.</returns>
        [RequireGroupPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
        public JsonResult SaveActionItem(ActionItemViewModel viewModel)
        {
            var returnable = new SaveResultViewModel();
            if (viewModel.Edited)
            {
                var meetingActionItem =
                    GetRepository<MeetingActionItem>().Get(mai => mai.Id == viewModel.Id).FirstOrDefault();

                meetingActionItem.Deadline = Convert.ToDateTime(viewModel.Deadline);
                meetingActionItem.Description = viewModel.ActionDescription;
                meetingActionItem.MeetingId = viewModel.MeetingId;
                meetingActionItem.SilenceProcedure = viewModel.SilenceProcedure;
                meetingActionItem.All = viewModel.All;
                meetingActionItem.OpenClosed = viewModel.OpenClosed;
                SetActionItemCarryOver(viewModel.Id, viewModel.OpenClosed);
                EditActionItemRecordOfMeeting(viewModel, returnable, meetingActionItem);
            }
            else
            {
                CreateNewActionItem(viewModel, returnable);
            }

            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Changes a Meeting Action Item's Status.
        /// </summary>
        /// <param name="id">The Id of the Meeting Action Item.</param>
        /// <returns>Whether or not the update was successful</returns>
        [RequireGroupPermission(Permission.MeetingsManage, "id", GroupIdSource.ReportActionId)]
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

        /// <summary>
        /// Changes a Meeting Action Item's Status.
        /// </summary>
        /// <param name="id">The Id of the Meeting Action Item.</param>
        /// <returns>Whether or not the update was successful</returns>
        [RequireGroupPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingActionItemId)]
        public JsonResult UpdateActionItemStatus(int id, string status)
        {
            var response = new SaveResultViewModel();
            try
            {
                var meetingActionItem = GetRepository<MeetingActionItem>().Get(mai => mai.Id == id).FirstOrDefault();
                meetingActionItem.Status = status;
                GetRepository<MeetingActionItem>().Save(meetingActionItem);
                response.Success = true;

                if (meetingActionItem.ReportAgendaItem != null)
                {
                    var isRecordOfMeeting =
                        GetRepository<Report>()
                            .Get(
                                r =>
                                    r.Meeting.Id ==
                                    meetingActionItem.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id)
                            .Any();

                    if (isRecordOfMeeting)
                    {
                        CheckIfRecordOfMeetingParentItemsNeedUpdating(meetingActionItem);
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                response.ExceptionMessage = ex.Message;
            }

            return Json(response, JsonRequestBehavior.AllowGet);
        }

        private void CheckIfRecordOfMeetingParentItemsNeedUpdating(MeetingActionItem meetingActionItem)
        {
            var openMeetingActionItems = GetRepository<MeetingActionItem>().Get().Where(
                mai => mai.Status != "Discussed"
                       && mai.ReportAgendaItem.Id == meetingActionItem.ReportAgendaItem.Id);
            var openActions = GetRepository<ReportAction>().Get().Where(
                ra => ra.Status != "Discussed"
                      && ra.ReportAgendaItem.Id == meetingActionItem.ReportAgendaItem.Id);

            if (openMeetingActionItems.Count() == 0 && openActions.Count() == 0)
            {
                var reportAgendaItem = meetingActionItem.ReportAgendaItem;
                reportAgendaItem.IsDeleted = true;
                GetRepository<ReportAgendaItem>().Save(reportAgendaItem);

                var reportAgendaItems =
                    GetRepository<ReportAgendaItem>()
                        .Get(rai => rai.Report_Section_Header.Id == reportAgendaItem.Report_Section_Header.Id);
                var allAgendaItemsClosed = !reportAgendaItems.Any(rai => rai.IsDeleted == false);

                if (allAgendaItemsClosed)
                {
                    var sectionHeader = reportAgendaItems.FirstOrDefault().Report_Section_Header;
                    sectionHeader.IsDeleted = true;
                    GetRepository<ReportSectionHeader>().Save(sectionHeader);
                }
            }
            else
            {
                meetingActionItem.ReportAgendaItem.IsDeleted = false;
                meetingActionItem.ReportAgendaItem.Report_Section_Header.IsDeleted = false;
                GetRepository<MeetingActionItem>().Save(meetingActionItem);
            }
        }

        [RequireGroupPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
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
        [RequireGroupPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
        public JsonResult DeleteActionee(ActionItemViewModel viewModel)
        {
            var returnable = new SaveResultViewModel();
            try
            {
                GetRepository<ActionItemNations>().Delete(viewModel.Id);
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

        private void CreateNewActionItem(ActionItemViewModel viewModel, SaveResultViewModel returnable)
        {
            var actionItem = new ActionItem();
            try
            {
                actionItem = CreateActionItem(viewModel);
                var meetingActionItem = CreateNewMeetingActionItem(viewModel, actionItem);
                CreateActionItemNations(viewModel, meetingActionItem);
                returnable.Success = true;
            }
            catch (DataException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }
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
                            GetRepository<ActionItemNations>().Get(air => air.Id == nation.Id).FirstOrDefault();
                        if (nationItem == null)
                        {
                            nationItem = new ActionItemNations()
                            {
                                NationId = nation.Id, 
                                IsIncluded = nation.IsIncluded, 
                                MeetingActionItemId = meetingActionItem.Id
                            };
                        }

                        nationItem.IsIncluded = nation.IsIncluded;
                        GetRepository<ActionItemNations>().Save(nationItem);
                    }
                }

                returnable.Success = true;
            }
            catch (DbUpdateException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }
        }

        private void EditActionItemRecordOfMeeting(
            ActionItemViewModel viewModel, 
            SaveResultViewModel returnable, 
            MeetingActionItem meetingActionItem)
        {
            meetingActionItem.Deadline = meetingActionItem.Deadline.AddDays(1).AddSeconds(-1);
            try
            {
                GetRepository<MeetingActionItem>().Save(meetingActionItem);
                if (viewModel.Nations != null)
                {
                    foreach (var nation in viewModel.Nations)
                    {
                        var nationItem =
                            GetRepository<ActionItemNations>()
                                .Get(air => air.Id == nation.Id && air.MeetingActionItemId == meetingActionItem.Id)
                                .FirstOrDefault();
                        if (nationItem == null)
                        {
                            nationItem = new ActionItemNations()
                            {
                                NationId = nation.Id, 
                                IsIncluded = nation.IsIncluded, 
                                MeetingActionItemId = meetingActionItem.Id
                            };
                        }

                        nationItem.IsIncluded = nation.IsIncluded;
                        GetRepository<ActionItemNations>().Save(nationItem);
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
        [RequireGroupPermission(Permission.MeetingsManage, "Id", GroupIdSource.MeetingActionItemId)]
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

        [RequireGroupPermission(Permission.MeetingsManage, "Id", GroupIdSource.ActionItemId)]
        public JsonResult DeleteActionItem(ActionItemViewModel viewModel)
        {
            var returnable = new SaveResultViewModel();
            try
            {
                GetRepository<ActionItem>().Delete(viewModel.ActionItemId);
                returnable.Success = true;
            }
            catch (DbUpdateException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }

            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns a requested Action Item.
        /// </summary>
        /// <param name="id">The Id of the Action Item to be returned.</param>
        /// <returns>Json formated Meeting Action Item with the nations attached too.</returns>
        [RequireGroupPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingActionItemId)]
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
            returnable.ActionItemNumber = meetingActionItem.ActionItem.ActionItemNumber;
            returnable.Deadline = meetingActionItem.Deadline.ToString();
            returnable.SilenceProcedure = meetingActionItem.SilenceProcedure;
            returnable.Nations = nationsViewModel;
            returnable.Success = true;
            returnable.Deadline = Convert.ToDateTime(returnable.Deadline).ToShortDateString();
            returnable.All = meetingActionItem.All;
            returnable.OpenClosed = meetingActionItem.OpenClosed;
        }

        private static List<DocumentOwnerViewModel> ConvertNationsToViewModel(IEnumerable<ActionItemNations> nations)
        {
            var nationsViewModel = new List<DocumentOwnerViewModel>();
            foreach (var nation in nations)
            {
                nationsViewModel.Add(
                    new DocumentOwnerViewModel
                    {
                        Abbreviation = nation.DocumentOwner.Abbreviation, 
                        Id = nation.Id, 
                        IsIncluded = nation.IsIncluded
                    }
                    );
            }

            return nationsViewModel;
        }

        private IEnumerable<ActionItemNations> GetNationsForMeetingActionItem(MeetingActionItem meetingActionItem)
        {
            var nations = GetRepository<ActionItemNations>().Get(n => n.MeetingActionItemId == meetingActionItem.Id);
            return nations;
        }

        private MeetingActionItem GetMeetingActionItem(int id)
        {
            var meetingActionItem = GetRepository<MeetingActionItem>().Get(mai => mai.Id == id).FirstOrDefault();
            return meetingActionItem;
        }

        /// <summary>
        /// Responsible for returning an Action Item for a Meeting Action Item.
        /// Either returns a new instance of an Action Item, or fetches an existing
        /// one from the Database. It will only fetch an Action Item from the DB if
        /// the View-Model contains an Action Item Number from a previous meeting's Action.
        /// </summary>
        /// <param name="viewModel">Data from the view.</param>
        /// <returns>An Action Item for the Meeting Action Item.</returns>
        private ActionItem CreateActionItem(ActionItemViewModel viewModel)
        {
            var actionItem = new ActionItem();
            actionItem.MeetingId = viewModel.MeetingId;
            if (viewModel.ActionItemNumber == null)
            {
                CreateNewActionItemAndSave(viewModel, actionItem);
            }
            else
            {
                actionItem = GetActionItemFromDatabase(viewModel, actionItem);
            }

            return actionItem;
        }

        /// <summary>
        /// Used to create a new Action Item.
        /// Automatically figures out the Action Item Number from existing Action Item / Meeting.
        /// </summary>
        /// <param name="viewModel">Takes the Meeting Id</param>
        /// <param name="actionItem">Takes the empty action item.</param>
        private void CreateNewActionItemAndSave(ActionItemViewModel viewModel, ActionItem actionItem)
        {
            var listOfActionItemsForMeeting = GetRepository<ActionItem>()
                .Get(air => air.MeetingId == viewModel.MeetingId);
            int NextActionItemNumber = 1;
            if (listOfActionItemsForMeeting.Count() > uint.MinValue)
            {
                NextActionItemNumber = listOfActionItemsForMeeting
                    .Select(air => air.ActionItemNumber)
                    .Max() + 1;
            }

            actionItem.ActionItemNumber = NextActionItemNumber;
            GetRepository<ActionItem>().Save(actionItem);
        }

        /// <summary>
        /// Responsible for returning a new Meeting Action Item.
        /// Returns the Meeting Action Item with the Action Item attached to it.
        /// </summary>
        /// <param name="viewModel">Takes the Deadline, Description and Silence Procedure data from the view.</param>
        /// <param name="actionItem">Takes the Id of the Action Item.</param>
        /// <returns>The Meeting Action Item (which is now stored in the database).</returns>
        private MeetingActionItem CreateNewMeetingActionItem(ActionItemViewModel viewModel, ActionItem actionItem)
        {
            var group = GetRepository<Meeting>().Get(viewModel.MeetingId).Group;

            if (!GetCurrentUser().GetActiveGroups().Contains(group))
            {
                throw new DbUpdateException(string.Format("You are not part of the {0} group", group.Name));
            }

            var meetingActionItem = new MeetingActionItem
            {
                ActionItemId = actionItem.Id, 
                Deadline = Convert.ToDateTime(viewModel.Deadline), 
                Description = viewModel.ActionDescription, 
                SilenceProcedure = viewModel.SilenceProcedure, 
                MeetingId = viewModel.MeetingId, 
                All = viewModel.All, 
                ReportAgendaItemId = viewModel.AgendaItemId, 
                CarryOver = true, 
                Status = "NotDiscussed", 
                OpenClosed = viewModel.OpenClosed, 
                IntroducedAtMeeting = GetRepository<Meeting>().GetCurrentMeeting(group)
            };
            meetingActionItem.Deadline = meetingActionItem.Deadline.AddDays(1).AddSeconds(-1);
            GetRepository<MeetingActionItem>().Save(meetingActionItem);
            return meetingActionItem;
        }

        /// <summary>
        /// Links up the nations that are associated with the particular Meeting Action Item. 
        /// </summary>
        /// <param name="viewModel">Contains the list of all the nations and whether they are included or not.</param>
        /// <param name="meetingActionItem">Takes the Id of this.</param>
        private void CreateActionItemNations(ActionItemViewModel viewModel, MeetingActionItem meetingActionItem)
        {
            if (viewModel.Nations != null)
            {
                foreach (var nation in viewModel.Nations)
                {
                    var actionItemNation = new ActionItemNations
                    {
                        IsIncluded = nation.IsIncluded, 
                        NationId = nation.Id, 
                        MeetingActionItemId = meetingActionItem.Id, 
                    };
                    GetRepository<ActionItemNations>().Save(actionItemNation);
                }
            }
        }

        /// <summary>
        /// Fetches an existing Action Item from the Database.
        /// </summary>
        /// <param name="viewModel"></param>
        /// <param name="actionItem"></param>
        /// <returns></returns>
        private ActionItem GetActionItemFromDatabase(ActionItemViewModel viewModel, ActionItem actionItem)
        {
            actionItem = GetRepository<ActionItem>()
                .Get(
                    ai => ai.MeetingId == viewModel.MeetingId - 1
                          && ai.ActionItemNumber == viewModel.ActionItemNumber)
                .SingleOrDefault();
            return actionItem;
        }

        /// <summary>
        /// Returns Meeting Actions for a given previous meeting, formatted as JSON.
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [RequireGroupPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
        public JsonResult GetPreviousMeetingActions(ActionItemViewModel viewModel)
        {
            viewModel.MeetingId = viewModel.MeetingId - 1;
            var response = FindMeetingActionsForMeeting(viewModel);
            response = OrderMeetingActions(response);
            return Json(response, JsonRequestBehavior.AllowGet);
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

        /// <summary>
        /// Get Meeting Actions for a Meeting Id formatted as JSON.
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [RequireGroupPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
        public JsonResult GetMeetingActions(ActionItemViewModel viewModel)
        {
            var response = FindMeetingActionsForMeeting(viewModel);
            response = OrderMeetingActions(response);
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        [RequireGroupPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
        public JsonResult GetAgendaActions(ActionItemViewModel viewModel)
        {
            var response = FindMeetingActionsForAgenda(viewModel);
            response = OrderMeetingActions(response);
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Finds all the Meeting Action Items for a given Meeting Id.
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        private List<ActionItemViewModel> FindMeetingActionsForMeeting(ActionItemViewModel viewModel)
        {
            var meetingActionItems = GetMeetingActionItems(viewModel.MeetingId, viewModel.AgendaItemId);
            var meetingActionItemNations = GetMeetingActionItemsNations(viewModel.MeetingId);
            var response = FormulateActionItemViewModel(meetingActionItems, meetingActionItemNations);
            return response;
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
            IEnumerable<ActionItemNations> meetingActionItemNations)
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
                MeetingId = meetingActionItem.ActionItem.MeetingId, 
                ActionItemNumber = meetingActionItem.ActionItem.ActionItemNumber, 
                ActionDescription = meetingActionItem.Description, 
                Deadline = Convert.ToDateTime(meetingActionItem.Deadline).ToShortDateString(), 
                Nations = nationsViewModel, 
                SilenceProcedure = meetingActionItem.SilenceProcedure, 
                MeetingNumber = meetingActionItem.ActionItem.Meeting.Number, 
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
        private static IEnumerable<ActionItemNations> GetNationsBasedOnMeetingActionItemId(
            IEnumerable<ActionItemNations> meetingActionItemNations, 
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
        private static List<DocumentOwnerViewModel> CreateNationsViewModel(IEnumerable<ActionItemNations> nations)
        {
            var nationsViewModel = new List<DocumentOwnerViewModel>();
            foreach (var nation in nations)
            {
                var nationViewModel = new DocumentOwnerViewModel
                {
                    Id = nation.NationId, 
                    IsIncluded = nation.IsIncluded, 
                    Abbreviation = nation.DocumentOwner.Abbreviation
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
        private IEnumerable<ActionItemNations> GetMeetingActionItemsNations(int meetingId)
        {
            var meetingActionItemNations = GetRepository<ActionItemNations>()
                .Get(ai => ai.MeetingActionItem.MeetingId == meetingId);
            return meetingActionItemNations;
        }

        /// <summary>
        /// Get all the Action Items for a meeting.
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        private IEnumerable<MeetingActionItem> GetMeetingActionItems(int? meetingId, int? agendaItemId)
        {
            var meetingActionItems = GetRepository<MeetingActionItem>()
                .Get(mai => mai.MeetingId == meetingId);
            if (agendaItemId != 0)
            {
                meetingActionItems = meetingActionItems.Where(m => m.ReportAgendaItemId == agendaItemId);
            }

            return meetingActionItems;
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
