using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Voting;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.EntityServices.Voting;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the interaction with Voting.
    /// </summary>
    public class VotingController : CmsController
    {
        /// <summary>
        /// Service for interaction with <see cref="VotingPeriod"/> entities.
        /// </summary>
        private readonly VotingPeriodService _votingPeriodService;

        /// <summary>
        /// Service for interaction with <see cref="RevisionVotingPeriodLink"/> entities.
        /// </summary>
        private readonly RevisionVotingPeriodLinkService _revisionVotingPeriodLinkService;

        /// <summary>
        /// Service for interaction with <see cref="DocumentOwner"/> entities.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _documentOwnerService;

        /// <summary>
        /// The participating entity of the <see cref="User"/>.
        /// </summary>
        private DocumentOwner _userParticipatingEntity;

        /// <summary>
        /// Initializes a new instance of the <see cref="VotingController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentOwnerService">Service for interaction with <see cref="DocumentOwner"/> entities.</param>
        public VotingController(
            ILogger logger,
            UnitOfWork unitOfWork,
            DocumentOwnerService<DocumentOwner> documentOwnerService)
            : base(logger, unitOfWork)
        {
            _revisionVotingPeriodLinkService = new RevisionVotingPeriodLinkService(unitOfWork);
            _votingPeriodService = new VotingPeriodService(unitOfWork);
            _documentOwnerService = documentOwnerService
                ?? throw new ArgumentNullException(nameof(documentOwnerService), "Cannot be null.");
        }

        /// <summary>
        /// Returns a view for editing a revision's voting end date.
        /// </summary>
        /// <param name="revisionVotingPeriodLinkId">Id of the <see cref="RevisionVotingPeriodLink"/> being edited.</param>
        /// <returns>View for editing a revision's voting end date.</returns>
        [RequireInGroupWithPermission(Permission.VotingManagePeriods, "revisionVotingPeriodLinkId", ResolverIdSource.RevisionVotingPeriodLinkId)]
        [HttpGet]
        public ActionResult EditDocumentVotingEndDate(int revisionVotingPeriodLinkId)
        {
            var revisionVotingPeriodLink = GetRepository<RevisionVotingPeriodLink>().Get(revisionVotingPeriodLinkId);
            var viewModel = new EditVotingRevisionViewModel
            {
                RevisionVotingPeriodLinkId = revisionVotingPeriodLink.Id,
                GroupId = revisionVotingPeriodLink.VotingPeriod.Meeting.Group.Id,
                End = revisionVotingPeriodLink.End,
                DocumentName = revisionVotingPeriodLink.Revision.DocumentName
            };

            return View(viewModel);
        }

        /// <summary>
        /// Processes a request to save a <see cref="Document"/>'s voting period.
        /// </summary>
        /// <param name="viewModel">View model containing the new <see cref="Document"/> voting period dates.</param>
        /// <returns>Index view or view with errors, depending on success of operation.</returns>
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.VotingManagePeriods,
            nameof(EditVotingRevisionViewModel.RevisionVotingPeriodLinkId),
            ResolverIdSource.RevisionVotingPeriodLinkId)]
        [HttpPost]
        public ActionResult SaveDocumentVotingEndDate(EditVotingRevisionViewModel viewModel)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var linkToUpdate = GetRepository<RevisionVotingPeriodLink>()
                        .Get(viewModel.RevisionVotingPeriodLinkId);

                    linkToUpdate.End = viewModel.End.ToEndOfDay();

                    _revisionVotingPeriodLinkService.Save(linkToUpdate);
                    result = RedirectToAction("VotingPeriodDocumentsIndex", new { groupId = linkToUpdate.VotingPeriod.Meeting.Group.Id });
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
        /// Shows the index page for editing a <see cref="VotingPeriod"/>.
        /// </summary>
        /// <param name="groupId">The Id of the group to view the <see cref="VotingPeriod"/> information for.</param>
        /// <returns>View for viewing <see cref="VotingPeriod"/> information. </returns>
        [RequireInGroupWithPermission(Permission.VotingManagePeriods, "groupId")]
        [GroupSideBar("groupId")]
        public ActionResult VotingPeriodDocumentsIndex(int groupId)
        {
            ActionResult result = default(ActionResult);

            var group = GetRepository<Group>().Get(groupId);
            result = View("VotingPeriodDocumentsIndex", new VotingPeriodIndexViewModel(group));

            return result;
        }

        /// <summary>
        /// Return a list of voting results for a specific group.
        /// If the group does not exist, a HttpNotFound is delivered.
        /// </summary>
        /// <param name="groupId">Group to show voting results for.</param>
        /// <param name="periodId">Period to show voting results for.</param>
        /// <returns>View with a list of voting results.</returns>
        [RequireInGroupWithPermission(Permission.VotingViewResults, "groupId")]
        [GroupSideBar("groupId")]
        public ActionResult VotingResults(int groupId, int? periodId)
        {
            ActionResult result;
            try
            {
                // Fetch the group/voting period information.
                var group = GetRepository<Group>().Get(groupId);
                var availableVotingPeriods = GetRepository<VotingPeriod>()
                    .GetByGroup(group)
                    .OrderByDescending(votingPeriod => votingPeriod.Id)
                    .Select(votingPeriod => new VotingPeriodViewModel(votingPeriod));

                // If no period provided, get the latest period.
                var periodValueId = periodId;
                if (periodValueId.HasValue == false)
                {
                    periodValueId = availableVotingPeriods.FirstOrDefault().Id;
                }

                // Fetch the selected voting period information.
                var selectedVotingPeriod = availableVotingPeriods.SingleOrDefault(votingPeriod => votingPeriod.Id == periodValueId.Value);

                // Populate the view model with the group/voting period information.
                var model = new VotingResultsViewModel
                {
                    GroupName = group.Name,
                    GroupId = group.Id,
                    VotingPeriodId = selectedVotingPeriod.Id,
                    VotingPeriod = selectedVotingPeriod,
                    AvailableVotingPeriods = new SelectList(availableVotingPeriods, "Id", "MeetingNumber")
                };

                // Gets all DocumentOwners who can vote.
                var documentOwners = _documentOwnerService
                    .GetAll()
                    .Where(documentOwner => documentOwner.CanVote);

                // Filters out AdditionAccountRoles if they do not have Vote on Change Proposal permission.
                var votingEntities = FilterAdditionAccountRolesByPermission(documentOwners.ToList())
                    .OrderBy(documentOwner => documentOwner.Abbreviation)
                    .ToDictionary(k => k.Id, v => v.Abbreviation);

                var documentVotingLinkIds =
                    GetRepository<RevisionVotingPeriodLink>()
                        .Get(dv => dv.VotingPeriod.Id == periodValueId.Value)
                        .Select(dv => dv.Id)
                        .ToList();
                documentVotingLinkIds.ForEach(d => model.Results.Add(ConvertToVoteResultsViewModel(d, votingEntities)));

                model.Results = model.Results.OrderBy(votingResult => votingResult.MultiDocumentNumber ?? 0)
                    .ThenBy(votingResult => votingResult.ConfigurationItemName)
                    .ThenBy(votingResult => votingResult.ChangeProposalSequenceNumber).ToList();

                result = View("VotingResults", model);
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound();
            }

            return result;
        }

        /// <summary>
        /// Returns the view for editing a <see cref="VotingPeriod"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="VotingPeriod"/> to edit.</param>
        /// <returns>View for editing a <see cref="VotingPeriod"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.VotingManagePeriods, "id", ResolverIdSource.VotingPeriodId)]
        [GroupSideBar("id", ResolverIdSource.VotingPeriodId)]
        public ActionResult EditPeriod(int id)
        {
            var votingPeriod = GetRepository<VotingPeriod>().Get(id);
            var model = new VotingPeriodViewModel(votingPeriod);

            return View("EditPeriod", model);
        }

        /// <summary>
        /// Retrieve a view for an active <see cref="VotingPeriod"/>.
        /// </summary>
        /// <param name="viewModel">ViewModel containing </param>
        /// <returns>View for viewing an active <see cref="VotingPeriod"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "GroupId")]
        [GroupSideBar("groupId")]
        public ActionResult ActiveVotingPeriodIndex(ActiveVotingPeriodViewModel viewModel)
        {
            var model = BuildVotingViewModel(viewModel.GroupId);

            return View("ActiveVotingPeriodIndex", model);
        }

        /// <summary>
        /// Return a view for confirming votes.
        /// </summary>
        /// <param name="groupId">Id of the <see cref="Group"/> that the votes are for.</param>
        /// <returns>View for confirming votes.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "groupId")]
        [GroupSideBar("groupId")]
        public ActionResult ConfirmVotes(int groupId)
        {
            ActiveVotingPeriodViewModel model = (ActiveVotingPeriodViewModel)Session["confirmvote"];
            model.ParticipatingEntityName = GetCurrentUser().GetUserOwner().Name;
            var group = GetRepository<Group>().Get(groupId);
            model.GroupId = group.Id;
            model.GroupName = group.Name;
            model.ConfirmedVotes = model.Documents.Keys.ToDictionary(k => k, v => false);

            return View("ConfirmVotes", model);
        }

        /// <summary>
        /// Display all documents that can be voted on that arent in the current active voting period
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/> that the suggested documents are for.</param>
        /// <returns>
        /// View for displaying all <see cref="Document"/>s that can be voted on, that are not in the active <see cref="VotingPeriod"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "groupId")]
        [GroupSideBar("groupId")]
        public ActionResult SuggestedVotingItems(int groupId)
        {
            ActionResult result = new ErrorAlertView()
            {
                Title = "Voting Period Not Active",
                Description = "The requested voting period is not active."
            }.ErrorViewResult;

            var group = GetRepository<Group>().Get(groupId);
            var currentVotingPeriod = _votingPeriodService.GetActiveVotingPeriodForGroup(group);
            var model = new List<SuggestedVotingItemsViewModel>();

            if (currentVotingPeriod != null)
            {
                var votableRevisions = _votingPeriodService.GetVotableRevisions(currentVotingPeriod);
                model = votableRevisions.Select(revision => new SuggestedVotingItemsViewModel(revision)).ToList();
                result = View("SuggestedVotingItems", model);
            }

            return result;
        }

        /// <summary>
        /// Update the Voting Period with the data from the View.
        /// </summary>
        /// <param name="model">Model containing data from the view.</param>
        /// <returns>View showing the success of the operation.</returns>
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
                    var errorViewModel = new VotingPeriodViewModel(GetRepository<VotingPeriod>().Get(model.Id));

                    view = View("EditPeriod", errorViewModel);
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
                var viewModel = RemoveChangeProposalsWithNoVotes(model);
                returnValue = View("ConfirmVotes", viewModel);
            }

            return returnValue;
        }

        /// <summary>
        /// Processes a request for confirming votes.
        /// </summary>
        /// <param name="model">Model containing data for confirming votes.</param>
        /// <returns>The index view for the current active <see cref="VotingPeriod"/>.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "GroupId")]
        public ActionResult ConfirmVotes(ActiveVotingPeriodViewModel model)
        {
            List<int> confirmedDLCPs = model.ConfirmedVotes.Where(v => v.Value.Equals(true)).Select(v => v.Key).ToList();
            var participatingEntity = GetCurrentUser().GetUserOwner();
            foreach (int dlcp in confirmedDLCPs)
            {
                var docVoteLink =
                    GetRepository<RevisionVotingPeriodLink>()
                        .Get()
                        .Last(x => x.Revision.Id.Equals(model.Documents[dlcp].RevisionId));
                VotingHistory record = new VotingHistory(docVoteLink, participatingEntity.Id, model.VotedMovementIds[dlcp]);

                GetRepository<VotingHistory>().Save(record);
            }

            return RedirectToAction("ActiveVotingPeriodIndex", new { groupId = model.GroupId, success = true });
        }

        /// <summary>
        /// Partial View for <see cref="VotingPeriod"/> entities, filtered by <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meetingId">The Id of the <see cref="Meeting"/> that the entities will be filtered by.</param>
        /// <returns>
        /// Partial view result for the <see cref="VotingPeriod"/> entities, filtered by the provided <see cref="Meeting"/>.
        /// </returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.VotingVoteOnChangeProposals, "meetingId", ResolverIdSource.MeetingId)]
        public PartialViewResult VotingPeriodByMeeting(int meetingId)
        {
            List<VotingPeriodViewModel> votingPeriods =
                GetRepository<VotingPeriod>()
                    .Get()
                    .Where(votingPeriod => votingPeriod.MeetingId.Equals(meetingId))
                    .Select(votingPeriod => new VotingPeriodViewModel(votingPeriod))
                    .ToList();

            return PartialView("DisplayTemplates/_VotingPeriodDetailsPartialView", votingPeriods);
        }

        /// <summary>
        /// Partial View for <see cref="VotingPeriod"/>s and <see cref="Document"/>s within
        /// those periods, filtered by <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meetingId">The Id of the <see cref="Meeting"/> that the results are filtered by.</param>
        /// <returns>Partial view result for the requested data set.</returns>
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
                var documents = documentVotingLinks.Select(link => new RevisionVotingPeriodViewModel(link)).ToList();
                periodDocuments.Add(
                    new VotingPeriodDocumentsViewModel
                    {
                        Documents = documents,
                        VotingPeriod = new VotingPeriodViewModel(period)
                    });
            }

            return PartialView("DisplayTemplates/_VotingPeriodDocumentsPartialView", periodDocuments);
        }

        /// <summary>
        /// Processes a request to add suggessted voting items to a <see cref="VotingPeriod"/>.
        /// </summary>
        /// <param name="viewModel">View model containing selected voting items to add to the <see cref="VotingPeriod"/>.</param>
        /// <param name="groupId">The Id of the <see cref="Group"/> that the <see cref="VotingPeriod"/> is associated to.</param>
        /// <returns>Redirect to Index on success, show model errors on error.</returns>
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

        /// <summary>
        /// Method for filtering out <see cref="AdditionalAccountRole"/>s that do not have the <see cref="Permission.VotingVoteOnChangeProposals"/>.
        /// </summary>
        /// <param name="documentOwners">The <see cref="DocumentOwner"/>s to check the permissions for.</param>
        /// <returns>Filtered out <see cref="DocumentOwner"/>s.</returns>
        private IEnumerable<DocumentOwner> FilterAdditionAccountRolesByPermission(List<DocumentOwner> documentOwners)
        {
            var additionalAccountRoles = UnitOfWork.GetRepository<AdditionalAccountRole>().Get()
                .Where(role => role.CanVote)
                .ToList();

            foreach (var additionalAccountRole in additionalAccountRoles)
            {
                if (!documentOwners.Select(owner => owner.Id).Contains(additionalAccountRole.Id))
                {
                    continue;
                }

                var permissionRole = additionalAccountRole.AccountPermissionRole();
                if (permissionRole.HasValue &&
                    !PermissionChecker.RoleHasPermission(permissionRole.Value, Permission.VotingVoteOnChangeProposals))
                {
                    documentOwners.Remove(additionalAccountRole);
                }
            }

            return documentOwners;
        }

        /// <summary>
        /// Given an <see cref="ActiveVotingPeriodViewModel"/>, if any votes were casted then true is returned.
        /// If no votes were casted, then false is returned.
        /// </summary>
        /// <param name="model">The data from the page <see cref="ActiveVotingPeriodIndex"/>.</param>
        /// <returns>True if votes were casted.</returns>
        private bool CheckIfAnyVotesWereCasted(ActiveVotingPeriodViewModel model)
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
        private bool VoteIsGreaterThanZero(int vote)
        {
            return vote > 0;
        }

        /// <summary>
        /// Builds an <see cref="ActiveVotingPeriodViewModel"/> model.
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/> to build the view model for.</param>
        /// <returns>View model, constructed from the <see cref="Group"/> provided.</returns>
        private ActiveVotingPeriodViewModel BuildVotingViewModel(int groupId)
        {
            _userParticipatingEntity = GetCurrentUser().GetUserOwner();
            var group = GetRepository<Group>().Get(groupId);
            var model = new ActiveVotingPeriodViewModel
            {
                GroupId = groupId,
                GroupName = group.Name,
                ParticipatingEntityName = _userParticipatingEntity.Name
            };
            if (_userParticipatingEntity.CanVote)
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

        /// <summary>
        /// Gets the document voting period still waiting on votes for the specified entity and voting period
        /// </summary>
        /// <param name="votingPeriod">Parent voting period of the document voting period</param>
        /// <returns>Document voting periods awaiting a vote from the entity</returns>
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
        /// Convert to the data model required for voting against a <see cref="Document"/>.
        /// </summary>
        /// <param name="revisionVotingPeriodLink">The link between a <see cref="Revision"/> and a <see cref="VotingPeriod"/>.</param>
        /// <returns>Data model required for voting against a <see cref="Document"/>.</returns>
        private VotingDocumentData ConvertToDocumentData(RevisionVotingPeriodLink revisionVotingPeriodLink)
        {
            var latestVoteByUsersEntityOnDocument =
                GetRepository<VotingHistory>()
                    .Get(
                        vh => vh.VotingEntityId == _userParticipatingEntity.Id && vh.RevisionVotingPeriodLink.Id == revisionVotingPeriodLink.Id)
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
                Name = revisionBeingVotedOn.DocumentName,
                MoveOrder = sectionUserCanVoteFrom.MovementOrder,
                SectionVotedTo = sectionVotedTo,
                DocumentTitle = revisionBeingVotedOn.Document.Title,
                TimeRemaining = revisionVotingPeriodLink.End.Subtract(DateTime.UtcNow),
                HasVotedOnBefore = latestVoteByUsersEntityOnDocument != null,
            };

            return data;
        }

        /// <summary>
        /// Convert a <see cref="Section"/> to a <see cref="MovementData"/>.
        /// </summary>
        /// <param name="move">The <see cref="Section"/> to convert to a <see cref="MovementData"/>.</param>
        /// <returns>Newly constructed <see cref="MovementData"/> object.</returns>
        private MovementData ConvertToMovementData(Section move)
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
        /// Convert the provided data structure to a <see cref="VoteResultsViewModel"/>.
        /// </summary>
        /// <param name="documentVotingLinkId">
        /// The Id of the <see cref="RevisionVotingPeriodLink"/> to populate the view model with.
        /// </param>
        /// <param name="votingEntities">The voting entities to populate the view model with. </param>
        /// <returns>Newly constructed view model.</returns>
        private VoteResultsViewModel ConvertToVoteResultsViewModel(
            int documentVotingLinkId,
            Dictionary<int, string> votingEntities)
        {
            VoteResultsViewModel result = new VoteResultsViewModel();
            var documentVotingLink =
                GetRepository<RevisionVotingPeriodLink>().Get(dv => dv.Id == documentVotingLinkId).First();

            result.DlcpNumber = documentVotingLink.Revision.DocumentName;
            result.DocId = documentVotingLink.Revision.Document.Id;
            result.VotingEntities = votingEntities;

            var entitiesFinalVoteAgainstCP =
                GetRepository<VotingHistory>().Get()
                    .Where(vote => vote.RevisionVotingPeriodLink.Id == documentVotingLink.Id)
                    .GroupBy(vote => vote.VotingEntityId)
                    .OrderBy(pair => pair.Key)
                    .Select(
                        pair => pair.OrderByDescending(vote => vote.VoteDate)
                            .FirstOrDefault());

            result.Votes = entitiesFinalVoteAgainstCP.ToDictionary(k => k.VotingEntityId, v => v.Section);

            var changeProposal = documentVotingLink.Revision.Document as ChangeProposal;

            if (changeProposal != null)
            {
                result.ChangeProposalSequenceNumber = changeProposal.SequenceNumber.Value;
                result.ConfigurationItemName = changeProposal.ConfigurationItem.Name;
                result.IsVotingExpiredPrematurely = documentVotingLink.End.Date < DateTime.UtcNow.Date
                    && documentVotingLink.End.Date < documentVotingLink.VotingPeriod.PeriodEnd.Date;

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
