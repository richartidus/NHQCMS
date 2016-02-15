using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for searching change proposals
    /// </summary>
    public class ProposalSearchController :
        SearchControllerBase<ChangeProposalSearchViewModel, ChangeProposalSearchHitViewModel, ChangeProposal>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="unitOfWork"></param>
        /// <param name="membershipService"></param>
        /// <param name="profileService"></param>
        public ProposalSearchController(
            ILogger logger, 
            UnitOfWork unitOfWork, 
            IMembershipService membershipService, 
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        protected override string MainSearchViewName
        {
            get { return "ChangeProposals"; }
        }

        protected override string ResultsParialViewName
        {
            get { return "_ChangeProposalResultsPartial"; }
        }

        /// <summary>
        /// Code executed before any public actions (in base class) to check permissions.
        /// </summary>
        /// <param name="groupId">The database ID of the group the search is for.</param>
        protected override void PermissionCheck(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            RequireCurrentUserHasGroupPermission(group, Permission.ChangeProposalSearch);
        }

        /// <summary>
        /// Returns editions for matching id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [RequireGroupPermission(Permission.ChangeProposalSearch, "id", GroupIdSource.ConfigurationItemId)]
        public JsonResult GetEditionsForConfigurationItem(int id)
        {
            var editions =
                GetRepository<ConfigurationItemEdition>()
                    .Get(ed => ed.ConfigurationItemId == id)
                    .OrderBy(ed => ed.StatusOrder);

            var dropDownData = editions.Select(ed => new { ed.Id, ed.Name });

            return Json(dropDownData, JsonRequestBehavior.AllowGet);
        }

        protected override void PopulateConcreteViewModelSpecificProperties()
        {
            ViewModel.ConfigurationItems = new SelectList(
                GetRepository<ConfigurationItem>().Get(c => c.Group.Id == Group.Id).OrderBy(c => c.CiOrder), 
                "Id", 
                "Name");
            ViewModel.Sections = new SelectList(
                GetRepository<Section>().Get().OrderBy(s => s.MovementOrder), 
                "Id", 
                "Name");
            ViewModel.ChangeProposalTypeId = GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType().Id;
        }

        /// <summary>
        /// Given a document, create a view model containing the information required on the Change Proposal search view.
        /// </summary>
        /// <param name="document">The Document to convert to a view model.</param>
        /// <returns>A view model for a Document, including the CP specific properties: Change Proposal Number and Section.</returns>
        protected override ChangeProposalSearchHitViewModel ConvertToSearchHitViewModel(ChangeProposal document)
        {
            var currentSection = document.CurrentSection();
            var latestRevision = document.GetLatestRevision();

            return new ChangeProposalSearchHitViewModel()
            {
                Id = document.Id, 
                ChangeProposalNumber = document.DocumentNumber, 
                Title = document.Title, 
                Section = currentSection != null ? currentSection.Name : "-", 
                DateSubmitted = latestRevision.ApprovedDate, 
                SubmittingNation = document.Originator.Abbreviation, 
                MeetingSubmittedAtId = latestRevision.Meeting.Id, 
                MeetingNumber = latestRevision.Meeting.Number, 
                Classification = latestRevision.Classification.Name
            };
        }

        /// <summary>
        /// Adds additional filter parameters to the specification builder specific to change proposals
        /// </summary>
        /// <param name="specificationBuilder"></param>
        protected override void AddConcreteSpecificationsToBuilder(
            SpecificationBuilder<ChangeProposal> specificationBuilder)
        {
            // TODO Determine which are SL, ML or CO proposals
            if (ViewModel.IncludeSingleDocuments == false)
            {
                specificationBuilder.AddAnd(cp => cp.ChangeProposalGroup != null);
            }

            if (ViewModel.IncludeMultiDocuments == false)
            {
                var mlGroupIds = GetRepository<MultiDocumentGroup>().Get().Select(mg => mg.Id);
                specificationBuilder.AddAnd(cp => !mlGroupIds.Contains(cp.ChangeProposalGroup.Id));
            }

            if (ViewModel.IncludeCompanionSetDocuments == false)
            {
                var coGroupIds = GetRepository<CompanionSetChangeProposalGroup>().Get().Select(cg => cg.Id);
                specificationBuilder.AddAnd(cp => !coGroupIds.Contains(cp.ChangeProposalGroup.Id));
            }

            if (ViewModel.ChangeProposalNumber != null)
            {
                specificationBuilder.AddAnd(
                    cp =>
                        cp.Number == ViewModel.ChangeProposalNumber ||
                        cp.ChangeProposalGroup.Number == ViewModel.ChangeProposalNumber
                    );
            }

            if (ViewModel.ConfigurationItemId != null)
            {
                specificationBuilder.AddAnd(cp => cp.ConfigurationItem.Id == ViewModel.ConfigurationItemId);
            }

            if (ViewModel.IncorporatedIn != null)
            {
                specificationBuilder.AddAnd(cp => cp.EditionIncorporatedIn.Id == ViewModel.IncorporatedIn);
            }

            if (ViewModel.SectionId != null)
            {
                specificationBuilder.AddAnd(
                    cp => cp.Movements.Where(m => m.Archived == false).OrderByDescending(m => m.MovedTime).
                        ThenByDescending(m => m.Section.MovementOrder).FirstOrDefault().Section.Id ==
                          ViewModel.SectionId);
            }
        }

        protected override IEnumerable<ChangeProposal> SortResults(IEnumerable<ChangeProposal> results)
        {
            return results.OrderBy(
                cp => cp.ChangeProposalGroup != null ? cp.ChangeProposalGroup.GetType().ToString() : string.Empty)
                .ThenByDescending(cp => cp.ChangeProposalGroup != null ? cp.ChangeProposalGroup.Number : 0)
                .ThenBy(cp => cp.ConfigurationItem.CiOrder)
                .ThenByDescending(cp => cp.Number);
        }

        /// <summary>
        /// Returns properties that should be eager loaded as part of the search
        /// </summary>
        /// <returns></returns>
        protected override string GetDocumentPropertiesToEagerLoad()
        {
            return "Movements,Revisions";
        }
    }
}
