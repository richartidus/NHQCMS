using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for document search views
    /// </summary>
    public class SearchController : Controller
    {

        private RepositoryFacade m_facade;


        public SearchController(RepositoryFacade facade)
        {
            m_facade = facade;
        }


        /// <summary>
        /// Returns view for searching a groups change proposals
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult ChangeProposals(int groupId)
        {
            return View();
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

        /// <summary>
        /// Builds the view model to return
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        private PaperSearchViewModel BuildViewModel(int groupId)
        {
            var group = m_facade.GroupRepository.Get(groupId);
            
            var viewModel = new PaperSearchViewModel()
            {
                GroupId = @group.Id,
                GroupName = @group.Name
            };

            var papers = m_facade.DocumentRepository.GetPublished<Paper>(@group);            
            
            var results = papers.Select
                (ConvertToViewModel
                ).OrderBy(p => p.Title);

            viewModel.Originators = new SelectList(m_facade.DocumentOwnerRepository.Get<DocumentOwner>().OrderBy(o=>o.GetType().Name).ThenBy(o=>o.Name),"Id","Name");
            viewModel.Meetings =
                new SelectList(m_facade.MeetingRepository.Get(m => m.Group.Id == groupId).OrderByDescending(m => m.End), "Id",
                    "Number");
            
            viewModel.Results = results;
            return viewModel;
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
                SubmittingNation = paper.Originator.Abbreviation
            };
        }
    }
}