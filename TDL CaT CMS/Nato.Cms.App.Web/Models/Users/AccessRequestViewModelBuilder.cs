using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.SupportStaffServices;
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
        /// View model being populated.
        /// </summary>
        private AccessRequestViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public AccessRequestViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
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
            _viewModel.Titles = GetTitleOrRankSelectLists(RankTitle.Title);
            _viewModel.Ranks = GetTitleOrRankSelectLists(RankTitle.Rank);
            _viewModel.NatoGradesCivilian = GetTitleOrRankSelectLists(RankTitle.NatoGradeCivilian);
            _viewModel.Countries = GetCountriesSelectList();
            _viewModel.OfficeSymbols = GetOfficeSymbolSelectList();
            _viewModel.Organisations = GetOrganisationsSelectList();
            _viewModel.SupportStaffs = GetSupportStaffSelectList();
            _viewModel.MilitaryServices = GetMilitaryServiceSelectList();
            _viewModel.Nationalities = GetNationalitiesList();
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
        /// Gets the initial page load select list for the <see cref="IAccessRequest.UserType"/> field.
        /// </summary>
        /// <returns>Populated select list for initial page load.</returns>
        /// <remarks>
        /// The select list is changed via JavaScript depending on selections the user makes.
        /// This method only returns the initial select list to show on page load.
        /// </remarks>
        private SelectList GetUserTypesSelectList()
        {
            var allowedRolesBuilder = new AllowedRolesBuilder(
                _unitOfWork.GetRepository<Group>(),
                _unitOfWork.GetRepository<Nation>(),
                _unitOfWork.GetRepository<SupportStaff>());

            var allowedRoles = allowedRolesBuilder
                .SetAccessRequest(_viewModel)
                .Build();

            return WebEnumHelper.GetSelectListFromEnumList(allowedRoles);
        }

        /// <summary>
        /// Gets the correct select list for the <see cref="CommonUserViewModelProperties.Titles"/> or
        /// <see cref="CommonUserViewModelProperties.Ranks"/> properties.
        /// </summary>
        /// <param name="rankOrTitle">Whether select list is rank or title.</param>
        /// <returns>Filtered SelectList for property.</returns>
        private SelectList GetTitleOrRankSelectLists(RankTitle rankOrTitle)
        {
            return new SelectList(
                _unitOfWork.GetRepository<NatoRankTitle>().GetByRankOrTitle(rankOrTitle).OrderBy(title => title.Name),
                "Id",
                "Name");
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
        private SelectList GetOfficeSymbolSelectList()
        {
            return new SelectList(
                _unitOfWork.GetRepository<OfficeSymbol>().Get().OrderBy(officeSymbol => officeSymbol.Name),
                "Id",
                "Name");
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

            organisations = organisations.OrderBy(natoBody => natoBody.Name).ToList();
            return new SelectList(organisations, "Id", "Name");
        }

        /// <summary>
        /// Get a select list of <see cref="SupportStaff"/> entities, that have a group association.
        /// </summary>
        /// <returns>A select list of <see cref="SupportStaff"/> entities, that have a group association.</returns>
        private SelectList GetSupportStaffSelectList()
        {
            var supportStaffService = new SupportStaffService(_unitOfWork);
            return new SelectList(
                supportStaffService.GetSupportStaffWithGroups().OrderBy(supportStaff => supportStaff.Name),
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
    }
}
