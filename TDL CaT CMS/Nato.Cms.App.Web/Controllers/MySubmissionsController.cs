using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.MySubmissions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.App.Web.Controllers
{
    public class MySubmissionsController : CmsController
    {
        /// <summary>
        /// Current Meeting for the group.
        /// </summary>
        private Meeting Meeting;

        /// <summary>
        /// Document Service for interacting with SharePoint documents.
        /// </summary>
        private IDocumentService _sharePointDocumentService;

        /// <summary>
        /// Containing the Change Proposals, Comment Sheets and Papers.
        /// </summary>
        private MySubmissionsViewModel _viewModel = new MySubmissionsViewModel();

        /// <summary>
        /// Initializes a new instance of the <see cref="MySubmissionsController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentService">Document service for interaction with SharePoint files.</param>
        public MySubmissionsController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDocumentService documentService)
            : base(logger, unitOfWork)
        {
            _sharePointDocumentService = documentService;
        }

        /// <summary>
        /// Display documents for the meeting for a given participating entity.
        /// </summary>
        /// <param name="id">Id of the group (from the sidebar).</param>
        /// <returns>View with documents or error if no Meeting is open.</returns>
        [RequireInGroup("id")]
        [GroupSideBar("id", GroupIdSource.GroupId)]
        public ActionResult Index(int id)
        {
            try
            {
                SetCurrentMeeting(id);
                GetChangeProposals();
                GetCommentSheets();
                GetPapers();
                return View(_viewModel);
            }
            catch (NullReferenceException)
            {
                var errorView = new ErrorAlertView();
                errorView.Message = "There is no current Meeting";
                errorView.Title = "No Open Meeting";
                return errorView.ErrorViewResult;
            }
        }

        /// <summary>
        /// Sets the current meeting for the group.
        /// </summary>
        /// <param name="groupId">A meeting has a Group.</param>
        private void SetCurrentMeeting(int groupId)
        {
            Meeting = GetRepository<Meeting>()
                .Get(m => m.Group.Id == groupId && m.Status == MeetingStatus.Open)
                .FirstOrDefault();
            if (Meeting == null)
            {
                throw new NullReferenceException("No Meeting");
            }
        }

        /// <summary>
        /// Gets Change Proposals for the users Participating Entity and current Meeting.
        /// </summary>
        private void GetChangeProposals()
        {
            var participatingEntity = GetCurrentUser().GetParticipatingEntity().Id;

            var changeProposals = GetRepository<ChangeProposal>()
                .Get(
                    cp => cp.Originator.Id == participatingEntity &&
                          (cp.Revisions.Where(
                              r =>
                                  r.Meeting.Group.Id == Meeting.Group.Id &&
                                  (r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending))
                              .Any()
                           ||
                           (cp.Revisions.FirstOrDefault().Meeting.Group.Id == Meeting.Group.Id &&
                            cp.Movements.OrderByDescending(m => m.MovedTime)
                                .ThenByDescending(m => m.Section.MovementOrder)
                                .FirstOrDefault()
                                .Section.VoteFrom)))
                .Select(changeProposal =>
                {
                    var revision = changeProposal.GetLatestCreatedRevision();

                    return new MySubmissionsChangeProposalViewModel(
                        changeProposal,
                        _sharePointDocumentService.GetCheckedOutToUser(revision),
                        _sharePointDocumentService.GetDraftCheckOutStatus(revision));
                });

            _viewModel.ChangeProposalsViewModels = changeProposals.ToList();
        }

        private void GetCommentSheets()
        {
            var participatingEntity = GetCurrentUser().GetParticipatingEntity().Id;
            var commentSheets = GetRepository<CommentSheet>()
                .Get(
                    cs => cs.Originator.Id == participatingEntity
                          && cs.Revisions.Where(r => r.Meeting.Group.Id == Meeting.Group.Id).Any()
                          &&
                          (cs.Revisions.Where(
                              r => r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending).Any()
                           ||
                           (cs.ChangeProposal.Movements.OrderByDescending(m => m.MovedTime)
                               .ThenByDescending(m => m.Section.MovementOrder)
                               .FirstOrDefault()
                               .Section.VoteFrom
                            ||
                            cs.ChangeProposalGroupBase.ChangeProposals.Where(
                                cp =>
                                    cp.Movements.OrderByDescending(m => m.MovedTime)
                                        .ThenByDescending(m => m.Section.MovementOrder)
                                        .FirstOrDefault()
                                        .Section.VoteFrom).Any())))
                 .Select(commentSheet =>
                 {
                     var revision = commentSheet.GetLatestCreatedRevision();

                     return new MySubmissionsCommentSheetViewModel(
                         commentSheet,
                         _sharePointDocumentService.GetCheckedOutToUser(revision),
                         _sharePointDocumentService.GetDraftCheckOutStatus(revision));
                 });

            _viewModel.CommentSheetViewModels = commentSheets.ToList();
        }

        /// <summary>
        /// Gets Papers for the users Participating Entity and current Meeting.
        /// </summary>
        private void GetPapers()
        {
            var participatingEntity = GetCurrentUser().GetParticipatingEntity().Id;

            var papers = GetRepository<Paper>()
                .Get(
                    d => d.Originator.Id == participatingEntity &&
                         d.Revisions.Where(
                             r =>
                                 (r.Meeting.Group.Id == Meeting.Group.Id &&
                                  (r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending))
                                 || (r.Meeting.Id == Meeting.Id && r.Status == RevisionStatus.Approved)).Any())
                .Select(paper =>
                {
                    var revision = paper.GetLatestCreatedRevision();

                    return new MySubmissionsPaperViewModel(
                        paper,
                        _sharePointDocumentService.GetCheckedOutToUser(revision),
                        _sharePointDocumentService.GetDraftCheckOutStatus(revision));
                });

            _viewModel.PaperViewModels = papers.ToList();
        }
    }
}
