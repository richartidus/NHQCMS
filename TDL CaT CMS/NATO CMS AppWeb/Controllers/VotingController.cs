using Microsoft.Ajax.Utilities;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class VotingController : CmsController
    {
        public VotingController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

        [GroupSideBar("groupId")]
        public ActionResult Index(int groupId)
        {
            Group group = GetRepository<Group>().Get(groupId);
            Account account = GetRepository<Account>().Get().First(a => a.User.Equals(GetCurrentUser().CmsUser));
            VotingIndexViewModel model = new VotingIndexViewModel
            {
                GroupId = group.Id,
                GroupName = group.Name,
                Role = account.Role,
            };

            return View("Index", model);
        }

        [RequireUserInGroup("groupId", GroupIdSource.GroupId, Account.Roles.Manager)]
        public ActionResult EditDocumentVotingEndDate(int revisionId, int groupId)
        {
            var revision = GetRepository<DocumentVotingLink>().Get(r => r.Revision.Id == revisionId).FirstOrDefault();
            var viewModel = new EditVotingRevisionViewModel
            {
                DateTime = revision.VotingEnded,
                RevisionId = GetRepository<Revision>().Get(revisionId).Id,
                GroupId = groupId,
                DocumentName = revision.Revision.File.Name
            };
            return View(viewModel);
        }

        [ValidateAntiForgeryToken]
        [RequireUserInGroup("groupId", GroupIdSource.GroupId, Account.Roles.Manager)]
        public ActionResult SaveDocumentVotingEndDate(EditVotingRevisionViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var documentToSave = GetRepository<DocumentVotingLink>()
                    .Get(r => r.RevisionId == viewModel.RevisionId)
                    .FirstOrDefault();
                documentToSave.ChangeVotingEnd(viewModel.DateTime.AddDays(1).AddSeconds(-1));
                GetRepository<DocumentVotingLink>().Save(documentToSave);
            }

            return RedirectToAction("VotingPeriodDocumentsIndex", new { groupId = viewModel.GroupId });
        }

        /// <summary>
        /// Returns the documents for a given voting period.
        /// </summary>
        /// <param name="votingPeriod">The voting period to search for</param>
        /// <returns>all the documents for that voting period.</returns>
        private void UpdateDocumentDates(VotingPeriod votingPeriod, DateTime oldDate, DateTime newDate)
        {
            var documentVotingLinksForVotingPeriod = GetRepository<DocumentVotingLink>()
                .Get(dvl => dvl.VotingPeriodId == votingPeriod.Id);
            foreach (var link in documentVotingLinksForVotingPeriod)
            {
                if (link.VotingEnded.Date == oldDate.Date)
                {
                    link.ChangeVotingEnd(newDate);
                    GetRepository<DocumentVotingLink>().Save(link);
                }
            }
        }

        [GroupSideBar("groupId")]
        public ActionResult VotingPeriodsIndex(int groupId)
        {
            Group group = GetRepository<Group>().Get(groupId);
            VotingPeriodIndexViewModel model = new VotingPeriodIndexViewModel
            {
                GroupName = group.Name,
                Meetings = GetRepository<Meeting>().Get(group).OrderByDescending(m => m.Id).ToList(),
            };

            return View("VotingPeriodsIndex", model);
        }

        [GroupSideBar("groupId")]
        [RequireUserInGroup("groupId", GroupIdSource.GroupId, Account.Roles.Manager)]
        public ActionResult VotingPeriodDocumentsIndex(int groupId)
        {
            Group group = GetRepository<Group>().Get(groupId);
            VotingPeriodIndexViewModel model = new VotingPeriodIndexViewModel
            {
                GroupName = group.Name,
                Meetings = GetRepository<Meeting>().Get(group).OrderByDescending(m => m.Id).ToList(),
                GroupId = group.Id
            };

            return View("VotingPeriodDocumentsIndex", model);
        }

        /// <summary>
        /// Return a list of voting results for a specific group.
        /// If the group does not exist, a HttpNotFound is delivered
        /// </summary>
        /// <param name="groupId">Group to show voting results for</param>
        [GroupSideBar("groupId")]
        public ActionResult VotingResults(int groupId)
        {
            ActionResult result;
            try
            {
                Group group = GetRepository<Group>().Get(groupId);
                List<VotingPeriod> periods = GetRepository<VotingPeriod>().Get(group).OrderByDescending(p => p.Id).ToList();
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
                        Nations = GetRepository<Nation>().Get().Where(n=>n.Community.CanVote()).ToDictionary(k => k.Id, v => v.Abbreviation)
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

        private SelectList CreateMeetingSelectList(Group @group)
        {
            var meetings =
                new SelectList(
                    GetRepository<Meeting>().Get(@group).Where(m => m.End > DateTime.UtcNow).OrderByDescending(m => m.End), "Id",
                    "Number");
            return meetings;
        }

        /// <summary>
        /// create the View for Editing a Voting Period
        /// </summary>
        [HttpGet]
        [RequireUserInGroup("id", GroupIdSource.VotingPeriodId, Account.Roles.Manager)]
        [GroupSideBar("id", GroupIdSource.VotingPeriodId)]
        public ActionResult EditPeriod(int id)
        {
            VotingPeriodViewModel model = ConvertToVotingPeriodViewModel(GetRepository<VotingPeriod>().Get(id));

            return View("EditPeriod", model);
        }

        [HttpGet]
        [RequireUserInGroup("groupId", GroupIdSource.GroupId, Account.Roles.HeadOfDelegation)]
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
            Nation nation = GetRepository<User>().Get().First(u => u.Equals(GetCurrentUser().CmsUser)).Nationality;
            Group group = GetRepository<Group>().Get(groupId);
            ActiveVotingPeriodViewModel model = new ActiveVotingPeriodViewModel
            {
                GroupId = groupId,
                GroupName = group.Name,
                NationName = nation.Name
            };
            if (nation.Community.CanVote())
            {
                List<VotingPeriod> activePeriod = GetRepository<VotingPeriod>().Get(group).Where(v => v.Active).ToList();
                if (activePeriod.Any())
                {
                    int activePeriodId = activePeriod.First().Id;
                    List<int> dlcps = GetRepository<DocumentVotingLink>().Get().Where(dv => dv.VotingPeriodId.Equals(activePeriodId) && dv.VotingEnded > DateTime.UtcNow)
                            .Select(dv => dv.RevisionId).ToList();
                    List<int> alreadyVoted = GetRepository<VotingHistory>().Get().Where(vh => vh.NationId.Equals(nation.Id) && dlcps.Contains(vh.DocumentVoting.RevisionId))
                            .Select(vh => vh.DocumentVoting.RevisionId).ToList();
                    dlcps.RemoveAll(alreadyVoted.Contains);
                    model.Documents = GetRepository<Revision>().Get().Where(fr => dlcps.Contains(fr.Id)).ToDictionary(k => k.Id, ConvertToDocumentData);
                    model.Movements = GetRepository<Section>().Get().Where(m => m.AllowVote).Select(ConvertToMovementData).OrderBy(m => m.MoveOrder).ToList();
                    model.VotedMovementIds = model.Documents.Keys.ToDictionary(k => k, v => 0);
                }
            }

            return model;
        }

        [HttpGet]
        [RequireUserInGroup("groupId", GroupIdSource.GroupId, Account.Roles.HeadOfDelegation)]
        [GroupSideBar("groupId")]
        public ActionResult ConfirmVotes(int groupId)
        {
            ActiveVotingPeriodViewModel model = (ActiveVotingPeriodViewModel)Session["confirmvote"];
            model.NationName = GetRepository<User>().Get().First(u => u.Equals(GetCurrentUser().CmsUser)).Nationality.Name;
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
        [RequireUserInGroup("groupId", GroupIdSource.GroupId, Account.Roles.Manager)]
        [GroupSideBar("groupId")]
        public ActionResult SuggestedVotingItems(int groupId)
        {
            List<VotingPeriod> activeVotes = GetRepository<VotingPeriod>().Get().Where(v => v.Meeting.GroupId.Equals(groupId) && v.Active).ToList();
            List<SuggestedVotingItemsViewModel> model = new List<SuggestedVotingItemsViewModel>();

            if (activeVotes.Any())
            {
                VotingPeriod vote = activeVotes.First();
                List<int> docList = GetRepository<DocumentVotingLink>().Get().Where(dv => dv.VotingPeriodId.Equals(vote.Id)).Select(dv => dv.RevisionId).ToList();
                int changePropDocTypeId = GetRepository<DocumentType>().Get().First(dt => dt.Name.Equals("Change Proposal")).Id;
                List<int> latestRevisions = GetRepository<Revision>().Get().OrderByDescending(fr => fr.RevisionNumber)
                        .DistinctBy(fr => fr.Document.Id).Select(fr => fr.Id).ToList();
                List<int> nonVotableDocs = (from mh in GetRepository<Movement>().Get()
                                            join fr in GetRepository<Revision>().Get() on mh.ChangeProposal.Id equals fr.Document.Id
                                            where latestRevisions.Contains(fr.Id)
                                            where !mh.Section.VoteFrom
                                            select mh.ChangeProposal.Id).Distinct().ToList();
                var votableDocs = GetRepository<Revision>().Get(fr => latestRevisions.Contains(fr.Id) && !docList.Contains(fr.Id))
                        .Where(fr => !nonVotableDocs.Contains(fr.Document.Id) && fr.Status.Equals(RevisionStatus.Approved) && fr.Document.Type.Id.Equals(changePropDocTypeId)).ToList();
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
        [RequireUserInGroup("id", GroupIdSource.VotingPeriodId, Account.Roles.Manager)]
        [ValidateAntiForgeryToken]
        [GroupSideBar("id", GroupIdSource.VotingPeriodId)]
        public ActionResult EditPeriod(VotingPeriodViewModel model)
        {
            ActionResult view = View("EditPeriod", model);
            if (ModelState.IsValid)
            {
                model.EndDate = model.EndDate.AddDays(1).AddSeconds(-1);
                VotingPeriod period = GetRepository<VotingPeriod>().Get(model.Id);
                UpdateDocumentDates(period, period.PeriodEnd, model.EndDate);
                period.ChangePeriodEnd(model.EndDate);
                GetRepository<VotingPeriod>().Save(period);
                view = RedirectToAction("VotingPeriodDocumentsIndex", new { groupId = period.Meeting.GroupId });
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
        /// To the <see cref="ConfirmVotes"/> page if successful, 
        /// otherwise back to the <see cref="ActiveVotingPeriodIndex"/> page with errors.
        /// </returns>
        [HttpPost]
        [GroupSideBar("groupId")]
        [ValidateAntiForgeryToken]
        [RequireUserInGroup("groupId", GroupIdSource.GroupId, Account.Roles.HeadOfDelegation)]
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
        public ActionResult ConfirmVotes(ActiveVotingPeriodViewModel model)
        {
            List<int> confirmedDLCPs = model.ConfirmedVotes.Where(v => v.Value.Equals(true)).Select(v => v.Key).ToList();
            Nation nation = GetRepository<User>().Get().First(u => u.Equals(GetCurrentUser().CmsUser)).Nationality;
            foreach (int dlcp in confirmedDLCPs)
            {
                int docVoteLink = GetRepository<DocumentVotingLink>().Get().Last(x => x.Revision.Id.Equals(model.Documents[dlcp].DocId)).Id;
                VotingHistory record = new VotingHistory(docVoteLink, nation.Id, model.VotedMovementIds[dlcp]);

                GetRepository<VotingHistory>().Save(record);
            }

            return RedirectToAction("ActiveVotingPeriodIndex", new { groupId = model.GroupId, success = true });
        }

        /// <summary>
        /// Partial View for Voting Periods filtered by Meeting
        /// </summary>
        [HttpPost]
        public PartialViewResult VotingPeriodByMeeting(int meetingId)
        {
            List<VotingPeriodViewModel> votingPeriods = GetRepository<VotingPeriod>().Get().Where(v => v.MeetingId.Equals(meetingId)).Select(ConvertToVotingPeriodViewModel).ToList();

            return PartialView("DisplayTemplates/_VotingPeriodDetailsPartialView", votingPeriods);
        }

        /// <summary>
        /// Partial View for Voting Periods and Documents within those periods filtered by Meeting
        /// </summary>
        [HttpPost]
        public PartialViewResult DocumentsByVotingPeriodByMeeting(int meetingId)
        {
            List<VotingPeriod> votingPeriods = GetRepository<VotingPeriod>().Get().Where(v => v.MeetingId.Equals(meetingId)).ToList();
            List<VotingPeriodDocumentsViewModel> periodDocuments = new List<VotingPeriodDocumentsViewModel>();
            foreach (VotingPeriod period in votingPeriods)
            {
                List<DocumentVotingLink> documentVotingLinks = GetRepository<DocumentVotingLink>().Get().Where(d => d.VotingPeriodId.Equals(period.Id)).ToList();
                var documents = documentVotingLinks.Select(ConvertToRevisionVotingPeriodViewModel).ToList();
                periodDocuments.Add(new VotingPeriodDocumentsViewModel { Documents = documents, VotingPeriod = ConvertToVotingPeriodViewModel(period) });
            }

            return PartialView("DisplayTemplates/_VotingPeriodDocumentsPartialView", periodDocuments);
        }

        private static RevisionVotingPeriodViewModel ConvertToRevisionVotingPeriodViewModel(DocumentVotingLink dvl)
        {
            var document = dvl.Revision.Document as ChangeProposal;
            var proposalNumber = string.Format("{0}-R{1}", document.DocumentNumberBase, dvl.Revision.RevisionNumber);
            return new RevisionVotingPeriodViewModel()
            {
                Id = dvl.Revision.Id,
                DocumentId = dvl.Revision.Document.Id,
                ChangeProposalNumber = proposalNumber,
                RevisionNumber = dvl.Revision.RevisionNumber,
                VotingStarted = dvl.VotingStarted,
                VotingEnded = dvl.VotingEnded,
            };
        }

        [HttpPost]
        [RequireUserInGroup("groupId", GroupIdSource.GroupId, Account.Roles.Manager)]
        [ValidateAntiForgeryToken]
        [GroupSideBar("groupId")]
        public ActionResult SuggestedVotingItems(List<SuggestedVotingItemsViewModel> model, int groupId)
        {
            ActionResult view = View("SuggestedVotingItems", model);
            if (ModelState.IsValid)
            {
                List<int> addToVotePeriod = model.Where(m => m.AddToVotes).Select(m => m.DocId).ToList();
                VotingPeriod activePeriod = GetRepository<VotingPeriod>().Get().First(v => v.Active && v.Meeting.GroupId.Equals(groupId));
                List<DocumentVotingLink> docLinks = addToVotePeriod
                    .Select(revisionId =>
                        new DocumentVotingLink(revisionId, activePeriod.Id, activePeriod.PeriodEnd) 
                        { 
                            Revision = GetRepository<Revision>().Get(revisionId)
                        })
                        .ToList();
                
                GetRepository<DocumentVotingLink>().Save(docLinks, activePeriod);
                view = RedirectToAction("VotingPeriodDocumentsIndex", new { groupId = activePeriod.Meeting.Group.Id });
            }

            return view;
        }

        [HttpPost]
        public PartialViewResult VotingResultsCollector(int periodId)
        {
            List<VoteResultsViewModel> model = new List<VoteResultsViewModel>();
            List<int> docs = GetRepository<DocumentVotingLink>().Get().Where(dv => dv.VotingPeriodId.Equals(periodId)).Select(dv => dv.Id).ToList();
            Dictionary<int, string> nations = GetRepository<Nation>().Get().Where(n => n.Community.CanVote()).ToDictionary(k => k.Id, v => v.Abbreviation);
            Dictionary<int, string> fileTypes = GetRepository<FileType>().Get().ToDictionary(k => k.Id, v => v.Extension);
            docs.ForEach(d => model.Add(ConvertToVoteResultsViewModel(d, periodId, nations, fileTypes)));

            return PartialView("DisplayTemplates/_VotingResultsTablePartial", model);
        }

        /// <summary>
        /// Convert  VotingPeriod Entity to its ViewModel
        /// </summary>
        private VotingPeriodViewModel ConvertToVotingPeriodViewModel(VotingPeriod votePeriod)
        {

            VotingPeriodViewModel model = new VotingPeriodViewModel
            {
                StartDate = votePeriod.PeriodStart,
                EndDate = votePeriod.PeriodEnd,
                Status = votePeriod.Active ? "Active" : "Closed",
                Id = votePeriod.Id,
                MeetingId = votePeriod.MeetingId,
                MeetingNumber = votePeriod.Meeting.Number,
                GroupId = votePeriod.Meeting.Group.Id,
                GroupName = votePeriod.Meeting.Group.Name
            };
            return model;
        }


        /// <summary>
        /// Convert to the data model required for voting against a document
        /// </summary>
        private VotingDocumentData ConvertToDocumentData(Revision doc)
        {
            Movement movement = GetRepository<Movement>().Get(history => history.ChangeProposal.Id == doc.Document.Id)
                    .Last();
            string extension = !doc.File.Type.Id.Equals(0) ? GetRepository<FileType>().Get(fileType => fileType.Id == doc.File.Type.Id).First().Extension : string.Empty;
            VotingDocumentData data = new VotingDocumentData
            {
                DocId = doc.Id,
                SectionId = movement.Section.Id,
                Section = movement.Section.Name,
                Name = doc.File.Name.Replace(extension, string.Empty),
                MoveOrder = movement.Section.MovementOrder,
                DocumentTitle = doc.Document.Title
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
            string fileType = "";
            if (doc.File.Type.Id > 0)
                fileType = GetRepository<FileType>().Get(type => type.Id == doc.File.Type.Id).Last().Extension;

            return new SuggestedVotingItemsViewModel
            {
                Name = string.IsNullOrEmpty(fileType) ? doc.File.Name : doc.File.Name.Replace(fileType, ""),
                DocId = doc.Id,
                AddToVotes = false
            };

        }

        private VoteResultsViewModel ConvertToVoteResultsViewModel(int documentVotingLinkId, int period, Dictionary<int, string> nations, IReadOnlyDictionary<int, string> fileTypes)
        {
            VoteResultsViewModel result = new VoteResultsViewModel();
            var docDetails = GetRepository<DocumentVotingLink>().Get(dv => dv.Id.Equals(documentVotingLinkId)).
                Select(dv => new { dv.RevisionId, dv.Revision.File.Name, CurrentFileTypeId = dv.Revision.File.Type.Id, dv.Id, DocumentId = dv.Revision.Document.Id }).First();
            int meetingId = GetRepository<VotingPeriod>().Get(vp => vp.Id == period).First().MeetingId;
            string extension = !docDetails.CurrentFileTypeId.Equals(0) ? fileTypes[docDetails.CurrentFileTypeId] : string.Empty;
            result.DlcpNumber = docDetails.Name.Replace(extension, string.Empty);
            result.DocId = docDetails.DocumentId;
            result.Nations = nations;
            result.Votes = GetRepository<VotingHistory>().Get().Where(vh => vh.DocumentVotingId.Equals(documentVotingLinkId)).ToDictionary(k => k.NationId, v => v.Section);
            result.SectionName = GetRepository<Movement>().Get(m => m.ChangeProposal.Id.Equals(docDetails.DocumentId) && m.Meeting.Id <= meetingId).Last().Section.Name;

            return result;
        }
    }
}
