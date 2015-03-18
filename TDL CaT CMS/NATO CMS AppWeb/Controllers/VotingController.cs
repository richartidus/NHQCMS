using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Data;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class VotingController : Controller
    {
        private readonly RepositoryFacade _repositoryFacade;
        private readonly IMembershipService _membershipService;
        private readonly IProfileService _profileService;

        public VotingController(RepositoryFacade repositoryFacade, IMembershipService membershipService, IProfileService profileService)
        {
            _repositoryFacade = repositoryFacade;
            _membershipService = membershipService;
            _profileService = profileService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult Index(int groupId)
        {
            Group group = _repositoryFacade.GroupRepository.Get(groupId);
            Account account = _repositoryFacade.AccountRepository.Get()
                .First(a => a.User.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));
            VotingIndexViewModel model = new VotingIndexViewModel
            {
                GroupId = group.Id,
                GroupName = group.Name,
                Role = account.Role,
            };

            return View("Index", model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult VotingPeriodsIndex(int groupId)
        {
            Group group = _repositoryFacade.GroupRepository.Get(groupId);

            VotingPeriodIndexViewModel model = new VotingPeriodIndexViewModel
            {
                GroupName = group.Name,
                Meetings = _repositoryFacade.MeetingRepository.Get(group).OrderByDescending(m => m.Id).ToList(),
            };

            return View("VotingPeriodsIndex", model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult VotingPeriodDocumentsIndex(int groupId)
        {
            Group group = _repositoryFacade.GroupRepository.Get(groupId);

            VotingPeriodIndexViewModel model = new VotingPeriodIndexViewModel
            {
                GroupName = group.Name,
                Meetings = _repositoryFacade.MeetingRepository.Get(group).OrderByDescending(m => m.Id).ToList(),
            };

            return View("VotingPeriodDocumentsIndex", model);
        }

        /// <summary>
        /// Return a list of voting results for a specific group.
        /// If the group does not exist, a HttpNotFound is delivered
        /// </summary>
        /// <param name="groupId">Group to show voting results for</param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult VotingResults(int groupId)
        {
            ActionResult result;
            try
            {
                Group group = _repositoryFacade.GroupRepository.Get(groupId);
                List<VotingPeriod> periods = _repositoryFacade.VotingRepository.Get(group).OrderByDescending(p => p.Id).ToList();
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
                        Nations = _repositoryFacade.DocumentOwnerRepository.Get<Nation>().Where(n=>n.Community.CanVote()).ToDictionary(k => k.Id, v => v.Abbreviation)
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

        #region Getters
        /// <summary>
        /// New Voting Period View
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpGet]
        [RequireUserInGroupWithRole("groupId", Account.Roles.Manager)]
        [GroupSideBar("groupId")]
        public ActionResult NewVotingPeriod(int groupId)
        {
            Group group = _repositoryFacade.GroupRepository.Get(groupId);
            List<MeetingViewModel> meetings = _repositoryFacade.MeetingRepository.Get(group).Where(m => m.End > DateTime.UtcNow).Select(ConvertToMeetingViewModel).ToList();

            VotingPeriodViewModel model = new VotingPeriodViewModel { Meetings = meetings, StartDate = DateTime.UtcNow, EndDate = DateTime.UtcNow.AddDays(1) };

            return View("NewVotingPeriod", model);
        }

        /// <summary>
        /// create the View for Editing a Voting Period
        /// </summary>
        /// <param name="periodId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpGet]
        [RequireUserInGroupWithRole("groupId", Account.Roles.Manager)]
        [GroupSideBar("groupId")]
        public ActionResult EditPeriod(int periodId, int groupId)
        {
            VotingPeriodViewModel model = ConvertToVotingPeriodViewModel(_repositoryFacade.VotingRepository.Get(periodId));

            return View("EditPeriod", model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpGet]
        [RequireUserInGroupWithRole("groupId", Account.Roles.HeadOfDelegation)]
        [GroupSideBar("groupId")]
        public ActionResult ActiveVotingPeriodIndex(int groupId)
        {
            Nation nation = _repositoryFacade.UserRepository.Get().First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser)).Nationality;
            Group group = _repositoryFacade.GroupRepository.Get(groupId);

            ActiveVotingPeriodViewModel model = new ActiveVotingPeriodViewModel
            {
                GroupId = groupId,
                GroupName = group.Name,
                NationName = nation.Name
            };
            if (nation.Community.CanVote())
            {
                List<VotingPeriod> activePeriod = _repositoryFacade.VotingRepository.Get(group).Where(v => v.Active).ToList();
                if (activePeriod.Any())
                {
                    int activePeriodId = activePeriod.First().Id;

                    List<int> dlcps = _repositoryFacade.DocumentVotingLinkRepository.Get().Where(dv => dv.VotingPeriodId.Equals(activePeriodId) && dv.VotingEnded > DateTime.UtcNow)
                            .Select(dv => dv.RevisionId).ToList();

                    List<int> alreadyVoted = _repositoryFacade.VotingHistoryRepository.Get().Where(vh => vh.NationId.Equals(nation.Id) && dlcps.Contains(vh.DocumentVoting.RevisionId))
                            .Select(vh => vh.DocumentVoting.RevisionId).ToList();

                    dlcps.RemoveAll(alreadyVoted.Contains);

                    model.Documents = _repositoryFacade.RevisionRepository.Get().Where(fr => dlcps.Contains(fr.Id)).ToDictionary(k => k.Id, ConvertToDocumentData);
                    model.Movements = _repositoryFacade.MovementRepository.Get().Where(m => m.AllowVote).Select(ConvertToMovementData).OrderBy(m => m.MoveOrder).ToList();
                    model.VotedMovementIds = model.Documents.Keys.ToDictionary(k => k, v => 0);
                }
            }
            return View("ActiveVotingPeriodIndex", model);
        }

        /// <summary>
        /// Confirm Votes
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpGet]
        [RequireUserInGroupWithRole("groupId", Account.Roles.HeadOfDelegation)]
        [GroupSideBar("groupId")]
        public ActionResult ConfirmVotes(int groupId)
        {
            ActiveVotingPeriodViewModel model = (ActiveVotingPeriodViewModel)Session["confirmvote"];

            model.NationName = _repositoryFacade.UserRepository.Get().First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser)).Nationality.Name;
            model.GroupId = _repositoryFacade.RevisionRepository.Get(model.Documents.First().Value.DocId).Meeting.GroupId;
            model.ConfirmedVotes = model.Documents.Keys.ToDictionary(k => k, v => false);
            return View("ConfirmVotes", model);
        }

        /// <summary>
        /// Display all documents that can be voted on that arent in the current active voting period
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpGet]
        [RequireUserInGroupWithRole("groupId", Account.Roles.Manager)]
        [GroupSideBar("groupId")]
        public ActionResult SuggestedVotingItems(int groupId)
        {
            //List<VotingPeriod> activeVotes = _repositoryFacade.VotingRepository.Get().Where(v => v.Meeting.GroupId.Equals(groupId) && v.Active).ToList();
            //List<SuggestedVotingItemsViewModel> model = new List<SuggestedVotingItemsViewModel>();

            //if (activeVotes.Any())
            //{
            //    VotingPeriod vote = activeVotes.First();
            //    List<int> docList = _repositoryFacade.DocumentVotingLinkRepository.Get().Where(dv => dv.VotingPeriodId.Equals(vote.Id)).Select(dv => dv.RevisionId).ToList();

                //int changePropDocTypeId = _repositoryFacade.DocumentTypeRepository.Get().First(dt => dt.Abbreviation.Equals("CP")).Id;

            //    List<int> latestRevisions = _repositoryFacade.RevisionRepository.Get().OrderByDescending(fr => fr.RevisionNumber)
            //            .DistinctBy(fr => fr.DocumentId).Select(fr => fr.Id).ToList();


            //    //List<int> nonVotableDocs = _repositoryFacade.MovementHistoryRepository.Get(mh => latestRevisions.Contains(mh.ChangeProp.Id) && !mh.Movemnt.VoteFrom)
            //    //        .DistinctBy(mh => mh.ChangeProp.Id).Select(mh => mh.ChangeProp.Id).ToList();
            //    List<int> nonVotableDocs = (from mh in _repositoryFacade.MovementHistoryRepository.Get()
            //                                join fr in _repositoryFacade.RevisionRepository.Get() on mh.ChangePropId equals fr.DocumentId
            //                                where latestRevisions.Contains(fr.Id)
            //                                where !mh.Movemnt.VoteFrom
            //                                select mh.ChangePropId).Distinct().ToList();

            //    var votableDocs = _repositoryFacade.RevisionRepository.Get(fr => latestRevisions.Contains(fr.Id) && !docList.Contains(fr.Id))
            //            .Where(fr => !nonVotableDocs.Contains(fr.DocumentId) && fr.Status.Equals(RevisionStatus.Accepted) && fr.Document.DocumentTypeId.Equals(changePropDocTypeId)).ToList();

            //    model = votableDocs.Select(ConvertToSuggestedViewModel).ToList();
            //}
            //else
            //{
            //    model.Add(new SuggestedVotingItemsViewModel { Name = "No Suggestions Available" });
            //}

            //return View("SuggestedVotingItems", model);
            throw new NotImplementedException();
        }

        #endregion

        #region PostBacks
        /// <summary>
        /// create a New Voting Period from data returned from the View
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [RequireUserInGroupWithRole("groupId", Account.Roles.Manager)]
        [ValidateAntiForgeryToken]
        [GroupSideBar("groupId")]
        public ActionResult NewVotingPeriod([Bind(Exclude = "Id")]VotingPeriodViewModel model)
        {
            ActionResult result = View("NewVotingPeriod", model);

            VerifyRestraints(model);

            if (ModelState.IsValid)
            {
                VotingPeriod period = ConvertToVotingPeriodDomainModel(model);
                _repositoryFacade.VotingRepository.Save(period);

                result = RedirectToAction("Index", new { groupId = model.Meetings.First().GroupId });
            }

            return result;
        }

        /// <summary>
        /// Update the Voting Period with the data from the View
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [RequireUserInGroupWithRole("groupId", Account.Roles.Manager)]
        [ValidateAntiForgeryToken]
        [GroupSideBar("groupId")]
        public ActionResult EditPeriod(VotingPeriodViewModel model)
        {
            ActionResult view = View("EditPeriod", model);

            VerifyRestraints(model);

            if (ModelState.IsValid)
            {
                VotingPeriod updates = ConvertToVotingPeriodDomainModel(model);
                VotingPeriod period = _repositoryFacade.VotingRepository.Get(updates.Id);
                period.ChangePeriodStart(updates.PeriodStart);
                period.ChangePeriodEnd(updates.PeriodEnd);
                _repositoryFacade.VotingRepository.Save(period);

                view = RedirectToAction("Index", new { groupId = period.Meeting.GroupId });
            }

            return view;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ActiveVotingPeriodIndex(ActiveVotingPeriodViewModel model)
        {
            Session.Add("confirmvote", model);
            return RedirectToAction("ConfirmVotes", new { groupId = model.GroupId });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ConfirmVotes(ActiveVotingPeriodViewModel model)
        {
            List<int> confirmedDLCPs = model.ConfirmedVotes.Where(v => v.Value.Equals(true)).Select(v => v.Key).ToList();
            Nation nation = _repositoryFacade.UserRepository.Get().First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser)).Nationality;

            foreach (int dlcp in confirmedDLCPs)
            {
                int docVoteLink = _repositoryFacade.DocumentVotingLinkRepository.Get().Last(x => x.Revision.Id.Equals(model.Documents[dlcp].DocId)).Id;
                VotingHistory record = new VotingHistory(docVoteLink, nation.Id, model.VotedMovementIds[dlcp]);

                _repositoryFacade.VotingHistoryRepository.Save(record);
            }

            return RedirectToAction("Index", new { groupId = model.GroupId });
        }

        /// <summary>
        /// Activate or Deactivate the Voting period
        /// </summary>
        /// <param name="periodId"></param>
        /// <param name="docs"></param>
        /// <param name="groupId"></param>
        /// <returns>Returns the appropriate Partial View, depending on which page the Request came from</returns>
        [HttpPost]
        [RequireUserInGroupWithRole("groupId", Account.Roles.Manager)]
        [GroupSideBar("groupId")]
        public ActionResult ChangeStatus(int periodId, bool docs, int groupId)
        {
            VotingPeriod period = _repositoryFacade.VotingRepository.Get(periodId);

            if (period.Active)
            {
                period.CloseVotingPeriod();
            }
            else if (period.PeriodEnd > DateTime.UtcNow)
            {
                period.ActivatePeriod();
            }

            _repositoryFacade.VotingRepository.Save(period);

            var result = docs ? DocumentsByVotingPeriodByMeeting(period.MeetingId) : VotingPeriodByMeeting(period.MeetingId);

            return result;
        }

        /// <summary>
        /// Partial View for Voting Periods filtered by Meeting
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        [HttpPost]
        public PartialViewResult VotingPeriodByMeeting(int meetingId)
        {
            List<VotingPeriodViewModel> votingPeriods = _repositoryFacade.VotingRepository.Get().Where(v => v.MeetingId.Equals(meetingId)).Select(ConvertToVotingPeriodViewModel).ToList();

            return PartialView("DisplayTemplates/_VotingPeriodDetailsPartialView", votingPeriods);
        }

        /// <summary>
        /// Partial View for Voting Periods and Documents within those periods filtered by Meeting
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        [HttpPost]
        public PartialViewResult DocumentsByVotingPeriodByMeeting(int meetingId)
        {
            List<VotingPeriod> votingPeriods = _repositoryFacade.VotingRepository.Get().Where(v => v.MeetingId.Equals(meetingId)).ToList();
            List<VotingPeriodDocumentsViewModel> periodDocuments = new List<VotingPeriodDocumentsViewModel>();
            foreach (VotingPeriod period in votingPeriods)
            {
                List<DocumentVotingLink> documents = _repositoryFacade.DocumentVotingLinkRepository.Get().Where(d => d.VotingPeriodId.Equals(period.Id)).ToList();
                periodDocuments.Add(new VotingPeriodDocumentsViewModel { documents = documents, VotingPeriod = ConvertToVotingPeriodViewModel(period) });
            }

            return PartialView("DisplayTemplates/_VotingPeriodDocumentsPartialView", periodDocuments);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpPost]
        [RequireUserInGroupWithRole("groupId", Account.Roles.Manager)]
        [ValidateAntiForgeryToken]
        [GroupSideBar("groupId")]
        public ActionResult SuggestedVotingItems(List<SuggestedVotingItemsViewModel> model, int groupId)
        {
            ActionResult view = View("SuggestedVotingItems", model);

            if (ModelState.IsValid)
            {
                List<int> addToVotePeriod = model.Where(m => m.AddToVotes).Select(m => m.DocId).ToList();
                VotingPeriod activePeriod = _repositoryFacade.VotingRepository.Get().First(v => v.Active && v.Meeting.GroupId.Equals(groupId));

                List<DocumentVotingLink> docLinks = addToVotePeriod.Select(docId => new DocumentVotingLink(docId, activePeriod.Id, activePeriod.PeriodEnd)).ToList();

                _repositoryFacade.DocumentVotingLinkRepository.Save(docLinks);

                view = RedirectToAction("Index", new { groupId });
            }

            return view;
        }

        [HttpPost]
        public PartialViewResult VotingResultsCollector(int periodId)
        {
            List<VoteResultsViewModel> model = new List<VoteResultsViewModel>();
            List<int> docs = _repositoryFacade.DocumentVotingLinkRepository.Get().Where(dv => dv.VotingPeriodId.Equals(periodId)).Select(dv => dv.Id).ToList();
            Dictionary<int, string> nations = _repositoryFacade.DocumentOwnerRepository.Get<Nation>().Where(n => n.Community.CanVote()).ToDictionary(k => k.Id, v => v.Abbreviation);
            Dictionary<int, string> fileTypes = _repositoryFacade.FileTypeRepository.Get().ToDictionary(k => k.Id, v => v.Extension);
            docs.ForEach(d => model.Add(ConvertToVoteResultsViewModel(d, periodId, nations, fileTypes)));

            return PartialView("DisplayTemplates/_VotingResultsTablePartial", model);
        }
        #endregion
        #region Converters
        /// <summary>
        /// Convert  VotingPeriod Entity to its ViewModel
        /// </summary>
        /// <param name="votePeriod"></param>
        /// <returns></returns>
        private VotingPeriodViewModel ConvertToVotingPeriodViewModel(VotingPeriod votePeriod)
        {

            VotingPeriodViewModel model = new VotingPeriodViewModel
            {
                StartDate = votePeriod.PeriodStart,
                EndDate = votePeriod.PeriodEnd,
                Status = votePeriod.Active ? "Active" : "Closed",
                Id = votePeriod.Id,
                MeetingId = votePeriod.MeetingId,
                Meetings = new List<MeetingViewModel> { new MeetingViewModel { GroupId = votePeriod.Meeting.GroupId } },
                MeetingNumber = votePeriod.Meeting.Number
            };
            return model;
        }

        /// <summary>
        /// Convert  VotingPeriod ViewModel to its Entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private VotingPeriod ConvertToVotingPeriodDomainModel(VotingPeriodViewModel model)
        {
            return new VotingPeriod(model.StartDate, model.EndDate, model.MeetingId, model.Id)
            {
                Meeting = _repositoryFacade.MeetingRepository.Get(model.MeetingId),
            };
        }

        /// <summary>
        /// Convert  Meeting Entity to its ViewModel
        /// </summary>
        /// <param name="meeting"></param>
        /// <returns></returns>
        private MeetingViewModel ConvertToMeetingViewModel(Meeting meeting)
        {
            MeetingViewModel viewModel = new MeetingViewModel
            {
                Id = meeting.Id,
                Number = meeting.Number,
                HostId = meeting.HostId,
                HostName = meeting.Host.Name,
                Start = meeting.Start,
                End = meeting.End,
                GroupId = meeting.Group.Id,
                Location = meeting.Location,
                GroupName = meeting.Group.Name
            };

            return viewModel;
        }

        /// <summary>
        /// Convert to the data model required for voting against a document
        /// </summary>
        /// <param name="doc"></param>
        /// <returns></returns>
        private VotingDocumentData ConvertToDocumentData(Revision doc)
        {
            //MovementHistory movement = _repositoryFacade.MovementHistoryRepository.Get(history => history.ChangeProp.Id == doc.DocumentId)
            //        .Last();

            //string extension = !doc.File.TypeId.Equals(0) ? _repositoryFacade.FileTypeRepository.Get(fileType => fileType.Id == doc.File.TypeId).First().FileExtension : string.Empty;

            //VotingDocumentData data = new VotingDocumentData
            //{
            //    DocId = doc.Id,
            //    MovementId = movement.MovementId,
            //    Section = movement.Movemnt.Name,            
            //    Name = doc.File.Name.Replace(extension, string.Empty),
            //    MoveOrder = movement.Movemnt.MovementOrder
            //};

            //return data;
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="move"></param>
        /// <returns></returns>
        private static MovementData ConvertToMovementData(Movement move)
        {
            return new MovementData
            {
                Id = move.Id,
                Name = move.Name,
                AllowVote = move.AllowVote,
                MoveOrder = move.MovementOrder
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="doc"></param>
        /// <returns></returns>
        private SuggestedVotingItemsViewModel ConvertToSuggestedViewModel(Revision doc)
        {
            
            //string fileType = "";
            //if (doc.File.TypeId > 0)
            //    fileType = _repositoryFacade.FileTypeRepository.Get(type => type.Id == doc.File.TypeId).Last().FileExtension;

            //return new SuggestedVotingItemsViewModel
            //{
            //    Name = string.IsNullOrEmpty(fileType) ? doc.File.Name : doc.File.Name.Replace(fileType, ""),
            //    DocId = doc.Id,
            //    AddToVotes = false
            //};
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="documentVotingLinkId"></param>
        /// <param name="period"></param>
        /// <param name="nations"></param>
        /// <param name="fileTypes"></param>
        /// <returns></returns>
        private VoteResultsViewModel ConvertToVoteResultsViewModel(int documentVotingLinkId, int period, Dictionary<int, string> nations, IReadOnlyDictionary<int, string> fileTypes)
        {
            //VoteResultsViewModel result = new VoteResultsViewModel();

            //var docDetails = _repositoryFacade.DocumentVotingLinkRepository.Get(dv => dv.Id.Equals(documentVotingLinkId)).
            //    Select(dv => new { dv.RevisionId, dv.Revision.File.Name, CurrentFileTypeId = dv.Revision.File.TypeId, dv.Id, dv.Revision.DocumentId }).First();

            //int meetingId = _repositoryFacade.VotingRepository.Get(vp => vp.Id == period).First().MeetingId;
            //string extension = !docDetails.CurrentFileTypeId.Equals(0) ? fileTypes[docDetails.CurrentFileTypeId] : string.Empty;

            //result.DlcpNumber = docDetails.Name.Replace(extension, string.Empty);
            //result.DocId = docDetails.RevisionId;
            //result.Nations = nations;
            //result.Votes = _repositoryFacade.VotingHistoryRepository.Get().Where(vh => vh.DocumentVotingId.Equals(documentVotingLinkId)).ToDictionary(k => k.NationId, v => v.Movement);
            //result.SectionName = _repositoryFacade.MovementHistoryRepository.Get(m => m.ChangeProp.Id.Equals(docDetails.DocumentId) && m.MeetingId <= meetingId).Last().Movemnt.Name;

            //return result;
            throw new NotImplementedException();
        }
        #endregion

        /// <summary>
        /// verify that the restraints for when a voting period can be placed are adhered to
        /// </summary>
        /// <param name="model"></param>
        private void VerifyRestraints(VotingPeriodViewModel model)
        {

            Meeting meeting = _repositoryFacade.MeetingRepository.Get(model.MeetingId);
            Meeting meeting2 = _repositoryFacade.MeetingRepository.Get(model.MeetingId - 1);

            if (model.StartDate < meeting2.End)
                ModelState.AddModelError("", "Voting Period cannot start before end of previous meeting");

            if (model.EndDate > meeting.Start)
                ModelState.AddModelError("", "Voting Period cannot finish after Meeting begins");

            if (meeting.End < DateTime.UtcNow || meeting.Start < DateTime.UtcNow)
                ModelState.AddModelError("", "Cannot create Voting Periods for meetings that have already started or finished");

            List<VotingPeriod> votingPeriods = _repositoryFacade.VotingRepository.Get().Where(v => v.MeetingId.Equals(meeting.Id) && !v.Id.Equals(model.Id)).ToList();

            foreach (VotingPeriod period in votingPeriods)
            {
                if ((model.EndDate > period.PeriodStart && model.StartDate < period.PeriodStart) || (model.StartDate < period.PeriodEnd && model.StartDate >= period.PeriodStart))
                    ModelState.AddModelError("", "Voting Periods cannot overlap");
            }
        }
    }
}