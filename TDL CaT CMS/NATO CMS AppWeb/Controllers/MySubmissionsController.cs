using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.MySubmissions;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    public class MySubmissionsController : CmsController
    {
        /// <summary>
        /// Current Meeting for the group.
        /// </summary>
        private Meeting Meeting;

        /// <summary>
        /// Containing the Change Proposals, Comment Sheets and Papers.
        /// </summary>
        private MySubmissionsViewModel Model = new MySubmissionsViewModel();

        public MySubmissionsController(
            ILogger logger, 
            UnitOfWork unitOfWork, 
            IMembershipService membershipService, 
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// <summary>
        /// Display documents for the meeting for a given participating entity.
        /// </summary>
        /// <param name="id">Id of the group (from the sidebar).</param>
        /// <returns>View with documents or error if no Meeting is open.</returns>
        [RequireUserInGroup("id")]
        [GroupSideBar("id", GroupIdSource.GroupId)]
        public ActionResult Index(int id)
        {
            try
            {
                SetCurrentMeeting(id);
                GetChangeProposals();
                GetCommentSheets();
                GetPapers();
                return View(Model);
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
            var participatingEntity = GetCurrentUser().CmsUser.GetParticipatingEntity().Id;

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
                                .Section.VoteFrom)));

            Model.ChangeProposals = changeProposals.ToList();
        }

        private void GetCommentSheets()
        {
            var participatingEntity = GetCurrentUser().CmsUser.GetParticipatingEntity().Id;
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
                                        .Section.VoteFrom).Any())));

            Model.CommentSheets = commentSheets.ToList();
        }

        /// <summary>
        /// Gets Papers for the users Participating Entity and current Meeting.
        /// </summary>
        private void GetPapers()
        {
            var participatingEntity = GetCurrentUser().CmsUser.GetParticipatingEntity().Id;

            var papers = GetRepository<Paper>().Get(
                d => d.Originator.Id == participatingEntity &&
                     d.Revisions.Where(
                         r =>
                             (r.Meeting.Group.Id == Meeting.Group.Id &&
                              (r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending))
                             || (r.Meeting.Id == Meeting.Id && r.Status == RevisionStatus.Approved)).Any());

            Model.Papers = papers.ToList();
        }
    }
}
