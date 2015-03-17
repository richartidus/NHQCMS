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
            var group = m_facade.GroupRepository.Get(groupId);
            var viewModel = new PaperSearchViewModel()
            {
                GroupId = group.Id,
                GroupName = group.Name
            };

            var papers = m_facade.DocumentRepository.Get<Paper>();


            var results = papers.Where(m => m.GetPublishedRevisions().Any()).Select
            (paper =>
                new PaperSearchHitViewModel()
                {
                    Id = paper.Id,
                    Title = paper.Title,
                    DateSubmitted = paper.GetLatestRevision().AcceptedDate != null ? paper.GetLatestRevision().AcceptedDate.Value.Date : DateTime.MinValue,
                    DocumentType = paper.Type.Name,
                    MeetingSubmitted = paper.GetLatestRevision().Meeting.Number.ToString(),
                    MeetingSubmittedId = paper.GetLatestRevision().Meeting.Id,
                    SubmittingNation = paper.Originator.Abbreviation
                }
            );

            viewModel.Results = results.OrderBy(p =>p.Title);

            return View(viewModel);
        }
    }
}