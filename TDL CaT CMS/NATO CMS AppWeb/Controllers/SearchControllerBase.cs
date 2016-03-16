using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Base class from which document search controllers can inherit from
    /// </summary>
    public abstract class SearchControllerBase<TViewModel, TSearchHit, TDocument> : CmsController
        where TViewModel : SearchViewModelBase<TSearchHit>, new()
        where TDocument : Document
    {
        protected SearchControllerBase(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// <summary>
        /// Group the document search is being initiated for
        /// </summary>
        protected Group Group { get; private set; }

        /// <summary>
        /// The view model that will be returned
        /// </summary>
        protected TViewModel ViewModel { get; private set; }

        /// <summary>
        /// Name of the view returned by the controller
        /// </summary>
        protected abstract string MainSearchViewName { get; }

        /// <summary>
        /// Name of the partial view that will display the results
        /// </summary>
        protected abstract string ResultsParialViewName { get; }

        /// <summary>
        /// Method that runs before actions run.
        /// Should have permission attributes or code that checks the user has permission for the type of search.
        /// </summary>
        protected abstract void PermissionCheck(int groupId);

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult Search(int groupId)
        {
            PermissionCheck(groupId);

            SetGroup(groupId);
            BuildViewModel();
            return View(MainSearchViewName, ViewModel);
        }

        /// <summary>
        /// Sets the group propoerty of the object to the supplied id
        /// </summary>
        /// <param name="groupId"></param>
        private void SetGroup(int groupId)
        {
            Group = GetRepository<Group>().Get(groupId);
        }

        /// <summary>
        /// Builds the view model to be returned
        /// </summary>
        private void BuildViewModel()
        {
            ViewModel = new TViewModel { GroupId = Group.Id, GroupName = Group.Name, Results = new List<TSearchHit>() };
            PopulateSearchViewModelSelectLists();
            PopulateConcreteViewModelSpecificProperties();
        }

        /// <summary>
        /// Opportunity for inheritors of this class to populate properties specific to that controllers view model
        /// </summary>
        protected abstract void PopulateConcreteViewModelSpecificProperties();

        /// <summary>
        /// Opportunity for child classes to provide a list of properties of the document it wants to eager load
        /// </summary>
        /// <returns>Comma delimited list of properties to eager load</returns>
        protected abstract string GetDocumentPropertiesToEagerLoad();

        /// <summary>
        /// Convert the domain model returned in search to the view model for displaying
        /// </summary>
        /// <param name="documents"></param>
        /// <returns></returns>
        /// <remarks>Return string.empty if you don't wish to include any properties</remarks>
        protected abstract TSearchHit ConvertToSearchHitViewModel(TDocument document);

        /// <summary>
        /// Populates the select lists common to all search view models
        /// </summary>
        private void PopulateSearchViewModelSelectLists()
        {
            PopulateOriginatorSelectList();
            PopulateMeetingSelectList();
        }

        /// <summary>
        /// Populates the meeting select list
        /// </summary>
        private void PopulateMeetingSelectList()
        {
            var meetingHelper = new MeetingSelectListHelper(UnitOfWork);

            ViewModel.Meetings =
                new SelectList(
                    meetingHelper.GetMeetingsWithoutCutOffDate().Where(meeting => meeting.Group.Id == Group.Id),
                    "Id",
                    "Number");
        }

        /// <summary>
        /// Populates the originators select list
        /// </summary>
        private void PopulateOriginatorSelectList()
        {
            ViewModel.Originators =
                new SelectList(
                    GetRepository<DocumentOwner>().Get().OrderBy(o => o.GetType().Name).ThenBy(o => o.Name),
                    "Id",
                    "Name");
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public JsonResult GetResults(TViewModel criteria)
        {
            PermissionCheck(criteria.GroupId);

            ViewModel = criteria;
            SetGroup(criteria.GroupId);

            var specification = BuildSearchSpecificationFromViewModel();

            var retrievedDocuments = default(IEnumerable<TDocument>);

            var propertiesToEagerLoad = GetDocumentPropertiesToEagerLoad();
            if (propertiesToEagerLoad == string.Empty)
            {
                retrievedDocuments = GetRepository<TDocument>()
                    .GetPublished<TDocument>(Group, specification, noTracking: true);
            }
            else
            {
                retrievedDocuments = GetRepository<TDocument>()
                    .GetPublished<TDocument>(Group, specification, propertiesToEagerLoad, true);
            }

            retrievedDocuments = SortResults(retrievedDocuments);

            var results = retrievedDocuments.Select(ConvertToSearchHitViewModel);

            return Json(results);
        }

        /// <summary>
        /// Opportunity for the base class to sort the results retrieved before sending
        /// </summary>
        /// <param name="results"></param>
        protected abstract IEnumerable<TDocument> SortResults(IEnumerable<TDocument> results);

        /// <summary>
        /// Builds the specification from the view model
        /// </summary>
        /// <returns></returns>
        protected SpecificationBuilder<TDocument> BuildSearchSpecificationFromViewModel()
        {
            var specificationBuilder = new SpecificationBuilder<TDocument>();

            AddCommonSpecificationsToBuilder(specificationBuilder);
            AddConcreteSpecificationsToBuilder(specificationBuilder);

            return specificationBuilder;
        }

        /// <summary>
        /// Adds specification criteria common to all searches to the builder
        /// </summary>
        /// <param name="specificationBuilder"></param>
        private void AddCommonSpecificationsToBuilder(SpecificationBuilder<TDocument> specificationBuilder)
        {
            if (!string.IsNullOrEmpty(ViewModel.Title))
            {
                specificationBuilder.AddAnd(p => p.Title.ToLower().Contains(ViewModel.Title.ToLower()));
            }

            if (ViewModel.MeetingId != null)
            {
                specificationBuilder.AddAnd(
                    p => p.Revisions.FirstOrDefault(r => r.RevisionNumber == 0).Meeting.Id == ViewModel.MeetingId);
            }

            if (ViewModel.OriginatorId != null)
            {
                specificationBuilder.AddAnd(p => p.Originator.Id == ViewModel.OriginatorId);
            }
        }

        protected abstract void AddConcreteSpecificationsToBuilder(SpecificationBuilder<TDocument> specificationBuilder);
    }
}
