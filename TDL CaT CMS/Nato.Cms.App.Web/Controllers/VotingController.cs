using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Voting;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices.Voting;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    public class VotingController : CmsController
    {
        private DocumentOwner m_EnitityUserRepresents;

        private readonly RevisionVotingPeriodLinkService _revisionVotingPeriodLinkService;

        public VotingController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _revisionVotingPeriodLinkService = new RevisionVotingPeriodLinkService(unitOfWork);
        }

        [RequireInGroupWithPermission(Permission.VotingManagePeriods, "groupId")]
        public ActionResult EditDocumentVotingEndDate(int revisionId, int groupId)
        {
            var documentVotingLink =
                GetRepository<RevisionVotingPeriodLink>().Get(r => r.Revision.Id == revisionId).FirstOrDefault();
            var viewModel = new EditVotingRevisionViewModel
            {
                End = documentVotingLink.End,
                RevisionId = GetRepository<Revision>().Get(revisionId).Id,
                GroupId = groupId,
                DocumentName = documentVotingLink.Revision.DocumentNumberForRevision
            };
            return View(viewModel);
        }

        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.VotingManagePeriods, "GroupId")]
        public ActionResult SaveDocumentVotingEndDate(EditVotingRevisionViewModel viewModel)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var linkToUpdate = GetRepository<RevisionVotingPeriodLink>()
                        .Get(revisionVotingPeriodLink => revisionVotingPeriodLink.Revision.Id == viewModel.RevisionId)
                        .Single();

                    linkToUpdate.End = viewModel.End.AddDays(1).AddSeconds(-1);

                    _revisionVotingPeriodLinkService.Save(linkToUpdate);
                    result = RedirectToAction("VotingPeriodDocumentsIndex", new { groupId = viewModel.GroupId });
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                    result = View("EditDocumentVotingEndDate", viewModel);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns the documents for a given voting period.
        /// </summary>
        /// <param name="votingPeriod">
        /// The voting period to search for
        /// </param>
        private void UpdateDocumentDates(VotingPeriod votingPeriod, DateTimeOffset oldDate, DateTimeOffset newDate)
        {
            var documentVotingLinksForVotingPeriod = GetRepository<RevisionVotingPeriodLink>()
                .Get(dvl => dvl.VotingPeriod.Id == votingPeriod.Id);
            foreach (var link in documentVotingLinksForVotingPeriod)
            {
                if (link.End.Date == oldDate.Date)
                {
                    link.End = newDate;
                    GetRepository<RevisionVotingPeriodLink>().Save(link);
                }
            }
        }

        [RequireInGroupWithPermission(Permission.VotingManagePeriods, "groupId")]
        [GroupSideBar("groupId")]
        public ActionResult VotingPeriodDocumentsIndex(int groupId)
        {
            Group group = GetRepository<CapabilityTeam>().Get(groupId);
            VotingPeriodIndexViewModel model = new VotingPeriodIndexViewModel
            {
                GroupName = group.Name,
                Meeting = GetRepository<Meeting>().Get(group)
                    .Where(m => m.Status == MeetingStatus.Open || m.Status == MeetingStatus.Closed)
                    .OrderByDescending(m => m.Id)
                    .FirstOrDefault(),
                GroupId = group.Id
            };

            return View("VotingPeriodDocumentsIndex", model);
        }

        /// <summary>
        /// Return a list of voting results for a specific group.
        /// If the group does not exist, a HttpNotFound is delivered
        /// </summary>
        /// <param name="groupId">Group to show voting results for</param>
        [RequireInGroupWithPermission(Permission.VotingViewResults, "groupId")]
        [GroupSideBar("groupId")]
        public ActionResult VotingResults(int groupId)
        {
            ActionResult result;
            try
            {
                CapabilityTeam group = GetRepository<CapabilityTeam>().Get(groupId);
                var periods =
                    GetRepository<VotingPeriod>()
                        .GetByGroup(group)
                        .OrderByDescending(period => period.Id)
                        .ToList();
                VotingResultsViewModel model = new VotingResultsViewModel
                {
                    GroupName = group.Name,
                    GroupId = group.Id,
                    Periods = periods.Select(ConvertToVotingPeriodViewModel).ToList()
                };
                model.Results = new List<VoteResultsViewModel>
                {
                    new VoteResultsViewModel
                    {
                        Nations =
                            GetRepository<Nation>()
                                .Get()
                                .Where(n => n.Communities.Any(community => community.CanVote()))
                                .ToDictionary(k => k.Id, v => v.Abbreviation)
                    }
                };
                result = View("VotingResults", model);
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound();
            }

            return result;
        }

        /// <summary>
        /// create the View for Editing a Voting Period
        /// </summary>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.VotingManagePeriods, "id", ResolverIdSource.VotingPeriodId)]
        [GroupSideBar("id", ResolverIdSource.VotingPeriodId)]
        public ActionResult EditPeriod(int id)
        {
            VotingPeriodViewModel model = ConvertToVotingPeriodViewModel(GetRepository<VotingPeriod>().Get(id));

            return View("EditPeriod", model);
        }

        [HttpGet]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "GroupId")]
        [GroupSideBar("groupId")]
        public ActionResult ActiveVotingPeriodIndex(ActiveVotingPeriodViewModel viewModel)
        {
            var model = BuildVotingViewModel(viewModel.GroupId);

            return View("ActiveVotingPeriodIndex", model);
        }

        /// <summary>
        /// Builds an <see cref="ActiveVotingPeriodViewModel"/> model.
        /// </summary>
        public ActiveVotingPeriodViewModel BuildVotingViewModel(int groupId)
        {
            m_EnitityUserRepresents =
                GetRepository<User>().Get().First(u => u.Equals(GetCurrentUser())).GetParticipatingEntity();
            Group group = GetRepository<CapabilityTeam>().Get(groupId);
            ActiveVotingPeriodViewModel model = new ActiveVotingPeriodViewModel
            {
                GroupId = groupId,
                GroupName = group.Name,
                NationName = m_EnitityUserRepresents.Name
            };
            if (UsersEntityCanVote())
            {
                var activePeriod = GetRepository<VotingPeriod>().GetByMeeting(group.CurrentMeeting);
                if (activePeriod != null && activePeriod.Active)
                {
                    model.Movements = GetVoteableSections();

                    var documentVotingPeriodsRequiringvotes =
                        GetDocumentVotingPeriodsRequiringvotes(activePeriod);

                    model.Documents = documentVotingPeriodsRequiringvotes.ToDictionary(
                        k => k.Revision.Id,
                        ConvertToDocumentData);
                    model.VotedMovementIds = model.Documents.Keys.ToDictionary(k => k, v => 0);
                }
            }

            return model;
        }

        /// <summary>
        /// Determines if the entity the user represents can vote on Change Proposals
        /// </summary>
        /// <returns></returns>
        private bool UsersEntityCanVote()
        {
            bool canVote = false;
            if (m_EnitityUserRepresents is Nation)
            {
                var entityAsNation = m_EnitityUserRepresents as Nation;
                canVote = entityAsNation.Communities.Any(community => community.CanVote());
            }
            else if (m_EnitityUserRepresents is NatoBody)
            {
                canVote = true;
            }

            return canVote;
        }

        /// <summary>
        /// Gets the document voting period still waiting on votes for the specified nation and voting period
        /// </summary>
        /// <param name="votingPeriod">Parent voting period of the document voting period</param>
        /// <returns>Document voting periods awaiting a vote from the nation</returns>
        private IEnumerable<RevisionVotingPeriodLink> GetDocumentVotingPeriodsRequiringvotes(VotingPeriod votingPeriod)
        {
            var allDocumentVotingPeriods =
                GetRepository<RevisionVotingPeriodLink>()
                    .Get(dv => dv.VotingPeriod.Id == votingPeriod.Id && dv.End > DateTime.UtcNow);

            return allDocumentVotingPeriods;
        }

        /// <summary>
        /// Gets a list of section CPs can be voted to.
        /// </summary>
        /// <returns>List of view models containing voteable sections</returns>
        private List<MovementData> GetVoteableSections()
        {
            return
                GetRepository<Section>()
                    .Get()
                    .Where(m => m.AllowVote)
                    .Select(ConvertToMovementData)
                    .OrderBy(m => m.MoveOrder)
                    .ToList();
        }

        [HttpGet]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "groupId")]
        [GroupSideBar("groupId")]
        public ActionResult ConfirmVotes(int groupId)
        {
            ActiveVotingPeriodViewModel model = (ActiveVotingPeriodViewModel)Session["confirmvote"];
            model.NationName =
                GetRepository<User>().Get().First(u => u.Equals(GetCurrentUser())).Nationality.Name;
            var group = GetRepository<Group>().Get(groupId);
            model.GroupId = group.Id;
            model.GroupName = group.Name;
            model.ConfirmedVotes = model.Documents.Keys.ToDictionary(k => k, v => false);

            return View("ConfirmVotes", model);
        }

        /// <summary>
        /// Display all documents that can be voted on that arent in the current active voting period
        /// </summary>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "groupId")]
        [GroupSideBar("groupId")]
        public ActionResult SuggestedVotingItems(int groupId)
        {
            List<VotingPeriod> activeVotes =
                GetRepository<VotingPeriod>().Get().Where(v => v.Meeting.GroupId.Equals(groupId) && v.Active).ToList();
            List<SuggestedVotingItemsViewModel> model = new List<SuggestedVotingItemsViewModel>();

            if (activeVotes.Any())
            {
                VotingPeriod vote = activeVotes.First();
                List<int> docList =
                    GetRepository<RevisionVotingPeriodLink>()
                        .Get()
                        .Where(dv => dv.VotingPeriod.Id == vote.Id)
                        .Select(dv => dv.Revision.Id)
                        .ToList();
                int changePropDocTypeId =
                    GetRepository<DocumentType>().Get().First(dt => dt.Name.Equals("Change Proposal")).Id;
                List<int> latestRevisions = GetRepository<Revision>().Get().OrderByDescending(fr => fr.RevisionNumber)
                    .DistinctBy(fr => fr.Document.Id).Select(fr => fr.Id).ToList();
                List<int> nonVotableDocs = (from mh in GetRepository<Movement>().Get()
                                            join fr in GetRepository<Revision>().Get() on mh.ChangeProposal.Id equals fr.Document.Id
                                            where latestRevisions.Contains(fr.Id)
                                            where !mh.Section.VoteFrom
                                            select mh.ChangeProposal.Id).Distinct().ToList();
                var votableDocs =
                    GetRepository<Revision>().Get(fr => latestRevisions.Contains(fr.Id) && !docList.Contains(fr.Id))
                        .Where(
                            fr =>
                                !nonVotableDocs.Contains(fr.Document.Id) && fr.Status.Equals(RevisionStatus.Approved) &&
                                fr.Document.Type.Id.Equals(changePropDocTypeId)).ToList();
                model = votableDocs.Select(ConvertToSuggestedViewModel).ToList();
            }
            else
            {
                model.Add(new SuggestedVotingItemsViewModel { Name = "No Suggestions Available" });
            }

            return View("SuggestedVotingItems", model);
        }

        /// <summary>
        /// Update the Voting Period with the data from the View
        /// </summary>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "Id", ResolverIdSource.VotingPeriodId)]
        [ValidateAntiForgeryToken]
        [GroupSideBar("id", ResolverIdSource.VotingPeriodId)]
        public ActionResult EditPeriod(VotingPeriodViewModel model)
        {
            ActionResult view = View("EditPeriod", model);

            if (ModelState.IsValid)
            {
                try
                {
                    var meeting = GetRepository<Meeting>().Get(model.MeetingId);

                    // Check that the user provided dates are valid.
                    var datesHelper = new MeetingDatesHelper(meeting);
                    datesHelper.Check(model);

                    model.VotingPeriodEndDate = model.VotingPeriodEndDate.ToEndOfDay();

                    VotingPeriod period = GetRepository<VotingPeriod>().Get(model.Id);

                    UpdateDocumentDates(period, period.PeriodEnd, model.VotingPeriodEndDate);
                    period.ChangePeriodEnd(model.VotingPeriodEndDate);
                    period.ChangeVotingAssociationEnd(model.VotingAssociationEndDate);

                    GetRepository<VotingPeriod>().Save(period);
                    view = RedirectToAction("VotingPeriodDocumentsIndex", new { groupId = period.Meeting.GroupId });
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                    model = ConvertToVotingPeriodViewModel(GetRepository<VotingPeriod>().Get(model.Id));

                    view = View("EditPeriod", model);
                }
            }

            return view;
        }

        /// <summary>
        /// If there are no Change Proposals, then an error is returned to the user stating that there
        /// is nothing to vote on.
        ///
        /// Else If no votes were casted, then an error is returned to the user stating that You must cast
        /// at least 1 vote to continue.
        ///
        /// If one or more Change Proposals were voted on, then any Change Proposals and related
        /// Documents are removed from the model.
        /// </summary>
        /// <param name="model">Any voted on Change Proposals and documents.</param>
        /// <returns>
        /// To the ConfirmVotes page if successful,
        /// otherwise back to the <see cref="ActiveVotingPeriodIndex"/> page with errors.
        /// </returns>
        [HttpPost]
        [GroupSideBar("groupId")]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "GroupId")]
        public ActionResult SubmitActiveVotingPeriodIndex(ActiveVotingPeriodViewModel model)
        {
            var returnValue = default(ActionResult);
            if (model.VotedMovementIds == null)
            {
                returnValue = ReturnWithNoChangeProposalError(model);
            }
            else if (!CheckIfAnyVotesWereCasted(model))
            {
                returnValue = ReturnWithNoVotesCastedError(model);
            }
            else
            {
                model = RemoveChangeProposalsWithNoVotes(model);
                returnValue = View("ConfirmVotes", model);
            }

            return returnValue;
        }

        /// <summary>
        /// Adds a 'no documents' error to the view.
        /// </summary>
        /// <param name="model">The model from the view.</param>
        /// <returns>Back to the <see cref="ActiveVotingPeriodIndex"/> with the model state error.</returns>
        private ActionResult ReturnWithNoChangeProposalError(ActiveVotingPeriodViewModel model)
        {
            ModelState.AddModelError("noDocuments", "There are no documents to vote on");

            return View("ActiveVotingPeriodIndex", model);
        }

        /// <summary>
        /// Removes any Change Proposals that have not been voted on.
        /// </summary>
        /// <param name="model">Model containing Change Proposals and pertaining voting state.</param>
        /// <returns>An updated model with only the Change Proposals needed for voting. (i.e. not containing those with no votes)</returns>
        private ActiveVotingPeriodViewModel RemoveChangeProposalsWithNoVotes(ActiveVotingPeriodViewModel model)
        {
            var listOfKeysToRemove = new List<int>();
            foreach (var vote in model.VotedMovementIds)
            {
                if (!VoteIsGreaterThanZero(vote.Value))
                {
                    listOfKeysToRemove.Add(vote.Key);
                }
            }

            foreach (var key in listOfKeysToRemove)
            {
                model.Documents.Remove(key);
                model.VotedMovementIds.Remove(key);
            }

            return model;
        }

        /// <summary>
        /// If no votes were casted, then the appropriate error is attached to the model state,
        /// the views model is rebuilt and the view is as such that the user is returned to the
        /// page they came from.
        /// </summary>
        /// <param name="model">The model sent from the user containing the Group Id.</param>
        /// <returns>Back to the page the user was on <see cref="ActiveVotingPeriodIndex"/></returns>
        private ActionResult ReturnWithNoVotesCastedError(ActiveVotingPeriodViewModel model)
        {
            ModelState.AddModelError("noVotesCasted", "You must cast at least 1 vote to continue");
            var rebuiltModel = BuildVotingViewModel(model.GroupId);

            return View("ActiveVotingPeriodIndex", rebuiltModel);
        }

        /// <summary>
        /// Given an <see cref="ActiveVotingPeriodViewModel"/>, if any votes were casted then true is returned.
        /// If no votes were casted, then false is returned.
        /// </summary>
        /// <param name="model">The data from the page <see cref="ActiveVotingPeriodIndex"/>.</param>
        /// <returns>True if votes were casted.</returns>
        private static bool CheckIfAnyVotesWereCasted(ActiveVotingPeriodViewModel model)
        {
            var votesWereCasted = false;
            foreach (var vote in model.VotedMovementIds)
            {
                if (VoteIsGreaterThanZero(vote.Value))
                {
                    votesWereCasted = true;
                }
            }

            return votesWereCasted;
        }

        /// <summary>
        /// If a number is greater than zero, return true. Else return false.
        /// </summary>
        /// <param name="vote">The Value of the vote. (0 </param>
        /// <returns>True if <see cref="vote"/> is greater than 0.</returns>
        private static bool VoteIsGreaterThanZero(int vote)
        {
            return vote > 0;
        }

        [HttpPost]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "GroupId")]
        public ActionResult ConfirmVotes(ActiveVotingPeriodViewModel model)
        {
            List<int> confirmedDLCPs = model.ConfirmedVotes.Where(v => v.Value.Equals(true)).Select(v => v.Key).ToList();
            Nation nation = GetRepository<User>().Get().First(u => u.Equals(GetCurrentUser())).Nationality;
            foreach (int dlcp in confirmedDLCPs)
            {
                var docVoteLink =
                    GetRepository<RevisionVotingPeriodLink>()
                        .Get()
                        .Last(x => x.Revision.Id.Equals(model.Documents[dlcp].RevisionId));
                VotingHistory record = new VotingHistory(docVoteLink, nation.Id, model.VotedMovementIds[dlcp]);

                GetRepository<VotingHistory>().Save(record);
            }

            return RedirectToAction("ActiveVotingPeriodIndex", new { groupId = model.GroupId, success = true });
        }

        /// <summary>
        /// Partial View for Voting Periods filtered by Meeting
        /// </summary>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "meetingId", ResolverIdSource.MeetingId)]
        public PartialViewResult VotingPeriodByMeeting(int meetingId)
        {
            List<VotingPeriodViewModel> votingPeriods =
                GetRepository<VotingPeriod>()
                    .Get()
                    .Where(v => v.MeetingId.Equals(meetingId))
                    .Select(ConvertToVotingPeriodViewModel)
                    .ToList();

            return PartialView("DisplayTemplates/_VotingPeriodDetailsPartialView", votingPeriods);
        }

        /// <summary>
        /// Partial View for Voting Periods and Documents within those periods filtered by Meeting
        /// </summary>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "meetingId", ResolverIdSource.MeetingId)]
        public PartialViewResult DocumentsByVotingPeriodByMeeting(int meetingId)
        {
            List<VotingPeriod> votingPeriods =
                GetRepository<VotingPeriod>().Get().Where(v => v.MeetingId.Equals(meetingId)).ToList();
            List<VotingPeriodDocumentsViewModel> periodDocuments = new List<VotingPeriodDocumentsViewModel>();
            foreach (VotingPeriod period in votingPeriods)
            {
                List<RevisionVotingPeriodLink> documentVotingLinks =
                    GetRepository<RevisionVotingPeriodLink>().Get().Where(d => d.VotingPeriod.Id == period.Id).ToList();
                var documents = documentVotingLinks.Select(ConvertToRevisionVotingPeriodViewModel).ToList();
                periodDocuments.Add(
                    new VotingPeriodDocumentsViewModel
                    {
                        Documents = documents,
                        VotingPeriod = ConvertToVotingPeriodViewModel(period)
                    });
            }

            return PartialView("DisplayTemplates/_VotingPeriodDocumentsPartialView", periodDocuments);
        }

        private static RevisionVotingPeriodViewModel ConvertToRevisionVotingPeriodViewModel(RevisionVotingPeriodLink dvl)
        {
            var document = dvl.Revision.Document as ChangeProposal;
            var proposalNumber = dvl.Revision.DocumentNumberForRevision;
            return new RevisionVotingPeriodViewModel()
            {
                Id = dvl.Revision.Id,
                DocumentId = dvl.Revision.Document.Id,
                ChangeProposalNumber = proposalNumber,
                RevisionNumber = dvl.Revision.RevisionNumber,
                VotingStarted = dvl.Start,
                VotingEnded = dvl.End,
            };
        }

        [HttpPost]
        [RequireInGroupWithPermission(Permission.VotingManagePeriods, "groupId")]
        [ValidateAntiForgeryToken]
        [GroupSideBar("groupId")]
        public ActionResult SuggestedVotingItems(List<SuggestedVotingItemsViewModel> viewModel, int groupId)
        {
            ActionResult view = View("SuggestedVotingItems", viewModel);
            if (ModelState.IsValid)
            {
                // Get checked revisions and select their IDs.
                var selectedRevisionIds = viewModel
                    .Where(model => model.AddToVotes)
                    .Select(model => model.DocId);

                // Get the revisions from the database using the selected IDs.
                var revisionsToAdd = GetRepository<Revision>()
                    .Get()
                    .Where(revision => selectedRevisionIds.Contains(revision.Id));

                // Get the active voting period for the group.
                var activeVotingPeriod = GetRepository<VotingPeriod>().Get().Single(votingPeriod =>
                    votingPeriod.Active
                    && votingPeriod.Meeting.Group.Id == groupId);

                // For each revision to add, create a voting link for it and save to data store.
                foreach (var revisionToAdd in revisionsToAdd)
                {
                    var newVotingLink = new RevisionVotingPeriodLink(
                        revisionToAdd,
                        activeVotingPeriod,
                        true);
                    GetRepository<RevisionVotingPeriodLink>().Save(newVotingLink);
                }

                view = RedirectToAction("VotingPeriodDocumentsIndex", new { groupId = activeVotingPeriod.Meeting.Group.Id });
            }

            return view;
        }

        [HttpPost]
        [RequireInGroupWithPermission(Permission.VotingViewResults, "periodId", ResolverIdSource.VotingPeriodId)]
        public PartialViewResult VotingResultsCollector(int periodId)
        {
            List<VoteResultsViewModel> model = new List<VoteResultsViewModel>();
            List<int> documentVotingLinkIds =
                GetRepository<RevisionVotingPeriodLink>()
                    .Get(dv => dv.VotingPeriod.Id == periodId)
                    .Select(dv => dv.Id)
                    .ToList();
            Dictionary<int, string> nations =
                GetRepository<Nation>()
                    .Get()
                    .Where(n => n.Communities.Any(community => community.CanVote()))
                    .ToDictionary(k => k.Id, v => v.Abbreviation);
            documentVotingLinkIds.ForEach(d => model.Add(ConvertToVoteResultsViewModel(d, nations)));

            model = OrderResults(model);

            return PartialView("DisplayTemplates/_VotingResultsTablePartial", model);
        }

        /// <summary>
        /// Orders the list in following way:
        /// Single links first then multi documents
        /// Within the single links it should be be agenda order of the configuration item and then the sequence number
        /// Within the multi documents it is by multi document number
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Sorted list</returns>
        private static List<VoteResultsViewModel> OrderResults(List<VoteResultsViewModel> model)
        {
            model = model.OrderBy(result => result.MultiDocumentNumber ?? 0)
                .ThenBy(result => result.ConfigurationItemAgendaOrder)
                .ThenBy(result => result.ChangeProposalSequenceNumber).ToList();
            return model;
        }

        /// <summary>
        /// Convert  VotingPeriod Entity to its ViewModel
        /// </summary>
        private VotingPeriodViewModel ConvertToVotingPeriodViewModel(VotingPeriod votePeriod)
        {
            VotingPeriodViewModel model = new VotingPeriodViewModel
            {
                Id = votePeriod.Id,
                Status = votePeriod.Status,
                GroupId = votePeriod.Meeting.Group.Id,
                MeetingId = votePeriod.MeetingId,
                MeetingNumber = votePeriod.Meeting.Number,
                MeetingStartDate = votePeriod.Meeting.Start,
                MeetingEndDate = votePeriod.Meeting.End,
                VotingPeriodStartDate = votePeriod.PeriodStart,
                VotingAssociationEndDate = votePeriod.VotingAssociationDate,
                VotingPeriodEndDate = votePeriod.PeriodEnd
            };

            return model;
        }

        /// <summary>
        /// Convert to the data model required for voting against a document
        /// </summary>
        private VotingDocumentData ConvertToDocumentData(RevisionVotingPeriodLink revisionVotingPeriodLink)
        {
            var latestVoteByUsersEntityOnDocument =
                GetRepository<VotingHistory>()
                    .Get(
                        vh => vh.NationId == m_EnitityUserRepresents.Id && vh.RevisionVotingPeriodLink.Id == revisionVotingPeriodLink.Id)
                    .OrderByDescending(vh => vh.Section.MovementOrder)
                    .FirstOrDefault();

            var revisionBeingVotedOn = revisionVotingPeriodLink.Revision;
            var changeProposal = revisionBeingVotedOn.Document as ChangeProposal;

            var sectionUserCanVoteFrom = default(Section);
            var sectionVotedTo = "None";

            if (latestVoteByUsersEntityOnDocument != null)
            {
                sectionUserCanVoteFrom = latestVoteByUsersEntityOnDocument.Section;
                sectionVotedTo = latestVoteByUsersEntityOnDocument.Section.Name;
            }
            else
            {
                sectionUserCanVoteFrom = changeProposal.CurrentSection();
            }

            var currentSection = changeProposal.CurrentSection();

            VotingDocumentData data = new VotingDocumentData
            {
                RevisionId = revisionBeingVotedOn.Id,
                ChangeProposalId = revisionBeingVotedOn.Document.Id,
                Section = currentSection.Name,
                Name = revisionBeingVotedOn.DocumentNumberForRevision,
                MoveOrder = sectionUserCanVoteFrom.MovementOrder,
                SectionVotedTo = sectionVotedTo,
                DocumentTitle = revisionBeingVotedOn.Document.Title,
                TimeRemaining = revisionVotingPeriodLink.End.Subtract(DateTime.UtcNow),
                HasVotedOnBefore = latestVoteByUsersEntityOnDocument != null,
            };

            return data;
        }

        private static MovementData ConvertToMovementData(Section move)
        {
            return new MovementData
            {
                Id = move.Id,
                Name = move.Name,
                AllowVote = move.AllowVote,
                MoveOrder = move.MovementOrder
            };
        }

        private SuggestedVotingItemsViewModel ConvertToSuggestedViewModel(Revision doc)
        {
            return new SuggestedVotingItemsViewModel
            {
                Name = doc.DocumentNumberForRevision,
                DocId = doc.Id,
                AddToVotes = false
            };
        }

        private VoteResultsViewModel ConvertToVoteResultsViewModel(
            int documentVotingLinkId,
            Dictionary<int, string> nations)
        {
            VoteResultsViewModel result = new VoteResultsViewModel();
            var documentVotingLink =
                GetRepository<RevisionVotingPeriodLink>().Get(dv => dv.Id == documentVotingLinkId).First();

            result.DlcpNumber = documentVotingLink.Revision.DocumentNumberForRevision;
            result.DocId = documentVotingLink.Revision.Document.Id;
            result.Nations = nations;

            var nationsFinalVoteAgainstCP =
                GetRepository<VotingHistory>().Get()
                    .Where(vote => vote.RevisionVotingPeriodLink.Id == documentVotingLink.Id)
                    .GroupBy(vote => vote.NationId)
                    .OrderBy(pair => pair.Key)
                    .Select(
                        pair => pair.OrderByDescending(vote => vote.VoteDate)
                            .FirstOrDefault());

            result.Votes = nationsFinalVoteAgainstCP.ToDictionary(k => k.NationId, v => v.Section);

            var changeProposal = documentVotingLink.Revision.Document as ChangeProposal;

            if (changeProposal != null)
            {
                result.ChangeProposalSequenceNumber = changeProposal.Number;
                result.ConfigurationItemAgendaOrder = changeProposal.ConfigurationItem.CiOrder;

                if (changeProposal.IsMultiDocumentChangeProposal)
                {
                    result.MultiDocumentNumber = changeProposal.ChangeProposalGroup.Number;
                }

                result.SectionName = changeProposal.CurrentSection().Name;
            }

            return result;
        }
    }
}
