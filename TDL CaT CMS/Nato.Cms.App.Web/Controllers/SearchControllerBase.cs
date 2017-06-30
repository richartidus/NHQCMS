using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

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
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Group the document search is being initiated for
        /// </summary>
        protected Group Group { get; set; }

        /// <summary>
        /// The view model that will be returned
        /// </summary>
        protected TViewModel ViewModel { get; set; }

        /// <summary>
        /// Name of the view returned by the controller
        /// </summary>
        protected abstract string MainSearchViewName { get; }

        /// <summary>
        /// Name of the partial view that will display the results
        /// </summary>
        protected abstract string ResultsParialViewName { get; }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult Search(int groupId)
        {
            PermissionCheck(groupId);

            BuildViewModel(groupId);
            return View(MainSearchViewName, ViewModel);
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public virtual JsonResult GetResults(TViewModel criteria)
        {
            PermissionCheck(criteria.GroupId);

            ViewModel = criteria;
            SetGroup(criteria);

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
        /// Sets the group propoerty of the object to the supplied view model.
        /// </summary>
        /// <param name="viewModel">The view model used to construct the query.</param>
        protected virtual void SetGroup(TViewModel viewModel)
        {
            Group = GetRepository<Group>().Get(viewModel.GroupId);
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
        /// <param name="document"></param>
        /// <returns></returns>
        /// <remarks>Return string.empty if you don't wish to include any properties</remarks>
        protected abstract TSearchHit ConvertToSearchHitViewModel(TDocument document);

        /// <summary>
        /// Opportunity for the base class to sort the results retrieved before sending
        /// </summary>
        /// <param name="results"></param>
        protected abstract IEnumerable<TDocument> SortResults(IEnumerable<TDocument> results);

        /// <summary>
        /// Method that runs before actions run.
        /// Should have permission attributes or code that checks the user has permission for the type of search.
        /// </summary>
        protected abstract void PermissionCheck(int groupId);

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

        protected abstract void AddConcreteSpecificationsToBuilder(SpecificationBuilder<TDocument> specificationBuilder);

        /// <summary>
        /// Builds the view model to be returned
        /// </summary>
        private void BuildViewModel(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            ViewModel = new TViewModel { GroupId = group.Id, GroupName = group.Name, Results = new List<TSearchHit>() };
            PopulateSearchViewModelSelectLists();
            PopulateConcreteViewModelSpecificProperties();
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
            var group = GetRepository<Group>().Get(ViewModel.GroupId);
            ViewModel.Meetings =
                new SelectList(
                    group.GetAllOpenAndClosedMeetings(),
                    "Id",
                    "Number");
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
    }
}
