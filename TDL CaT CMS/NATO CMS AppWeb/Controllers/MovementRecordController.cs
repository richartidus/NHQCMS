using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.WordDocumentGeneration;
using Nato.Cms.Models.Domain.WordDocumentGeneration.MovementRecord;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using System.Xml.Linq;

namespace Nato.Cms.App.Web.Controllers
{
    public class MovementRecordController : CmsController
    {
        public MovementRecordController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {

        }

        /// <summary>
        /// If no Meeting Id is supplied to the Index route, then the user is redirected to the latest meeting.
        /// </summary>
        /// <param name="id">Group Id.</param>
        /// <returns>Returns the Movement Record for the given meeting via the <see cref="MovementRecord"/> action.</returns>
        public ActionResult Index(int groupId)
        {
            var newestMeetingForGroup = GetRepository<Meeting>()
                .Get(m => m.Group.Id == groupId).Select(m => m.Start).Max();

            var meetingId = GetRepository<Meeting>()
                .Get(m => m.Group.Id == groupId)
                .Where(m => m.Start == newestMeetingForGroup)
                .FirstOrDefault().Id;
            return RedirectToAction("MovementRecord", new { id = meetingId });
        }

        [RequireUserInGroup("id", GroupIdSource.MeetingId)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [EnforceManageMeetingReleasability("id")]
        public ActionResult MovementRecord(int id)
        {
            var viewModel = PopulateViewModel(id);
            return View(viewModel);
        }

        [RequireUserInGroup("id", GroupIdSource.MeetingId)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [EnforceManageMeetingReleasability("id")]
        public ActionResult MovementRecordWordDocument(int id)
        {
            var wordDoc = GenerateMovementRecordWordDocument(id);

            return new FileStreamResult(wordDoc.GetStream(), "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDoc.DocumentName + ".docx"
            };
        }

        /// <summary>
        /// Internal so that the .zip file builder can call this from within its controller.
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        internal MovementRecordWordDocument GenerateMovementRecordWordDocument(int meetingId)
        {
            var group = GetRepository<Meeting>().Get(m => m.Id == meetingId).FirstOrDefault().Group;
            var movementRecordViewModel = PopulateViewModel(meetingId);
            var movementRecordXml = WriteMovementRecordWordDocument(movementRecordViewModel);
            var wordDoc = MovementRecordDocumentFactory.GenerateStandardWordDocument(movementRecordXml, group, GetReleasability(meetingId));
            return wordDoc;
        }

        private string GetReleasability(int meetingId)
        {
            var returnValue = default(string);

            var agendaReleasability = GetRepository<AgendaReleasability>().Get()
                .FirstOrDefault(ar => ar.Meeting.Id == meetingId);

            if (returnValue == null)
            {
                returnValue = "NATO Only";
            }
            else
            {
                returnValue = agendaReleasability.Releasability.DisplayName;
            }

            return returnValue;
        }

        private XDocument WriteMovementRecordWordDocument(MovementRecordViewModel movementRecord)
        {
            XDocument returnDocument = new XDocument();
            XElement movementRecordElement = new XElement("MovementRecord");
            movementRecordElement.SetAttributeValue("MeetingID", movementRecord.CurrentMeetingId);
            movementRecordElement.SetAttributeValue("MeetingNumber", GetRepository<Meeting>().Get(m => m.Id == movementRecord.CurrentMeetingId).FirstOrDefault().Number);

            //process single documents
            foreach (var documentStandardName in movementRecord.documentStandardName)
            {
                var singleDocumentChangeProposal = new XElement("SingleDocument", new XElement("DocumentStandardName", documentStandardName.Name));

                foreach (var singleDocument in movementRecord.SDChangeProposals)
                {
                    if (documentStandardName.Name == singleDocument.ConfigurationItemName)
                    {
                        var changeProposal = new XElement("ChangeProposal",
                            new XElement("ChangeProposalNumber", singleDocument.ChangeProposalNumber),
                            new XElement("SectionAtLastMeeting", singleDocument.SectionAtLastMeeting),
                            new XElement("LastAction", singleDocument.LastAction),
                            new XElement("ChangeProposalTitle", singleDocument.ChangeProposalTitle),
                            new XElement("OnlineVotingStatus", singleDocument.OnlineVotingStatus),
                            new XElement("LastMovementInMeetingPeriod", singleDocument.LastMovementInMeetingPeriod),
                            new XElement("ConfigurationItemName", singleDocument.ConfigurationItemName)
                            );
                        foreach (var commentSheet in singleDocument.CommentSheets)
                        {
                            changeProposal.Add(new XElement("CommentSheet", commentSheet.DocumentFileName));
                        }
                        singleDocumentChangeProposal.Add(changeProposal);
                    }
                }
                movementRecordElement.Add(singleDocumentChangeProposal);
            }

            //process multi-document
            foreach (var multiDocumentNumber in movementRecord.MultiDocumentNumbers)
            {
                var multiDocumentChangeProposal = new XElement("MultiDocument", new XElement("MultiLinkNumber", multiDocumentNumber));

                foreach (var multiDocument in movementRecord.MDChangeProposals)
                {
                    if (multiDocument.MDNumber == multiDocumentNumber)
                    {
                        var changeProposal = new XElement("ChangeProposal",
                        new XElement("ChangeProposalNumber", multiDocument.ChangeProposalNumber),
                        new XElement("SectionAtLastMeeting", multiDocument.SectionAtLastMeeting),
                        new XElement("LastAction", multiDocument.LastAction),
                        new XElement("ChangeProposalTitle", multiDocument.ChangeProposalTitle),
                        new XElement("OnlineVotingStatus", multiDocument.OnlineVotingStatus),
                        new XElement("LastMovementInMeetingPeriod", multiDocument.LastMovementInMeetingPeriod),
                        new XElement("ConfigurationItemName", multiDocument.ConfigurationItemName),
                        new XElement("MultiDocumentNumber", multiDocument.MDNumber)
                        );
                        foreach (var commentSheet in multiDocument.CommentSheets)
                        {
                            changeProposal.Add(new XElement("CommentSheet", commentSheet.DocumentFileName));
                        }
                        multiDocumentChangeProposal.Add(changeProposal);
                    }
                }
                movementRecordElement.Add(multiDocumentChangeProposal);
            }
            returnDocument.Add(movementRecordElement);
            return returnDocument;
        }

        /// <summary>
        /// Contains the model for the Movement Record.
        /// </summary>
        /// <param name="id">Meeting Id related to the Movement Record to be returned.</param>
        /// <returns>Movement Record View Model.</returns>
        private MovementRecordViewModel PopulateViewModel(int id)
        {
            var meeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault();
            var filterDate = new DateTime(2011, 10, 16);
            var viewModel = new MovementRecordViewModel();
            viewModel.MDChangeProposals = new List<MovementRecordChangeProposalItemViewModel>();
            viewModel.SDChangeProposals = new List<MovementRecordChangeProposalItemViewModel>();
            viewModel.Meetings = GetMeetingsSinceGivenTime(filterDate, meeting.Group.Id);
            viewModel.CurrentMeetingId = id;
            viewModel.DocumentTitle = NumberOrdinal.Ordinal(meeting.Number) + " " + meeting.Group.Name + " Meeting Change Proposal Movement Record";
            GetPreviousMeeting(meeting);
            PopulateMovementRecord(viewModel, GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault());
            return viewModel;
        }

        private void PopulateMovementRecord(MovementRecordViewModel viewModel, Meeting meeting)
        {

            var previousMeeting = GetPreviousMeeting(meeting);

            var validSectionIds = GetRepository<Section>()
                .Get(s => s.Name == "B" || s.Name == "C" || s.Name == "D" || s.Name == "E" || s.Name == "H")
                .Select(s => s.Id);

            var changeProposals = GetRepository<ChangeProposal>()
               .Get(cp => cp.Revisions.FirstOrDefault().Meeting.Group.Id == meeting.Group.Id &&
                   cp.Revisions.Where(revision => revision.Status == RevisionStatus.Approved && revision.ApprovedDate <= meeting.End).FirstOrDefault() != null &&
                   cp.Movements.Where(m => m.MovedTime <= meeting.End).OrderByDescending(m => m.MovedTime).ThenByDescending(m => m.Section.MovementOrder).FirstOrDefault().Section.VoteFrom)
                   .OrderBy(cp => cp.DocumentNumber);

            var listOfStandards = new List<MovementRecordStandardDocumentViewModel>();
            var listOfMultiDocuments = new List<int>();

            foreach (var changeProposal in changeProposals)
            {
                var lastMovementDate = changeProposal.Movements.Max(i => i.MovedTime);
                var publishedDateOfLastRevision = changeProposal.Revisions.Max(r => r.ApprovedDate);
                var dateOfLastSubmission = default(DateTime?);
                try
                {
                    dateOfLastSubmission = changeProposal.CommentSheets.Max(c => c.GetLatestRevision().ApprovedDate);
                }
                catch (NullReferenceException)
                {

                }
                // add all the dates so they can be sorted by highest.
                var lastActionDate = new List<DateTime>();
                lastActionDate.Add(lastMovementDate);
                if (publishedDateOfLastRevision != null)
                {
                    lastActionDate.Add((DateTime)publishedDateOfLastRevision);
                }
                if (dateOfLastSubmission != null)
                {
                    lastActionDate.Add((DateTime)dateOfLastSubmission);
                }

                //online voting status...
                var vote = "-";

                var votingPeriod = GetRepository<VotingPeriod>().Get(p => p.Meeting.Id == meeting.Id).FirstOrDefault();
                if (votingPeriod != null)
                {
                    var changeProposalLatestRevisionId = changeProposal.Id;
                    var votingHistories = GetRepository<VotingHistory>().Get(h => h.DocumentVoting.Revision.Id == changeProposalLatestRevisionId);
                    var voteFromOwnerIsE = default(bool);
                    foreach (var votingHistory in votingHistories)
                    {
                        if (votingHistory.Section.Name == "E" && votingHistory.NationId == changeProposal.GetLatestRevision().File.Author.GetParticipatingEntity().Id)
                        {
                            voteFromOwnerIsE = true;
                        }
                        else
                        {
                            vote = votingHistory.Section.Name;
                        }
                    }
                    if (voteFromOwnerIsE)
                    {
                        vote = "E";
                    }
                }

                var sectionAtLastMeeting = GetLastSectionMovementAtMeetingForChangeProposal(changeProposal, previousMeeting);
                var sectionAtEndOfMeeting = meeting.Start<= DateTime.Now?  GetLastSectionMovementAtMeetingForChangeProposal(changeProposal, meeting):null;

                var changeProposalViewModel = new MovementRecordChangeProposalItemViewModel
                {
                    ChangeProposalNumber = changeProposal.DocumentNumber,
                    LastAction = lastActionDate.Max().ToLongDateString(),
                    SectionAtLastMeeting = sectionAtLastMeeting != null ? sectionAtLastMeeting.Section.Name : "-",
                    ChangeProposalTitle = changeProposal.Title,
                    ConfigurationItemName = changeProposal.ConfigurationItem.Name,
                    OnlineVotingStatus = vote,
                    CommentSheets = new List<MovementRecordCommentSheetViewModel>(),
                    LastMovementInMeetingPeriod = sectionAtEndOfMeeting != null ? sectionAtEndOfMeeting.Section.Name : "-",
                    DocumentUrl = Url.Action("Document", "Documents", new { id = changeProposal.Id })
                };

                //add comment sheets to change proposal
                foreach (var commentSheet in changeProposal.CommentSheets)
                {
                    var url = default(string);
                    try
                    {
                        url = Url.Action("Document", "Documents", new { id = commentSheet.Id });
                    }
                    catch (NullReferenceException)
                    {
                        url = "";
                    }
                    changeProposalViewModel.CommentSheets.Add(new MovementRecordCommentSheetViewModel
                    {
                        DocumentFileName = commentSheet.DocumentNumber,
                        DocumentURL = url
                    });
                }

                //check if multi document
                var group = changeProposal.ChangeProposalGroup as MultiDocumentGroup;
                if (group != null)
                {
                    viewModel.MDChangeProposals.Add(changeProposalViewModel);
                    listOfMultiDocuments.Add(group.Number);
                    changeProposalViewModel.MDNumber = group.Number;
                    //add the other 
                    foreach (var commentSheet in changeProposal.ChangeProposalGroup.CommentSheets)
                    {
                        var url = default(string);
                        try
                        {
                            url = Url.Action("Document", "Documents", new { id = commentSheet.Id });
                        }
                        catch (NullReferenceException)
                        {
                            url = "";
                        }
                        changeProposalViewModel.CommentSheets.Add(new MovementRecordCommentSheetViewModel
                        {
                            DocumentFileName = commentSheet.DocumentNumber,
                            DocumentURL = url
                        });
                    }
                }
                else //not a multi document
                {
                    viewModel.SDChangeProposals.Add(changeProposalViewModel);

                    var document = new MovementRecordStandardDocumentViewModel
                    {
                        Name = changeProposal.ConfigurationItem.Name,
                        CiOrder = changeProposal.ConfigurationItem.CiOrder
                    };
                    if (!listOfStandards.Exists(item => item.Name == document.Name))
                    {
                        listOfStandards.Add(document);
                    }
                }
            }
            viewModel.documentStandardName = listOfStandards.OrderBy(s => s.CiOrder).ToList();
            listOfMultiDocuments = new HashSet<int>(listOfMultiDocuments).ToList();
            viewModel.MultiDocumentNumbers = listOfMultiDocuments;
            viewModel.MultiDocumentNumbers.Sort(); //sort the multi document numbers
        }

        /// <summary>
        /// Determines what the last section a cp was in at a meeting
        /// </summary>
        /// <param name="changeProposal"></param>
        /// <param name="meeting"></param>
        /// <returns></returns>
        private Movement GetLastSectionMovementAtMeetingForChangeProposal(ChangeProposal changeProposal, Meeting meeting)
        {
            var movements = changeProposal.Movements.Where(m => m.Meeting.End <= meeting.End);

            return GetLastSectionMovementFromMovements(movements);
        }
      
        /// <summary>
        /// Determines the last section movement in a list of section movements
        /// </summary>
        /// <param name="movements">Movements to select from</param>
        /// <returns></returns>
        private Movement GetLastSectionMovementFromMovements(IEnumerable<Movement> movements)
        {
            return movements.OrderByDescending(m => m.MovedTime)
                .ThenByDescending(m => m.Section.MovementOrder)
                .FirstOrDefault();
        }



        /// <summary>
        /// Generates the meeting numbers.
        /// </summary>
        /// <param name="minimumMeetingDate">Date of the oldest meeting to be returned.</param>
        /// <returns>List of meetings since a given date/time.</returns>
        private SelectList GetMeetingsSinceGivenTime(DateTime minimumMeetingDate, int groupId)
        {
            var meetings = new SelectList(GetRepository<Meeting>()
                .Get(m => m.Group.Id == groupId)
                .Where(m => m.Start > minimumMeetingDate)
                .OrderByDescending(m => m.Number), "Id", "Number");
            return meetings;
        }

        /// <summary>
        /// Given a meeting, return the previous meeting.
        /// </summary>
        /// <param name="meeting">The meeting to find the previous meeting from.</param>
        /// <returns>The previous meeting to the given meeting.</returns>
        private Meeting GetPreviousMeeting(Meeting meeting)
        {
            var previousMeeting = GetRepository<Meeting>()
                .Get(m => m.Start < meeting.Start)
                .OrderByDescending(x => x.Start)
                .First();
            return previousMeeting;
        }
    }
}
