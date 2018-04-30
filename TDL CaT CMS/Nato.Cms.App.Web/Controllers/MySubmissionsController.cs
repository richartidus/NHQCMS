using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.MySubmissions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    public class MySubmissionsController : CmsController
    {
        /// <summary>
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Current Meeting for the group.
        /// </summary>
        private Meeting Meeting;

        /// <summary>
        /// Containing the Change Proposals, Comment Sheets and Papers.
        /// </summary>
        private MySubmissionsViewModel _viewModel = new MySubmissionsViewModel();

        /// <summary>
        /// Initializes a new instance of the <see cref="MySubmissionsController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public MySubmissionsController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork)
        {
            _documentRevisionService = documentRevisionService;
        }

        /// <summary>
        /// Display documents for the meeting for a given participating entity.
        /// </summary>
        /// <param name="id">Id of the group (from the sidebar).</param>
        /// <returns>View with documents or error if no Meeting is open.</returns>
        [RequireInGroup("id")]
        [GroupSideBar("id", ResolverIdSource.GroupId)]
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
            catch (NoCurrentMeetingException exeception)
            {
                var errorView = new ErrorAlertView();
                errorView.Message = exeception.Message;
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
            Meeting = GetRepository<Group>().Get(group => group.Id == groupId).Single().CurrentMeeting;
        }

        /// <summary>
        /// Gets Change Proposals for the users Participating Entity and current Meeting.
        /// </summary>
        private void GetChangeProposals()
        {
            var participatingEntity = GetCurrentUser().GetDocumentOwner(Meeting.Group).Id;

            var changeProposals = GetRepository<ChangeProposal>()
                .Get(changeProposal => changeProposal.Originator.Id == participatingEntity)
                .Where(changeProposal =>
                    changeProposal.Group.Id == Meeting.Group.Id &&
                    (changeProposal.Revisions.Any(revision => revision.Status.IsDraft()) || changeProposal.CurrentSection().VoteFrom))
                .Select(changeProposal =>
                {
                    var revision = changeProposal.GetLatestCreatedRevision();

                    return new MySubmissionsChangeProposalViewModel(
                        changeProposal,
                        _documentRevisionService.DraftCheckedOutTo(revision));
                });

            _viewModel.ChangeProposalsViewModels = changeProposals.ToList();
        }

        private void GetCommentSheets()
        {
            var participatingEntity = GetCurrentUser().GetDocumentOwner(Meeting.Group).Id;
            var commentSheets = GetRepository<CommentSheet>()
                .Get(commentSheet => commentSheet.Originator.Id == participatingEntity)
                .Where(commentSheet =>
                    commentSheet.Group.Id == Meeting.Group.Id &&
                    (commentSheet.Revisions.Any(revision => revision.Status.IsDraft())
                    || (commentSheet.ChangeProposal != null && commentSheet.ChangeProposal.CurrentSection().VoteFrom)
                    || (commentSheet.ChangeProposalGroupBase != null &&
                        commentSheet.ChangeProposalGroupBase.ChangeProposals.Any(changeProposal => changeProposal.CurrentSection().VoteFrom))))
                 .Select(commentSheet =>
                 {
                     var revision = commentSheet.GetLatestCreatedRevision();

                     return new MySubmissionsCommentSheetViewModel(
                         commentSheet,
                         _documentRevisionService.DraftCheckedOutTo(revision));
                 });

            _viewModel.CommentSheetViewModels = commentSheets.ToList();
        }

        /// <summary>
        /// Gets Papers for the users Participating Entity and current Meeting.
        /// </summary>
        private void GetPapers()
        {
            var participatingEntity = GetCurrentUser().GetDocumentOwner(Meeting.Group).Id;

            var papers = GetRepository<Paper>()
                .Get(paper => paper.Originator.Id == participatingEntity)
                .Where(paper =>
                         paper.Revisions.Any(
                             revision =>
                                 (revision.Meeting.Group.Id == Meeting.Group.Id && revision.Status.IsDraft())
                                 || (revision.Meeting.Id == Meeting.Id && revision.Status == RevisionStatus.Approved)))
                .Select(paper =>
                {
                    var revision = paper.GetLatestCreatedRevision();

                    return new MySubmissionsPaperViewModel(
                        paper,
                        _documentRevisionService.DraftCheckedOutTo(revision));
                });

            _viewModel.PaperViewModels = papers.ToList();
        }
    }
}
