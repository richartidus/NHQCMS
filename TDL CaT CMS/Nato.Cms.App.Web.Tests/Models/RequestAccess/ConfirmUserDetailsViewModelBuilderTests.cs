using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.RequestAccess;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Tests.Models.RequestAccess
{
    /// <summary>
    /// Tests for the <see cref="ConfirmUserDetailsViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class ConfirmUserDetailsViewModelBuilderTests
    {
        /// <summary>
        /// The builder to test.
        /// </summary>
        private ConfirmUserDetailsViewModelBuilder _builderToTest;

        /// <summary>
        /// Mock nation service for use in tests.
        /// </summary>
        private Mock<INationService> _mockNationService;

        /// <summary>
        /// Mock Rank / Title service for use in tests.
        /// </summary>
        private Mock<INatoRankTitleService> _mockNatoRankTitleService;

        /// <summary>
        /// Mock agency service for use in tests.
        /// </summary>
        private Mock<INatoAgencyService> _mockNatoAgencyService;

        /// <summary>
        /// Mock support staff service for use in tests.
        /// </summary>
        private Mock<ISupportStaffService> _mockSupportStaffService;

        /// <summary>
        /// Mock multinational organisation service for use in tests.
        /// </summary>
        private Mock<IMultinationalOrganisationService> _mockMultinationalOrganisationService;

        /// <summary>
        /// Mock nato body service for use in tests.
        /// </summary>
        private Mock<INatoBodyService> _mockNatoBodyService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            // Sample objects to return for the mock services.
            var sampleNation = new Nation("Test Nation", 1);
            var sampleNatoRankTitle = new NatoRankTitle("1st Lt", RankTitle.Rank, 1);
            var sampleNatoBody = new NatoBody("Test Nato Body", 1);
            var sampleNatoAgency = new NatoAgency("Test Nato Agency", sampleNatoBody, 1);
            var sampleSupportStaff = new SupportStaff("Test Support Staff", "TSS", 1);
            var sampleMultinationalOrganisation = new MultinationalOrganisation("Test Multinational Organisation", "TMO", 1);

            // Instantiating mock services.
            _mockNationService = new Mock<INationService>();
            _mockNatoRankTitleService = new Mock<INatoRankTitleService>();
            _mockNatoAgencyService = new Mock<INatoAgencyService>();
            _mockSupportStaffService = new Mock<ISupportStaffService>();
            _mockMultinationalOrganisationService = new Mock<IMultinationalOrganisationService>();
            _mockNatoBodyService = new Mock<INatoBodyService>();

            // Setting up Get() on mock services.
            _mockNationService.Setup(mock => mock.Get(It.IsAny<int>(), false)).Returns(sampleNation);
            _mockNatoRankTitleService.Setup(mock => mock.Get(It.IsAny<int>(), false)).Returns(sampleNatoRankTitle);
            _mockNatoAgencyService.Setup(mock => mock.Get(It.IsAny<int>(), false)).Returns(sampleNatoAgency);
            _mockSupportStaffService.Setup(mock => mock.Get(It.IsAny<int>(), false)).Returns(sampleSupportStaff);
            _mockMultinationalOrganisationService.Setup(mock => mock.Get(It.IsAny<int>(), false)).Returns(sampleMultinationalOrganisation);
            _mockNatoBodyService.Setup(mock => mock.Get(It.IsAny<int>(), false)).Returns(sampleNatoBody);

            // Instantiating the builder to test.
            _builderToTest = new ConfirmUserDetailsViewModelBuilder(
                _mockNationService.Object,
                _mockNatoRankTitleService.Object,
                _mockNatoAgencyService.Object,
                _mockSupportStaffService.Object,
                _mockMultinationalOrganisationService.Object,
                _mockNatoBodyService.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the builder and giving it a null <see cref="INationService"/>, It throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullNationService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new ConfirmUserDetailsViewModelBuilder(
                    null,
                    _mockNatoRankTitleService.Object,
                    _mockNatoAgencyService.Object,
                    _mockSupportStaffService.Object,
                    _mockMultinationalOrganisationService.Object,
                    _mockNatoBodyService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("nationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the builder and giving it a null <see cref="NatoRankTitleService"/>, It throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullNatoRankTitleService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new ConfirmUserDetailsViewModelBuilder(
                    _mockNationService.Object,
                    null,
                    _mockNatoAgencyService.Object,
                    _mockSupportStaffService.Object,
                    _mockMultinationalOrganisationService.Object,
                    _mockNatoBodyService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("natoRankTitleService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the builder and giving it a null <see cref="NatoAgencyService"/>, It throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullNatoAgencyService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new ConfirmUserDetailsViewModelBuilder(
                    _mockNationService.Object,
                    _mockNatoRankTitleService.Object,
                    null,
                    _mockSupportStaffService.Object,
                    _mockMultinationalOrganisationService.Object,
                    _mockNatoBodyService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("natoAgencyService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the builder and giving it a null <see cref="SupportStaffService"/>, It throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullSupportStaffService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new ConfirmUserDetailsViewModelBuilder(
                    _mockNationService.Object,
                    _mockNatoRankTitleService.Object,
                    _mockNatoAgencyService.Object,
                    null,
                    _mockMultinationalOrganisationService.Object,
                    _mockNatoBodyService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("supportStaffService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the builder and giving it a null <see cref="MultinationalOrganisationService"/>, It throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullMultinationalOrganisationService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new ConfirmUserDetailsViewModelBuilder(
                    _mockNationService.Object,
                    _mockNatoRankTitleService.Object,
                    _mockNatoAgencyService.Object,
                    _mockSupportStaffService.Object,
                    null,
                    _mockNatoBodyService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("multinationalOrganisationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the builder and giving it a null <see cref="NatoBodyService"/>, It throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullNatoBodyService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new ConfirmUserDetailsViewModelBuilder(
                    _mockNationService.Object,
                    _mockNatoRankTitleService.Object,
                    _mockNatoAgencyService.Object,
                    _mockSupportStaffService.Object,
                    _mockMultinationalOrganisationService.Object,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("natoBodyService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling build without setting the view model, it throws an <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingViewModel_ThrowsBuilderException()
        {
            try
            {
                var viewModel = _builderToTest
                    .Build();
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_accessRequestViewModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the builder builds and returns a valid view model.
        /// </summary>
        [TestMethod]
        public void Build_GivenValidViewModel_ReturnsBuiltModel()
        {
            var model = new AccessRequestViewModel()
            {
                GroupId = 1,
                Status = Statuses.National,
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmith@hq.nato.int",
                Reason = "New TDL CaT Recruitment",
                NationId = 1,
                OrganisationId = 1,
                TitleId = 1
            };

            var viewModel = _builderToTest
                .WithViewModel(model)
                .Build();

            Assert.AreEqual(model.Status, viewModel.Status);
            Assert.AreEqual(model.FirstName, viewModel.FirstName);
            Assert.AreEqual(model.LastName, viewModel.LastName);
            Assert.AreEqual(model.Email, viewModel.Email);
            Assert.AreEqual(model.Reason, viewModel.Reason);
        }

        /// <summary>
        /// Ensures that when given a null view model, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenNullViewModel_ThrowsBuilderException()
        {
            try
            {
                var viewModel = _builderToTest
                    .WithViewModel(null)
                    .Build();
                Assert.Fail($"{nameof(BuilderException)}, not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_accessRequestViewModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when given a view model where all the fields are null, it returns a built view model where all the fields are null.
        /// </summary>
        [TestMethod]
        public void Build_GivenViewModelWithNullFields_ReturnsViewModelWithNullFields()
        {
            var accessRequestViewModel = new AccessRequestViewModel();
            var viewModel = _builderToTest
                .WithViewModel(accessRequestViewModel)
                .Build();
            Assert.AreEqual(null, viewModel.Email);
            Assert.AreEqual(null, viewModel.FirstName);
            Assert.AreEqual(null, viewModel.LastName);
            Assert.AreEqual(string.Empty, viewModel.Nationality);
            Assert.AreEqual(string.Empty, viewModel.Organisation);
            Assert.AreEqual(null, viewModel.Reason);
            Assert.AreEqual((Statuses)0, viewModel.Status);
            Assert.AreEqual(string.Empty, viewModel.TitleOrRank);
        }

        /// <summary>
        /// Ensures that when given a view model with a nato organisation it returns a built view model with the nato organisation.
        /// </summary>
        [TestMethod]
        public void Build_GivenViewModelWithNatoOrganisation_ReturnsBuiltViewModel()
        {
            var model = new AccessRequestViewModel()
            {
                GroupId = 1,
                Status = Statuses.NATO,
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmith@hq.nato.int",
                Reason = "New TDL CaT Recruitment",
                NationId = 1,
                OrganisationId = -1,
                TitleId = 1
            };

            var viewModel = _builderToTest
                .WithViewModel(model)
                .Build();

            Assert.AreEqual(model.Status, viewModel.Status);
            Assert.AreEqual(model.FirstName, viewModel.FirstName);
            Assert.AreEqual(model.LastName, viewModel.LastName);
            Assert.AreEqual(model.Email, viewModel.Email);
            Assert.AreEqual(model.Reason, viewModel.Reason);
        }
    }
}
