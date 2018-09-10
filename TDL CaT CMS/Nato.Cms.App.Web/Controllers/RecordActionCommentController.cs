using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.CommentModal;
using Nato.Cms.App.Web.Models.RecordActionComments;
using Nato.Cms.App.Web.Models.RecordActionComments.ManageModal;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling <see cref="RecordActionComment"/>s.
    /// </summary>
    public class RecordActionCommentController : CmsController
    {
        /// <summary>
        /// Service to use when working with <see cref="RecordAction"/> entities.
        /// </summary>
        private readonly RecordActionService _recordActionService;

        /// <summary>
        /// Service to use when working with <see cref="RecordActionComment"/> entities.
        /// </summary>
        private readonly RecordActionCommentService _recordActionCommentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionCommentController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        public RecordActionCommentController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _recordActionService = new RecordActionService(unitOfWork);
            _recordActionCommentService = new RecordActionCommentService(unitOfWork);
        }

        /// <summary>
        /// Gets a modal to manage the <see cref="RecordActionComment"/>s of a <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordAction"/> to manage comments for.</param>
        /// <returns>Modal contents to manage comments.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.BaseActionId)]
        public PartialViewResult ManageModal(int id)
        {
            var viewModel = new ManageModalViewModel(_recordActionService.Get(id));
            return PartialView("_ManageRecordActionCommentModal", viewModel);
        }

        /// <summary>
        /// Gets a modal to delete a <see cref="RecordActionComment"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordActionComment"/> to delete.</param>
        /// <returns>Modal confirmation to delete comment.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.RecordActionCommentId)]
        public PartialViewResult DeleteModal(int id)
        {
            var viewModel = new DeleteCommentModalViewModel(_recordActionCommentService.Get(id));
            return PartialView("_DeleteRecordActionCommentModal", viewModel);
        }

        /// <summary>
        /// Deletes a <see cref="RecordActionComment"/> from a modal.
        /// </summary>
        /// <param name="viewModel">Details of comment to delete.</param>
        /// <returns><see cref="ManageModal"/> on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.RecordActionCommentId)]
        public PartialViewResult DeleteModal(DeleteCommentModalViewModel viewModel)
        {
            var commentToDelete = _recordActionCommentService.Get(viewModel.Id);
            var actionId = commentToDelete.RecordAction.Id;

            _recordActionCommentService.Delete(commentToDelete);

            return ManageModal(actionId);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="RecordActionComment"/> entities.
        /// </summary>
        /// <param name="commentAId">Id of the first <see cref="RecordActionComment"/> to swap.</param>
        /// <param name="commentBId">Id of the second <see cref="RecordActionComment"/> to swap.</param>
        /// <returns><see cref="ManageModal"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "commentAId", ResolverIdSource.RecordActionCommentId)]
        public PartialViewResult SwapCommentPositions(int commentAId, int commentBId)
        {
            var commentA = _recordActionCommentService.Get(commentAId);
            var commentB = _recordActionCommentService.Get(commentBId);

            _recordActionCommentService.SwapPositions(commentA, commentB);

            return ManageModal(commentA.RecordAction.Id);
        }

        /// <summary>
        /// Gets the modal contents for commenting on a <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordAction"/> to comment on.</param>
        /// <returns>Modal contents with form to comment on a <see cref="RecordAction"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.BaseActionId)]
        public PartialViewResult CommentRecordActionModal(int id)
        {
            var viewModel = new CommentRecordActionViewModel(_recordActionService.Get(id));
            return PartialView("_NewRecordActionCommentModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an existing <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="viewModel">Details of the action and comment.</param>
        /// <returns>ManageModal on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, nameof(CommentRecordActionViewModel.RecordActionId), ResolverIdSource.BaseActionId)]
        public PartialViewResult CommentRecordActionModal(CommentRecordActionViewModel viewModel)
        {
            var actionToComment = _recordActionService.Get(viewModel.RecordActionId);
            Logger.Debug($"Will add comment to {nameof(RecordAction)} '{actionToComment.Id}'");

            var result = ManageModal(actionToComment.Id);

            try
            {
                var nextCommentPosition = actionToComment.GetNextCommentPosition();
                Logger.Debug($"Adding comment with position of '{nextCommentPosition}'");

                actionToComment.Comments.Add(new RecordActionComment
                {
                    Comment = viewModel.Comment,
                    Position = nextCommentPosition
                });

                Logger.Info($"Saving comment with position of '{nextCommentPosition}' to {nameof(RecordAction)} '{actionToComment.Id}'");
                _recordActionService.Save(actionToComment);
            }
            catch (ModelInvalidException exception)
            {
                var errorViewModel = new CommentRecordActionViewModel(actionToComment);
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewRecordActionCommentModal", errorViewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for updating a <see cref="RecordActionComment"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordActionComment"/> to update.</param>
        /// <returns>Modal contents with form to update a <see cref="RecordActionComment"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.RecordActionCommentId)]
        public PartialViewResult UpdateCommentRecordActionModal(int id)
        {
            var viewModel = new CommentRecordActionViewModel(_recordActionCommentService.Get(id));
            return PartialView("_UpdateRecordActionCommentModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an existing <see cref="RecordActionComment"/>.
        /// </summary>
        /// <param name="viewModel">Details of the comment.</param>
        /// <returns>ManageModal on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.RecordActionCommentId)]
        public PartialViewResult UpdateCommentRecordActionModal(CommentRecordActionViewModel viewModel)
        {
            var commentToUpdate = _recordActionCommentService.Get(viewModel.Id);
            var result = ManageModal(commentToUpdate.RecordAction.Id);

            try
            {
                commentToUpdate.Comment = viewModel.Comment;
                _recordActionCommentService.Save(commentToUpdate);
            }
            catch (ModelInvalidException exception)
            {
                var errorViewModel = new CommentRecordActionViewModel(commentToUpdate);
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateRecordActionCommentModal", errorViewModel);
            }

            return result;
        }
    }
}