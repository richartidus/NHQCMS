using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for document search views
    /// </summary>
    public class SearchController : CmsController
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the </param>
        public SearchController(UnitOfWork unitOfWork):base(unitOfWork)
        {
            
        }

        /// <summary>
        /// Returns view for searching a groups change proposals
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult ChangeProposals(int groupId)
        {
            var viewModel = new ChangeProposalSearchViewModel();
            var group = GetRepository<Group>().Get(groupId);

            viewModel.GroupName = group.Name;
            viewModel.GroupId = group.Id;

            PopulateSearchViewModelSelectLists(groupId,viewModel);

            viewModel.ConfigurationItems = new SelectList(
                GetRepository<ConfigurationItem>().Get(c => c.Group.Id == groupId).OrderBy(c => c.CiOrder),"Id","Name");
            viewModel.Sections = new SelectList(GetRepository<Movement>().Get().OrderBy(s=>s.MovementOrder),"Id","Name");

            var groupChangeProposals = GetRepository<ChangeProposal>().GetPublished(group);

            var results = groupChangeProposals.Select(cp => new ChangeProposalSearchHitViewModel()
            {
                Id = cp.Id,
                ChangeProposalNumber = cp.DocumentNumber,
                Title = cp.Title,
            });

            viewModel.Results = results;

            
            return View(viewModel);
        }

        /// <summary>
        /// Searches system for 
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public PartialViewResult SearchProposals(ChangeProposalSearchViewModel criteria)
        {
            var group = GetRepository<Group>().Get(criteria.GroupId);
            var groupChangeProposals = GetRepository<ChangeProposal>().GetPublished(group);

            //var results = groupChangeProposals.Select(cp => new ChangeProposalSearchHitViewModel()
            //{
            //    Id = cp.Id,
            //    Title = cp.Title,
            //});

            var results = new List<ChangeProposalSearchHitViewModel>();

            
            return PartialView("_ChangeProposalResultsPartial",results);
        }

        /// <summary>
        /// Returns editions for matching id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public JsonResult GetEditionsForConfigurationItem(int id)
        {
            var editions =
                GetRepository<ConfigurationItemEdition>()
                    .Get(ed => ed.ConfigurationItemId == id)
                    .OrderBy(ed => ed.StatusOrder);

            var dropDownData = editions.Select(ed => new {ed.Id, ed.Name});

            return Json(dropDownData,JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns a view for searching a groups papers
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult Papers(int groupId)
        {
            var viewModel = BuildViewModel(groupId);
            return View(viewModel);
        }

        public PartialViewResult SearchPapers(PaperSearchViewModel criteria)
        {
            //build query
            var group = GetRepository<Group>().Get(criteria.GroupId);
            var groupPapers =   GetRepository<Paper>().GetPublished<Paper>(group);
            var specification = BuildSearchSpecificationFromCriteria(criteria);
            var results = groupPapers.Where(specification.Predicate.Compile()).Select(ConvertToViewModel);
            return PartialView("_PaperResultsPartial",results);
        }


        /// <summary>
        /// Builds specification for searching for documents
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        private Specification<Paper> BuildSearchSpecificationFromCriteria(PaperSearchViewModel criteria)
        {
            var specificationBuilder = new SpecificationBuilder<Paper>();

            if (!string.IsNullOrEmpty(criteria.Title))
            {
                specificationBuilder.AddAnd(p => p.Title.ToLower().Contains(criteria.Title.ToLower()));
            }
            if (criteria.MeetingId != null)
            {
                specificationBuilder.AddAnd(p => p.GetPublishedRevisions().Any(r => r.Meeting.Id == criteria.MeetingId));
            }
            if (criteria.OriginatorId != null)
            {
                specificationBuilder.AddAnd(p => p.Originator.Id == criteria.OriginatorId);
            }
            if (criteria.TypeId != null)
            {
                specificationBuilder.AddAnd(p => p.Type.Id == criteria.TypeId);
            }

            var specification = specificationBuilder.ToSpecification();
            return specification;
        }

        /// <summary>
        /// Builds the view model to return
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        private PaperSearchViewModel BuildViewModel(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            
            var viewModel = new PaperSearchViewModel()
            {
                GroupId = @group.Id,
                GroupName = @group.Name
            };

            var papers = GetRepository<Paper>().GetPublished<Paper>(@group);            
            
            var results = papers.Select
                (ConvertToViewModel
                ).OrderBy(p => p.Title);

            PopulateSearchViewModelSelectLists(groupId, viewModel);
            PopulateDocumentTypesSelectList(viewModel);
            
            viewModel.Results = results;
            return viewModel;
        }

        private void PopulateSearchViewModelSelectLists<TSearchHitViewModel>(int groupId, SearchViewModelBase<TSearchHitViewModel> viewModel)
        {
            PopulateOriginatorSelectList(viewModel);
            PopulateMeetingSelectList(groupId, viewModel);
        }

        private void PopulateDocumentTypesSelectList(PaperSearchViewModel viewModel)
        {
            viewModel.Types =
                new SelectList(GetRepository<DocumentType>().Get().Where(t => t.GetType() == typeof (PaperDocumentType)), "Id",
                    "Name");
        }

        private void PopulateMeetingSelectList<TSearchHitViewModel>(int groupId, SearchViewModelBase<TSearchHitViewModel> viewModel)
        {
            viewModel.Meetings =
                new SelectList(GetRepository<Meeting>().Get(m => m.Group.Id == groupId).OrderByDescending(m => m.End), "Id",
                    "Number");
        }

        private void PopulateOriginatorSelectList<TSearchHitViewModel>(SearchViewModelBase<TSearchHitViewModel> viewModel)
        {
            viewModel.Originators =
                new SelectList(GetRepository<DocumentOwner>().Get().OrderBy(o => o.GetType().Name).ThenBy(o => o.Name), "Id",
                    "Name");
        }

        /// <summary>
        /// Converts paper domain model into paper search view model
        /// </summary>
        /// <param name="paper"></param>
        /// <returns></returns>
        private static PaperSearchHitViewModel ConvertToViewModel(Paper paper)
        {
            return new PaperSearchHitViewModel()
            {
                Id = paper.Id,
                Title = paper.Title,
                DateSubmitted = paper.GetLatestRevision().ApprovedDate != null ? paper.GetLatestRevision().ApprovedDate.Value.Date : DateTime.MinValue,
                DocumentType = paper.Type.Name,
                MeetingSubmitted = paper.GetLatestRevision().Meeting.Number.ToString(),
                MeetingSubmittedId = paper.GetLatestRevision().Meeting.Id,
                SubmittingNation = paper.Originator.Abbreviation,
                Classification = paper.GetLatestRevision().Classification.Name
                
            };
        }
    }
}