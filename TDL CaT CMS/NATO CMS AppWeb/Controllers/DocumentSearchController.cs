using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for searching of documents
    /// </summary>
    public class DocumentSearchController : SearchControllerBase<PaperSearchViewModel, PaperSearchHitViewModel, Paper>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Logger the controller will use.</param>
        /// <param name="unitOfWork">Unit of work controller will use</param>
        /// <param name="membershipService">Membership service the controller will use.</param>
        /// <param name="profileService">Profile service the controller will use.</param>
        public DocumentSearchController(
            ILogger logger, 
            UnitOfWork unitOfWork, 
            IMembershipService membershipService, 
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        protected override string MainSearchViewName
        {
            get { return "Papers"; }
        }

        protected override string ResultsParialViewName
        {
            get { return "_PaperResultsPartial"; }
        }

        [GroupSideBar("id", GroupIdSource.GroupId)]
        public ViewResult NHQC3SSearch(int id)
        {
            var imsDocuments = GetRepository<ImsDocument>().Get().Where(ims => ims.GetPublishedRevisions().Any());

            return View(imsDocuments);
        }

        /// <summary>
        /// Code executed before any public actions (in base class) to check permissions.
        /// </summary>
        /// <param name="groupId">The database ID of the group the search is for.</param>
        protected override void PermissionCheck(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            RequireCurrentUserHasGroupPermission(group, Permission.DocumentsSearch);
        }

        protected override void PopulateConcreteViewModelSpecificProperties()
        {
            PopulateDocumentTypesSelectList();
        }

        /// <summary>
        /// Populates the document types select list
        /// </summary>
        private void PopulateDocumentTypesSelectList()
        {
            ViewModel.Types =
                new SelectList(
                    GetRepository<DocumentType>().Get().Where(t => t.GetType() == typeof(PaperDocumentType)), 
                    "Id", 
                    "Name");
        }

        /// <summary>
        /// Converts paper domain model into paper search view model
        /// </summary>
        /// <param name="paper"></param>
        /// <returns></returns>
        protected override PaperSearchHitViewModel ConvertToSearchHitViewModel(Paper paper)
        {
            return new PaperSearchHitViewModel()
            {
                Id = paper.Id, 
                DocumentNumber = paper.DocumentNumber, 
                DateSubmitted =
                    paper.GetLatestRevision().ApprovedDate != null
                        ? paper.GetLatestRevision().ApprovedDate.Value.Date
                        : DateTime.MinValue, 
                DocumentType = paper.Type.Name, 
                MeetingNumber = paper.GetLatestRevision().Meeting.Number, 
                MeetingSubmittedAtId = paper.GetLatestRevision().Meeting.Id, 
                SubmittingNation = paper.Originator.Abbreviation, 
                Classification = paper.GetLatestRevision().Classification.Name
            };
        }

        /// <summary>
        /// Builds specification to search for papers in database
        /// </summary>
        protected override void AddConcreteSpecificationsToBuilder(SpecificationBuilder<Paper> specificationBuilder)
        {
            if (ViewModel.TypeId != null)
            {
                specificationBuilder.AddAnd(p => p.Type.Id == ViewModel.TypeId);
            }
        }

        protected override IEnumerable<Paper> SortResults(IEnumerable<Paper> results)
        {
            return results;
        }

        /// <summary>
        /// Returns properties that should be eager loaded as part of the search
        /// </summary>
        /// <returns></returns>
        protected override string GetDocumentPropertiesToEagerLoad()
        {
            return "Revisions";
        }
    }
}
