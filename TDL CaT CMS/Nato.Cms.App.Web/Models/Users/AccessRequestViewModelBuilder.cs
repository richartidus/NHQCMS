using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Workflows.AccessRequests;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// Populates an <see cref="AccessRequestViewModel"/>.
    /// </summary>
    public class AccessRequestViewModelBuilder
    {
        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service to use when working with <see cref="SupportStaffService"/> entities.
        /// </summary>
        private readonly SupportStaffService _supportStaffService;

        /// <summary>
        /// Service to use when working with <see cref="MultinationalOrganisationService"/> entities.
        /// </summary>
        private readonly MultinationalOrganisationService _multinationalOrganisationService;

        /// <summary>
        /// View model being populated.
        /// </summary>
        private AccessRequestViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="permissionChecker">Permission Checker.</param>
        public AccessRequestViewModelBuilder(
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            PermissionChecker permissionChecker)
        {
            if (sharePointWebService == null)
            {
                throw new ArgumentNullException(nameof(sharePointWebService));
            }

            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _supportStaffService = new SupportStaffService(_unitOfWork, sharePointWebService, permissionChecker);
            _multinationalOrganisationService = new MultinationalOrganisationService(_unitOfWork, sharePointWebService, permissionChecker);
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel">View model to populate.</param>
        /// <returns>The current builder object.</returns>
        public AccessRequestViewModelBuilder SetViewModel(AccessRequestViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Populates properties on the provided <see cref="AccessRequestViewModel"/>.
        /// </summary>
        /// <returns>Populated view model.</returns>
        public AccessRequestViewModel Build()
        {
            Validate();

            PopulateSelectLists();

            return _viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException($"{nameof(SetViewModel)} not called or set to null.", nameof(SetViewModel));
            }
        }

        /// <summary>
        /// Populates the select list properties of the view model.
        /// </summary>
        private void PopulateSelectLists()
        {
            _viewModel.Groups = GetGroupSelectList();
            _viewModel.UserTypes = GetUserTypesSelectList();
            _viewModel.Titles = _unitOfWork.GetRepository<NatoRankTitle>().GetByRankOrTitle(RankTitle.Title).ToSelectList();
            _viewModel.Ranks = _unitOfWork.GetRepository<NatoRankTitle>().GetByRankOrTitle(RankTitle.Rank).ToSelectList();
            _viewModel.NatoGrades = _unitOfWork.GetRepository<NatoRankTitle>().GetByRankOrTitle(RankTitle.NatoGrade).ToSelectList();
            _viewModel.Countries = GetCountriesSelectList();
            _viewModel.OfficeSymbols = GetOfficeSymbolList();
            _viewModel.Organisations = GetOrganisationsSelectList();
            _viewModel.SupportStaffs = GetSupportStaffSelectList();
            _viewModel.MilitaryServices = GetMilitaryServiceSelectList();
            _viewModel.Nationalities = GetNationalitiesList();
            _viewModel.Delegations = GetNationalitiesList();
            _viewModel.MultinationalOrganisations = GetMultinationalOrganisations();
        }

        /// <summary>
        /// Gets a <see cref="SelectList"/> of <see cref="Group"/> that can be joined.
        /// </summary>
        /// <returns>List of joinable groups.</returns>
        private SelectList GetGroupSelectList()
        {
            return new SelectList(
                _unitOfWork.GetRepository<Group>().GetJoinable().OrderBy(group => group.Name),
                "Id",
                "Name");
        }

        /// <summary>
        /// Gets the initial page load select list for the <see cref="IAccessRequestViewModel.UserType"/> field.
        /// </summary>
        /// <returns>Populated select list for initial page load.</returns>
        /// <remarks>
        /// The select list is changed via JavaScript depending on selections the user makes.
        /// This method only returns the initial select list to show on page load.
        /// </remarks>
        private SelectList GetUserTypesSelectList()
        {
            var allowedRolesBuilder = new AllowedRolesBuilder(_unitOfWork);

            var allowedRoles = allowedRolesBuilder
                .SetAccessRequest(_viewModel)
                .Build();

            return WebEnumHelper.GetSelectListFromEnumList(allowedRoles);
        }

        /// <summary>
        /// Gets a <see cref="SelectList"/> of <see cref="Nation"/> for the address fields.
        /// </summary>
        /// <returns>List of nations for the Country part of an address.</returns>
        private SelectList GetCountriesSelectList()
        {
            return new SelectList(
                _unitOfWork.GetRepository<Nation>().Get().OrderBy(nation => nation.Name),
                "Id",
                "Name");
        }

        /// <summary>
        /// Gets an ordered list of NATO <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <returns>List of symbols ordered by alpha.</returns>
        private IEnumerable<DataSelectListItem> GetOfficeSymbolList()
        {
            return _unitOfWork.GetRepository<OfficeSymbol>()
                .Get()
                .OrderBy(officeSymbol => officeSymbol.Name)
                .Select(officeSymbol =>
                    new DataSelectListItem
                    {
                        Value = officeSymbol.Id.ToString(),
                        Text = officeSymbol.Name,
                        DataAttributes = GetOfficeSymbolDataAttributes(officeSymbol)
                    });
        }

        /// <summary>
        /// Gets the <see cref="DataSelectListItem.DataAttributes"/> property for a list of <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="officeSymbol">Symbol to populate from.</param>
        /// <returns>Populated dictionary to be assigned to property.</returns>
        private Dictionary<string, string> GetOfficeSymbolDataAttributes(OfficeSymbol officeSymbol)
        {
            var associatedOrganisationIds = new List<int>();
            associatedOrganisationIds.AddRange(officeSymbol.NatoAgencies.Select(natoAgency => natoAgency.Id));
            associatedOrganisationIds.AddRange(officeSymbol.NatoBodies.Select(natoBody => natoBody.Id));
            if (officeSymbol.IncludesNhqc3s)
            {
                associatedOrganisationIds.Add((int)NatoOrganisations.NHQC3S);
            }

            return new Dictionary<string, string>
            {
                { "Nato-Organisations", string.Join(";", associatedOrganisationIds) }
            };
        }

        /// <summary>
        /// Gets a select list of NATO agencies from the DB with the NHQC3S organisation added to it.
        /// </summary>
        /// <returns>List of NATO agencies.</returns>
        private SelectList GetOrganisationsSelectList()
        {
            var organisations = _unitOfWork.GetRepository<NatoAgency>().Get().ToList();

            var nhqc3sBody = new NatoBody("NHQC3S", (int)NatoOrganisations.NHQC3S);
            organisations.Add(new NatoAgency("NHQC3S", nhqc3sBody, (int)NatoOrganisations.NHQC3S));

            var natoBodies = _unitOfWork.GetRepository<NatoBody>().Get();
            foreach (var body in natoBodies)
            {
                organisations.Add(new NatoAgency(body.Name, body, body.Id));
            }

            organisations = organisations.OrderBy(natoBody => natoBody.Name).ToList();
            return new SelectList(organisations, "Id", "Name");
        }

        /// <summary>
        /// Get a select list of <see cref="SupportStaff"/> entities, that have a group association.
        /// </summary>
        /// <returns>A select list of <see cref="SupportStaff"/> entities, that have a group association.</returns>
        private SelectList GetSupportStaffSelectList()
        {
            return new SelectList(
                _supportStaffService.GetSupportStaffWithGroups().OrderBy(supportStaff => supportStaff.Name),
                "Id",
                "Name");
        }

        /// <summary>
        /// Get a select list of <see cref="MilitaryService"/> entities.
        /// </summary>
        /// <returns>A select list of <see cref="MilitaryService"/> entities.</returns>
        private SelectList GetMilitaryServiceSelectList()
        {
            return new SelectList(
                _unitOfWork.GetRepository<MilitaryService>().Get().OrderBy(service => service.Name),
                "Id",
                "Name");
        }

        /// <summary>
        /// Get a list for the Nationality field.
        /// </summary>
        /// <returns>A list for the Nationality field.</returns>
        private IEnumerable<DataSelectListItem> GetNationalitiesList()
        {
            var natoCommunity = _unitOfWork.GetRepository<Community>().GetNatoCommunity();
            return _unitOfWork.GetRepository<Nation>()
                .Get()
                .Select(nation => new DataSelectListItem
                {
                    Value = nation.Id.ToString(),
                    Text = nation.Name,
                    DataAttributes = new Dictionary<string, string> { { "NatoMember", natoCommunity.Nations.Contains(nation).ToString() } }
                })
                .OrderBy(nation => nation.Text);
        }

        /// <summary>
        /// Get a list for the <see cref="MultinationalOrganisation"/> field.
        /// </summary>
        /// <returns>A list for the <see cref="MultinationalOrganisation"/> field.</returns>
        private SelectList GetMultinationalOrganisations()
        {
            return new SelectList(
                _multinationalOrganisationService.GetAll(),
                nameof(MultinationalOrganisation.Id),
                nameof(MultinationalOrganisation.Name));
        }
    }
}
