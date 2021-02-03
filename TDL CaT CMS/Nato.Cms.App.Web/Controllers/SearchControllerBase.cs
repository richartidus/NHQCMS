using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Base class from which document search controllers can inherit from.
    /// </summary>
    /// <typeparam name="TViewModel">The view model type.</typeparam>
    /// <typeparam name="TSearchHit">The Search hit type.</typeparam>
    /// <typeparam name="TDocument">The Document type to search.</typeparam>
    public abstract class SearchControllerBase<TViewModel, TSearchHit, TDocument> : CmsController
        where TViewModel : SearchViewModelBase<TSearchHit>, new()
        where TDocument : Document
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SearchControllerBase{TViewModel, TSearchHit, TDocument}"/> class.
        /// </summary>
        /// <param name="logger">The logger to log exceptions.</param>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        protected SearchControllerBase(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Gets or sets the group the document search is being initiated for.
        /// </summary>
        protected Group Group { get; set; }

        /// <summary>
        /// Gets or sets the view model that will be returned.
        /// </summary>
        protected TViewModel ViewModel { get; set; }

        /// <summary>
        /// Gets the name of the view returned by the controller.
        /// </summary>
        protected abstract string MainSearchViewName { get; }

        /// <summary>
        /// Gets the name of the partial view that will display the results.
        /// </summary>
        protected abstract string ResultsPartialViewName { get; }

        /// <summary>
        /// Method for returning the main view.
        /// </summary>
        /// <param name="groupId">The Id of the group to perform permission checks and build the view model.</param>
        /// <returns>The main view.</returns>
        [GroupSideBar("groupId")]
        public ActionResult Search(int groupId)
        {
            PermissionCheck(groupId);

            BuildViewModel(groupId);
            return View(MainSearchViewName, ViewModel);
        }

        /// <summary>
        /// Method for getting the results of the search.
        /// </summary>
        /// <param name="criteria">The criteria to search for.</param>
        /// <returns>The search results of the search performed.</returns>
        public virtual JsonResult GetResults(TViewModel criteria)
        {
            PermissionCheck(criteria.GroupId);

            ViewModel = criteria;

            var allDocumentViewModel = ViewModel as AllDocumentSearchViewModel;

            var results = default(IEnumerable<TSearchHit>);

            if (allDocumentViewModel != null ? allDocumentViewModel.CurrentGroupOnly : true)
            {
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
                if (allDocumentViewModel.MeetingId != null)
                {
                    results = retrievedDocuments.Select(ConvertToSearchHitViewModel);

                    if (results as IEnumerable<DocumentSearchHitViewModel> != null)
                    {
                        var documentSearchHitViewModels = (IEnumerable<DocumentSearchHitViewModel>)results;
                        results = (IEnumerable<TSearchHit>)documentSearchHitViewModels
                            .Where(d => d.MeetingSubmittedAtId == allDocumentViewModel.MeetingId);
                    }
                }
                else
                {
                    results = retrievedDocuments.Select(ConvertToSearchHitViewModel);
                }
            }
            else
            {
                var currentUser = GetCurrentUser();
                var groups = currentUser.GetActiveGroups();

                foreach (var group in groups)
                {
                    var specification = BuildSearchSpecificationFromViewModel();

                    var retrievedDocuments = default(IEnumerable<TDocument>);

                    var propertiesToEagerLoad = GetDocumentPropertiesToEagerLoad();
                    if (propertiesToEagerLoad == string.Empty)
                    {
                        retrievedDocuments = GetRepository<TDocument>()
                            .GetPublished<TDocument>(group, specification, noTracking: true);
                    }
                    else
                    {
                        retrievedDocuments = GetRepository<TDocument>()
                            .GetPublished<TDocument>(group, specification, propertiesToEagerLoad, true);
                    }

                    retrievedDocuments = SortResults(retrievedDocuments);

                    if (allDocumentViewModel.MeetingId != null)
                    {
                        results = retrievedDocuments.Select(ConvertToSearchHitViewModel);

                        if (results as IEnumerable<DocumentSearchHitViewModel> != null)
                        {
                            var documentSearchHitViewModels = (IEnumerable<DocumentSearchHitViewModel>)results;
                            results = results.Concat((IEnumerable<TSearchHit>)documentSearchHitViewModels
                                .Where(d => d.MeetingSubmittedAtId == allDocumentViewModel.MeetingId));
                        }
                    }
                    else
                    {
                        results = results.Concat(retrievedDocuments.Select(ConvertToSearchHitViewModel));
                    }
                }
            }

            return Json(results);
        }

        ///// <summary>
        ///// Method for getting the results of the search.
        ///// </summary>
        ///// <param name="criteria">The criteria to search for.</param>
        ///// <returns>The search results of the search performed.</returns>
        //public virtual JsonResult GetResults1(TViewModel criteria)
        //{
        //    PermissionCheck(criteria.GroupId);

        //    ViewModel = criteria;
        //    SetGroup(criteria);

        //    var specification = BuildSearchSpecificationFromViewModel();

        //    var retrievedDocuments = default(IEnumerable<TDocument>);

        //    var propertiesToEagerLoad = GetDocumentPropertiesToEagerLoad();
        //    if (propertiesToEagerLoad == string.Empty)
        //    {
        //        retrievedDocuments = GetRepository<TDocument>()
        //            .GetPublished<TDocument>(Group, specification, noTracking: true);
        //    }
        //    else
        //    {
        //        retrievedDocuments = GetRepository<TDocument>()
        //            .GetPublished<TDocument>(Group, specification, propertiesToEagerLoad, true);
        //    }

        //    retrievedDocuments = SortResults(retrievedDocuments);

        //    var results = retrievedDocuments.Select(ConvertToSearchHitViewModel);

        //    return Json(results);
        //}

        /// <summary>
        /// Sets the group propoerty of the object to the supplied view model.
        /// </summary>
        /// <param name="viewModel">The view model used to construct the query.</param>
        protected virtual void SetGroup(TViewModel viewModel)
        {
            Group = GetRepository<Group>().Get(viewModel.GroupId);
        }

        /// <summary>
        /// Opportunity for inheritors of this class to populate properties specific to that controllers view model.
        /// </summary>
        protected abstract void PopulateConcreteViewModelSpecificProperties();

        /// <summary>
        /// Opportunity for child classes to provide a list of properties of the document it wants to eager load.
        /// </summary>
        /// <returns>Comma delimited list of properties to eager load.</returns>
        protected abstract string GetDocumentPropertiesToEagerLoad();

        /// <summary>
        /// Convert the domain model returned in search to the view model for displaying.
        /// </summary>
        /// <param name="document">The document type to convert.</param>
        /// <returns>Search hit view model.</returns>
        /// <remarks>Return string.empty if you don't wish to include any properties.</remarks>
        protected abstract TSearchHit ConvertToSearchHitViewModel(TDocument document);

        /// <summary>
        /// Opportunity for the base class to sort the results retrieved before sending.
        /// </summary>
        /// <param name="results">The results to sort.</param>
        /// <returns>Sorted documents.</returns>
        protected abstract IEnumerable<TDocument> SortResults(IEnumerable<TDocument> results);

        /// <summary>
        /// Method that runs before actions run.
        /// Should have permission attributes or code that checks the user has permission for the type of search.
        /// </summary>
        /// <param name="groupId">The Id of the group to perform the permission check.</param>
        protected abstract void PermissionCheck(int groupId);

        /// <summary>
        /// Builds the specification from the view model.
        /// </summary>
        /// <returns>A built search specification.</returns>
        protected SpecificationBuilder<TDocument> BuildSearchSpecificationFromViewModel()
        {
            var specificationBuilder = new SpecificationBuilder<TDocument>();

            AddCommonSpecificationsToBuilder(specificationBuilder);
            AddConcreteSpecificationsToBuilder(specificationBuilder);

            return specificationBuilder;
        }

        /// <summary>
        /// Method for adding concrete specifications to the builder.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add concrete specifications to.</param>
        protected abstract void AddConcreteSpecificationsToBuilder(SpecificationBuilder<TDocument> specificationBuilder);

        /// <summary>
        /// Builds the view model to be returned.
        /// </summary>
        /// <param name="groupId">The Id of the group to build the view model with.</param>
        private void BuildViewModel(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            ViewModel = new TViewModel { GroupId = group.Id, GroupName = group.Name, Results = new List<TSearchHit>() };
            PopulateSearchViewModelSelectLists();
            PopulateConcreteViewModelSpecificProperties();
        }

        /// <summary>
        /// Populates the originators select list.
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
        /// Populates the select lists common to all search view models.
        /// </summary>
        private void PopulateSearchViewModelSelectLists()
        {
            PopulateOriginatorSelectList();
            PopulateMeetingSelectList();
        }

        /// <summary>
        /// Populates the meeting select list.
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
        /// Adds specification criteria common to all searches to the builder.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add common specifications to.</param>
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
