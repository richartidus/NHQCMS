using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Tests for <see cref="AccessRequestValidator"/>.
    /// </summary>
    [TestClass]
    public class AccessRequestValidatorTests
    {
        /// <summary>
        /// List of Nation entities which are to be returned by <see cref="UnitOfWork"/> interaction.
        /// </summary>
        private List<Nation> _nationRepoEntities;

        /// <summary>
        /// List of Group entities which are to be returned by <see cref="UnitOfWork"/> interaction.
        /// </summary>
        private List<Group> _groupRepoEntities;

        /// <summary>
        /// List of Account entities which are to be returned by <see cref="UnitOfWork"/> interaction.
        /// </summary>
        private List<Account> _accountRepoEntities;

        /// <summary>
        /// Gets or sets the mock of the mocked <see cref="UnitOfWork"/>.
        /// </summary>
        private Mock<UnitOfWork> MockUnitOfWork { get; set; }

        /// <summary>
        /// Gets the object of the mocked <see cref="UnitOfWork"/>.
        /// </summary>
        private UnitOfWork MockUnitOfWorkObject => MockUnitOfWork.Object;

        /// <summary>
        /// Initializes items needed by all tests.
        /// </summary>
        [TestInitialize]
        public void TestInitalise()
        {
            MockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            MockUnitOfWork.RegisterMockRepository<User>(UnitOfWorkMocker.MockUserSetup().Object);
            MockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoRankTitleSetup().Object);
            MockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            MockUnitOfWork.RegisterMockRepository(GetMockMilitaryServiceRepo().Object);
            MockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockOfficeSymbolSetup().Object);
            _nationRepoEntities = new List<Nation>();
            _accountRepoEntities = new List<Account>();
            _groupRepoEntities = new List<Group>();
        }

        /// <summary>
        /// Return a new <see cref="MilitaryService"/> repository with test data.
        /// </summary>
        /// <returns>New <see cref="MilitaryService"/> repository with test data.</returns>
        private Mock<GenericRepository<MilitaryService>> GetMockMilitaryServiceRepo()
        {
            var militaryServices = new List<MilitaryService>()
            {
                new MilitaryService("Test Service One", "TA", 1),
                new MilitaryService("Test Service Two", "TB", 2),
                new MilitaryService("Test Service Three", "TC", 3)
            };
            var repo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<MilitaryService>, MilitaryService>(militaryServices);

            return repo;
        }

        /// <summary>
        /// Ensures no errors are set if a valid view model is passed.
        /// </summary>
        [TestMethod]
        public void ValidViewModel_Test()
        {
            var validModel = AccessRequestTestShared.GetSampleAccessRequest();
            var validator = new AccessRequestValidator(validModel, MockUnitOfWorkObject);

            var validationResult = validator.Validate();

            Assert.IsTrue(validationResult.IsValid);
            Assert.AreEqual(0, validationResult.GlobalErrors.Count);
            Assert.AreEqual(0, validationResult.InvalidFields.Count);
        }

        /// <summary>
        /// Ensures invalid addresses return an invalid result.
        /// </summary>
        [TestMethod]
        public void InvalidAddressLine_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.AddressLine1 = null;
            invalidModel.AddressLine2 = string.Empty;
            invalidModel.AddressLine3 = "    ";
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var validationResult = validator.Validate();

            Assert.IsFalse(validationResult.IsValid);
            Assert.AreEqual(1, validationResult.GlobalErrors.Count);
            Assert.IsTrue(validationResult.GlobalErrors.Contains(AccessRequestValidator.ErrorAddressLineRequired));
        }

        /// <summary>
        /// Ensures a null Military Service returns an invalid result.
        /// </summary>
        [TestMethod]
        public void NullMilitaryService_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.MilitaryServiceId = null;
            invalidModel.SubStatus = SubStatuses.Military;
            invalidModel.Status = Statuses.National;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var validationResult = validator.Validate();

            Assert.IsTrue(validationResult.InvalidFields.ContainsValue(AccessRequestValidator.ErrorMilitaryServiceRequired));
        }

        /// <summary>
        /// Ensures requesting a military service that does not exist returns an invalid result.
        /// </summary>
        [TestMethod]
        public void NotExistMilitaryService_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.MilitaryServiceId = 66;
            invalidModel.SubStatus = SubStatuses.Military;
            invalidModel.Status = Statuses.National;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var validationResult = validator.Validate();

            Assert.IsTrue(validationResult.InvalidFields.ContainsValue(AccessRequestValidator.ErrorMilitaryServiceNotExist));
        }

        /// <summary>
        /// Ensures that if an invalid Status is passed the model is made invalid.
        /// </summary>
        [TestMethod]
        public void InvalidStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = (Statuses)9999;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorStatusInvalid));
        }

        /// <summary>
        /// Ensures a missing title when the Industry status is chosen marks model as invalid.
        /// </summary>
        [TestMethod]
        public void RequireTitleOnIndustry_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.Industry;
            invalidModel.TitleId = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorTitleRequired));
        }

        /// <summary>
        /// Ensures that sub status is required when status is set to NATO.
        /// </summary>
        [TestMethod]
        public void RequireSubStatusOnNato_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.OfficeSymbolId = 1;
            invalidModel.OrganisationId = 1;
            invalidModel.SubStatus = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorSubstatusRequired));
        }

        /// <summary>
        /// Ensures that sub status is required when status is set to National.
        /// </summary>
        [TestMethod]
        public void RequireSubStatusOnNational_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.National;
            invalidModel.SubStatus = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorSubstatusRequired));
        }

        /// <summary>
        /// Ensures a missing title when the sub status is Civilian marks model as invalid.
        /// </summary>
        [TestMethod]
        public void RequireTitleOnCivilianSubStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.NatoGradeCivilianId = NatoRankTitleModels.GetValidNatoGradeCivilian().Id;
            invalidModel.OfficeSymbolId = 1;
            invalidModel.OrganisationId = 1;
            invalidModel.SubStatus = SubStatuses.Civilian;
            invalidModel.TitleId = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorTitleRequired));
        }

        /// <summary>
        /// Ensures a missing rank when the sub status is Civilian marks model as invalid.
        /// </summary>
        [TestMethod]
        public void RequireRankOnMilitarySubStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.OfficeSymbolId = 1;
            invalidModel.OrganisationId = 1;
            invalidModel.SubStatus = SubStatuses.Military;
            invalidModel.MilitaryServiceId = 1;
            invalidModel.RankId = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorRankRequired));
        }

        /// <summary>
        /// Ensures that if an invalid Status is passed it throws an exception.
        /// </summary>
        [TestMethod]
        public void InvalidSubStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.SubStatus = (SubStatuses)3;
            invalidModel.OfficeSymbolId = 1;
            invalidModel.OrganisationId = 1;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorSubstatusInvalid));
        }

        /// <summary>
        /// Ensures that organisation is required when a non-NATO status is chosen.
        /// </summary>
        [TestMethod]
        public void RequireOrganisationOnNonNato_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Organisation = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorOrganisationRequired));
        }

        /// <summary>
        /// Ensures group and user type are required when a non-NATO status is chosen.
        /// </summary>
        [TestMethod]
        public void RequireGroupUserTypeOnNonNato_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.GroupId = null;
            invalidModel.UserType = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(2, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorGroupRequired));
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorUserTypeRequired));
        }

        /// <summary>
        /// Ensures that a NATO Organisation is selected if the NATO status is chosen.
        /// </summary>
        [TestMethod]
        public void RequireNatoOrganisationOnNatoStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.SubStatus = SubStatuses.Civilian;
            invalidModel.NatoGradeCivilianId = NatoRankTitleModels.GetValidNatoGradeCivilian().Id;
            invalidModel.OfficeSymbolId = 1;
            invalidModel.OrganisationId = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorNatoOrganisationRequired));
        }

        /// <summary>
        /// Ensures that a support staff group has been chosen if NATO Organisation is NHQC3S.
        /// </summary>
        [TestMethod]
        public void RequireSupportStaffOnNhqc3s_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.SubStatus = SubStatuses.Civilian;
            invalidModel.NatoGradeCivilianId = NatoRankTitleModels.GetValidNatoGradeCivilian().Id;
            invalidModel.OfficeSymbolId = 1;
            invalidModel.OrganisationId = (int)NatoOrganisations.NHQC3S;
            invalidModel.AssociatedBodyId = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorSupportStaffRequired));
        }

        /// <summary>
        /// Ensures that a User Type is required when the NHQC3S Organisation is selected.
        /// </summary>
        [TestMethod]
        public void RequireUserTypeOnNhqc3sOrganisation_Test()
        {
            var supportStaff = new SupportStaff("Test Support Staff", 1);
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.SubStatus = SubStatuses.Civilian;
            invalidModel.OrganisationId = (int)NatoOrganisations.NHQC3S;
            invalidModel.AssociatedBodyId = supportStaff.Id;
            invalidModel.UserType = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorNHQ3CSUserTypeRequired));
        }

        /// <summary>
        /// Ensures that a User Type must either be a Group Manager or a User when selecting
        /// NHQ3CS within the NATO Organisation.
        /// </summary>
        [TestMethod]
        public void RequireUserIsEitherGroupManagerOrUserOnNhqc3sOrganisation_Test()
        {
            var supportStaff = new SupportStaff("Test Support Staff", 1);
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.SubStatus = SubStatuses.Civilian;
            invalidModel.OrganisationId = (int)NatoOrganisations.NHQC3S;
            invalidModel.AssociatedBodyId = supportStaff.Id;
            invalidModel.UserType = Role.Industry;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorNHQ3CSIncorrectUserType));
        }

        /// <summary>
        /// Ensure that when the NHQC3S Support Staff does not have a group manager in its associated group,
        /// the user must become a group manager.
        /// </summary>
        [TestMethod]
        public void RequireUserIsGroupManagerWhenNHQC3SSupportStaffGroupDoesNotHaveManager_Test()
        {
            var supportStaff = new SupportStaff("Test Support Staff", 1);
            var groups = new List<Group>()
            {
                GroupModels.GetValidCapabilityTeam()
            };

            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(groups);
            MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<SupportStaff>().Get(It.IsAny<int>()))
                .Returns(supportStaff);
            MockUnitOfWork.RegisterMockRepository(groupRepo.Object);

            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.SubStatus = SubStatuses.Civilian;
            invalidModel.OrganisationId = (int)NatoOrganisations.NHQC3S;
            invalidModel.AssociatedBodyId = supportStaff.Id;
            invalidModel.UserType = Role.NatoUser;

            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorNHQ3CSIncorrectUserType));
        }

        /// <summary>
        /// Ensures group and user type are required when a non-NHQC3S NATO organisation is chosen.
        /// </summary>
        [TestMethod]
        public void RequireGroupUserTypeOnNonNhqc3s_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.SubStatus = SubStatuses.Civilian;
            invalidModel.NatoGradeCivilianId = NatoRankTitleModels.GetValidNatoGradeCivilian().Id;
            invalidModel.OfficeSymbolId = 1;
            invalidModel.OrganisationId = 1;
            invalidModel.GroupId = null;
            invalidModel.UserType = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(2, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorGroupRequired));
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorUserTypeRequired));
        }

        /// <summary>
        /// Ensure that an access request which uses an existing email address fails validation.
        /// </summary>
        [TestMethod]
        public void AccessRequestValidator_Validate_DuplicateEmailAddressFailsValidation()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Email = "foo.bar@borwell.com";

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorEmailAlreadyTaken));
        }

        /// <summary>
        /// Ensure that an access request which requests access to a group that does not have any users (excluding a
        /// group manager), provides an error if the user does not choose <see cref="Role.NatoHeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void Validate_GivenIncorrectUserTypeForNonNhqc3sThatHasNoUsers_ReturnsError()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.OrganisationId = 4;
            accessRequest.GroupId = 1;
            accessRequest.UserType = Role.NatoUser;
            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorIncorrectUserType));
        }

        /// <summary>
        /// Ensure that an access request which requests access to a group that does not have any users (excluding
        /// a group manager), does not provide an error if the user chooses <see cref="Role.NatoHeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void Validate_GivenCorrectUserTypeForNonNhqc3sThatHasNoUsers_DoesNotReturnError()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.OrganisationId = 4;
            accessRequest.GroupId = 1;
            accessRequest.UserType = Role.NatoHeadOfDelegation;
            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorIncorrectUserType));
        }

        /// <summary>
        /// Ensure that an access request which requests access to a group that has users, provides an
        /// error if the user attempts to choose a role other than <see cref="Role.NatoHeadOfDelegation"/> or
        /// <see cref="Role.NatoUser"/>.
        /// </summary>
        [TestMethod]
        public void Validate_GivenIncorrectUserTypeForNonNhqc3sThatHasUsers_ReturnsError()
        {
            _groupRepoEntities.Add(new NhqGroup("Example Group", 1));
            _nationRepoEntities.Add(new Nation("Test Nation", 1));
            var user = new User(1) { Nationality = _nationRepoEntities.First() };
            var account = new Account(1)
            {
                Group = _groupRepoEntities.First(),
                Status = Account.AccountStatus.Activated,
                Role = Role.NatoUser,
                User = user
            };
            _accountRepoEntities.Add(account);

            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(_groupRepoEntities);
            var nationRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(_nationRepoEntities);
            var accountRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(_accountRepoEntities);

            MockUnitOfWork.RegisterMockRepository(nationRepo.Object);
            MockUnitOfWork.RegisterMockRepository(groupRepo.Object);
            MockUnitOfWork.RegisterMockRepository(accountRepo.Object);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.OrganisationId = 3;
            accessRequest.GroupId = 1;
            accessRequest.UserType = Role.GroupManager;
            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorIncorrectUserType));
        }

        /// <summary>
        /// Ensure that attempting to request access to a NATO body without having a NATO <see cref="Community"/> within
        /// the <see cref="Nation.Communities"/> list provides a model error.
        /// </summary>
        [TestMethod]
        public void AccessRequestValidator_ValidateNatoRequest_NationalityDoesNotContainNatoCommunity()
        {
            var nation = new Nation("Test Nation")
            {
                Communities = new List<Community>()
                {
                    new Community("Test Community", "TC")
                }
            };
            MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Nation>().Get(It.IsAny<int>())).Returns(nation);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.Email = "foo.bar@borwell.com";

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorNonNatoCommunity));
        }

        /// <summary>
        /// Ensure that attempting to request access to a NATO body whilst having a NATO <see cref="Community"/> within
        /// the <see cref="Nation.Communities"/> list does not provide a model error.
        /// </summary>
        [TestMethod]
        public void AccessRequestValidator_ValidateNatoRequest_NationalityDoesContainNatoCommunity()
        {
            var nation = new Nation("Test Nation")
            {
                Communities = new List<Community>()
                {
                    new Community("Test Community", "TC"),
                    new Community("Test Community 2", "TC2") { IsNatoCommunity = true }
                }
            };

            MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Nation>().Get(It.IsAny<int>())).Returns(nation);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.Email = "foo.bar@borwell.com";

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsFalse(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorNonNatoCommunity));
        }

        /// <summary>
        /// Ensures that validation fails if <see cref="IAccessRequest.Status"/> is set to NATO
        /// and <see cref="IAccessRequest.OfficeSymbolId"/> is null.
        /// </summary>
        [TestMethod]
        public void Validate_NatoRequestMissingOfficeSymbol_Fails()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.OfficeSymbolId = null;

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.InvalidFields.Values, AccessRequestValidator.ErrorOfficeSymbolRequired);
        }

        /// <summary>
        /// Ensures that validation does not occur on <see cref="IAccessRequest.OfficeSymbolId"/> if
        /// <see cref="IAccessRequest.Status"/> is not set to NATO.
        /// </summary>
        [TestMethod]
        public void Validate_NonNatoRequest_IgnoresOfficeSymbol()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.Industry;
            accessRequest.OfficeSymbolId = null;

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            CollectionAssert.DoesNotContain(result.InvalidFields.Values, AccessRequestValidator.ErrorOfficeSymbolRequired);
        }

        /// <summary>
        /// Ensures that validation fails if an invalid <see cref="IAccessRequest.OfficeSymbolId"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void Validate_InvalidOfficeSymbol_Fails()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.OrganisationId = (int)NatoOrganisations.Other;
            accessRequest.OfficeSymbolId = 99999; // This ID should not exist.

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.InvalidFields.Values, AccessRequestValidator.ErrorOfficeSymbolInvalid);
        }

        /// <summary>
        /// Ensures that validation succeeds if <see cref="IAccessRequest.OfficeSymbolId"/> is set
        /// to a valid value.
        /// </summary>
        [TestMethod]
        public void Validate_NatoRequestValidOfficeSymbol_Valid()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.NatoGradeCivilianId = NatoRankTitleModels.GetValidNatoGradeCivilian().Id;
            accessRequest.OrganisationId = (int)NatoOrganisations.Other;
            accessRequest.OfficeSymbolId = OfficeSymbolModels.GetValidOfficeSymbol().Id;

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsTrue(result.IsValid);
        }

        /// <summary>
        /// Ensures that validation fails if <see cref="IAccessRequest.Status"/> is set to NATO,
        /// <see cref="IAccessRequest.SubStatus"/> is set to Civilian and <see cref="IAccessRequest.NatoGradeCivilianId"/> is null.
        /// </summary>
        [TestMethod]
        public void Validate_NatoCivilianRequestMissingNatoGrade_Fails()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.NatoGradeCivilianId = null;

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.InvalidFields.Values, AccessRequestValidator.ErrorNatoGradeRequired);
        }

        /// <summary>
        /// Ensures that validation does not occur on <see cref="IAccessRequest.NatoGradeCivilianId"/> if
        /// <see cref="IAccessRequest.Status"/> is not set to NATO and / or <see cref="IAccessRequest.SubStatus"/> is not set to Civilian.
        /// </summary>
        [TestMethod]
        public void Validate_NonNatoCivilianRequest_IgnoresNatoGrade()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Military;
            accessRequest.NatoGradeCivilianId = null;

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            CollectionAssert.DoesNotContain(result.InvalidFields.Values, AccessRequestValidator.ErrorNatoGradeRequired);
        }

        /// <summary>
        /// Ensures that validation fails if an invalid <see cref="IAccessRequest.NatoGradeCivilianId"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void Validate_InvalidNatoGrade_Fails()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.NatoGradeCivilianId = 99999; // This ID should not exist.

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.InvalidFields.Values, AccessRequestValidator.ErrorNatoGradeInvalid);
        }

        /// <summary>
        /// Ensures that validation succeeds if <see cref="IAccessRequest.NatoGradeCivilianId"/> is set
        /// to a valid value.
        /// </summary>
        [TestMethod]
        public void Validate_NatoRequestValidNatoGrade_Valid()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.NatoGradeCivilianId = NatoRankTitleModels.GetValidNatoGradeCivilian().Id;
            accessRequest.OfficeSymbolId = OfficeSymbolModels.GetValidOfficeSymbol().Id;
            accessRequest.OrganisationId = (int)NatoOrganisations.Other;

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsTrue(result.IsValid);
        }
    }
}
