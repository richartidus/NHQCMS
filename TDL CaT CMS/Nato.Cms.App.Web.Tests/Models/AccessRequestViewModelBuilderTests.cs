using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Services.ListBuilderService;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models
{
    /// <summary>
    /// Unit tests for <see cref="AccessRequestViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class AccessRequestViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that the constructor throws if a null <see cref="UnitOfWork"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new AccessRequestViewModelBuilder(null, null, null,null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("sharePointWebService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> throws if
        /// <see cref="AccessRequestViewModelBuilder.SetViewModel"/> has not been called.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNotCalled_Throws()
        {
            var builder = GetBuilderWithMockedUnitOfWork();

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(AccessRequestViewModelBuilder.SetViewModel)));
            }
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> populates the
        /// <see cref="AccessRequestViewModel.Groups"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidBuilderState_PopulatesGroupSelectList()
        {
            var builder = GetBuilderWithMockedUnitOfWork();
            builder.SetViewModel(new AccessRequestViewModel());
            var viewModel = builder.Build();

            CollectionAssert.Contains(
                viewModel.Groups.Select(item => item.Value).ToList(),
                GroupModels.GetValidGroup().Id.ToString());
            CollectionAssert.Contains(
                viewModel.Groups.Select(selectListItem => selectListItem.Text).ToList(),
                GroupModels.GetValidGroup().Name);
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> populates the
        /// <see cref="AccessRequestViewModel.UserTypes"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidBuilderState_PopulatesUserTypesSelectList()
        {
            var builder = GetBuilderWithMockedUnitOfWork();
            builder.SetViewModel(new AccessRequestViewModel());
            var viewModel = builder.Build();

            Assert.IsNotNull(viewModel.UserTypes);
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> populates the
        /// <see cref="CommonUserViewModelProperties.Titles"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidBuilderState_PopulatesTitlesSelectList()
        {
            var builder = GetBuilderWithMockedUnitOfWork();
            builder.SetViewModel(new AccessRequestViewModel());
            var viewModel = builder.Build();

            CollectionAssert.Contains(
                viewModel.Titles.Select(item => item.Value).ToList(),
                NatoRankTitleModels.GetValidTitle().Id.ToString());
            CollectionAssert.Contains(
                viewModel.Titles.Select(selectListItem => selectListItem.Text).ToList(),
                NatoRankTitleModels.GetValidTitle().Name);

            // Assert there are no Ranks in Titles select list.
            CollectionAssert.DoesNotContain(
                viewModel.Titles.Select(item => item.Value).ToList(),
                NatoRankTitleModels.GetValidRank().Id.ToString());
            CollectionAssert.DoesNotContain(
                viewModel.Titles.Select(selectListItem => selectListItem.Text).ToList(),
                NatoRankTitleModels.GetValidRank().Name);
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> populates the
        /// <see cref="CommonUserViewModelProperties.Ranks"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidBuilderState_PopulatesRanksSelectList()
        {
            var builder = GetBuilderWithMockedUnitOfWork();
            builder.SetViewModel(new AccessRequestViewModel());
            var viewModel = builder.Build();

            CollectionAssert.Contains(
                viewModel.Ranks.Select(item => item.Value).ToList(),
                NatoRankTitleModels.GetValidRank().Id.ToString());
            CollectionAssert.Contains(
                viewModel.Ranks.Select(selectListItem => selectListItem.Text).ToList(),
                NatoRankTitleModels.GetValidRank().Name);

            // Assert there are no Titles in Ranks select list.
            CollectionAssert.DoesNotContain(
                viewModel.Ranks.Select(item => item.Value).ToList(),
                NatoRankTitleModels.GetValidTitle().Id.ToString());
            CollectionAssert.DoesNotContain(
                viewModel.Ranks.Select(selectListItem => selectListItem.Text).ToList(),
                NatoRankTitleModels.GetValidTitle().Name);
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> populates the
        /// <see cref="CommonUserViewModelProperties.Countries"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidBuilderState_PopulatesCountriesSelectList()
        {
            var builder = GetBuilderWithMockedUnitOfWork();
            builder.SetViewModel(new AccessRequestViewModel());
            var viewModel = builder.Build();

            CollectionAssert.Contains(
                viewModel.Countries.Select(item => item.Value).ToList(),
                NationModels.GetValidNation().Id.ToString());
            CollectionAssert.Contains(
                viewModel.Countries.Select(selectListItem => selectListItem.Text).ToList(),
                NationModels.GetValidNation().Name);
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> populates the
        /// <see cref="AccessRequestViewModel.OfficeSymbols"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidBuilderState_PopulatesOfficeSymbolsSelectList()
        {
            var builder = GetBuilderWithMockedUnitOfWork();
            builder.SetViewModel(new AccessRequestViewModel());
            var viewModel = builder.Build();

            // Ensure value is set to ID.
            CollectionAssert.Contains(
                viewModel.OfficeSymbols.Select(item => item.Value).ToList(),
                OfficeSymbolModels.GetValidOfficeSymbol().Id.ToString());

            // Ensure text is set to name.
            CollectionAssert.Contains(
                viewModel.OfficeSymbols.Select(selectListItem => selectListItem.Text).ToList(),
                OfficeSymbolModels.GetValidOfficeSymbol().Name);

            // Ensure HTML data attributes contains a list of associated agency IDs.
            var expectedDataAttribute = string.Join(";", OfficeSymbolModels.GetValidOfficeSymbol().NatoAgencies.Select(agency => agency.Id));
            Assert.IsTrue(viewModel.OfficeSymbols.Any(dataSelectListItem => dataSelectListItem.DataAttributes.ContainsKey("Nato-Organisations")));
            Assert.IsTrue(viewModel.OfficeSymbols.Any(dataSelectListItem => dataSelectListItem.DataAttributes.Values.Contains(expectedDataAttribute)));
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> populates the
        /// <see cref="AccessRequestViewModel.Organisations"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidBuilderState_PopulatesOrganisationsSelectList()
        {
            var builder = GetBuilderWithMockedUnitOfWork();
            builder.SetViewModel(new AccessRequestViewModel());
            var viewModel = builder.Build();

            CollectionAssert.Contains(
                viewModel.Organisations.Select(item => item.Value).ToList(),
                NatoAgencyModels.GetValidNatoAgency().Id.ToString());
            CollectionAssert.Contains(
                viewModel.Organisations.Select(selectListItem => selectListItem.Text).ToList(),
                NatoAgencyModels.GetValidNatoAgency().Name);

            // Builder should also add NHQC3S agency to list, assert it's there.
            CollectionAssert.Contains(
                viewModel.Organisations.Select(item => item.Value).ToList(),
                ((int)NatoOrganisations.NHQC3S).ToString());
            CollectionAssert.Contains(
                viewModel.Organisations.Select(selectListItem => selectListItem.Text).ToList(),
                NatoOrganisations.NHQC3S.ToString());
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> populates the
        /// <see cref="AccessRequestViewModel.SupportStaffs"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidBuilderState_PopulatesSupportStaffsSelectList()
        {
            var builder = GetBuilderWithMockedUnitOfWork();
            builder.SetViewModel(new AccessRequestViewModel());
            var viewModel = builder.Build();

            CollectionAssert.Contains(
                viewModel.SupportStaffs.Select(item => item.Value).ToList(),
                DocumentOwnerModels.GetValidSupportStaff().Id.ToString());
            CollectionAssert.Contains(
                viewModel.SupportStaffs.Select(selectListItem => selectListItem.Text).ToList(),
                DocumentOwnerModels.GetValidSupportStaff().Name);
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> populates the
        /// <see cref="CommonUserViewModelProperties.MilitaryServices"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidBuilderState_PopulatesMilitaryServicesSelectList()
        {
            var builder = GetBuilderWithMockedUnitOfWork();
            builder.SetViewModel(new AccessRequestViewModel());
            var viewModel = builder.Build();

            CollectionAssert.Contains(
                viewModel.MilitaryServices.Select(item => item.Value).ToList(),
                MilitaryServiceModel.GetValidMilitaryService(1).Id.ToString());
            CollectionAssert.Contains(
                viewModel.MilitaryServices.Select(selectListItem => selectListItem.Text).ToList(),
                MilitaryServiceModel.GetValidMilitaryService(1).Name);
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> populates the
        /// <see cref="AccessRequestViewModel.Nationalities"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidBuilderState_PopulatesNationalitiesList()
        {
            var builder = GetBuilderWithMockedUnitOfWork();
            builder.SetViewModel(new AccessRequestViewModel());
            var viewModel = builder.Build();

            CollectionAssert.Contains(
                viewModel.Nationalities.Select(item => item.Value).ToList(),
                NationModels.GetValidNation().Id.ToString());
            CollectionAssert.Contains(
                viewModel.Nationalities.Select(selectListItem => selectListItem.Text).ToList(),
                NationModels.GetValidNation().Name);
        }

        /// <summary>
        /// Creates a new instance of <see cref="AccessRequestViewModelBuilder"/> using a
        /// mocked <see cref="UnitOfWork"/>.
        /// </summary>
        /// <returns>Created builder.</returns>
        private static AccessRequestViewModelBuilder GetBuilderWithMockedUnitOfWork()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockGroupSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockSupportStaffSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoRankTitleSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockOfficeSymbolSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoAgencySetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockMilitaryServiceSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockCommunitySetup().Object);

            return new AccessRequestViewModelBuilder(mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>(), MockObject.Get<IListBuilderService>());
        }
    }
}
