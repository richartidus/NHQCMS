using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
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
            MockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockUserSetup().Object);
            MockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockGroupSetup().Object);
            MockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoRankTitleSetup().Object);
            MockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            MockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockMilitaryServiceSetup().Object);
            MockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockOfficeSymbolSetup().Object);
            MockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoAgencySetup().Object);
        }

        /// <summary>
        /// Ensures no errors are set if a valid view model is passed.
        /// </summary>
        [TestMethod]
        public void ValidViewModel_Test()
        {
            var validModel = AccessRequestTestShared.GetSampleAccessRequest();
            var validator = new AccessRequestValidator(validModel, MockUnitOfWorkObject, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

            var validationResult = validator.Validate();

            Assert.IsTrue(validationResult.IsValid);
            Assert.AreEqual(0, validationResult.GlobalErrors.Count);
            Assert.AreEqual(0, validationResult.InvalidFields.Count);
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
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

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
            invalidModel.NatoGradeId = NatoRankTitleModels.GetValidNatoGrade().Id;
            invalidModel.OrganisationId = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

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
            invalidModel.NatoGradeId = NatoRankTitleModels.GetValidNatoGrade().Id;
            invalidModel.OrganisationId = (int)NatoOrganisations.NHQC3S;
            invalidModel.AssociatedBodyId = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(2, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorSupportStaffRequired));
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
            invalidModel.NatoGradeId = NatoRankTitleModels.GetValidNatoGrade().Id;
            invalidModel.OfficeSymbolId = 1;
            invalidModel.OrganisationId = 1;
            invalidModel.GroupId = null;
            invalidModel.UserType = null;
            var validator = new AccessRequestValidator(invalidModel, MockUnitOfWorkObject, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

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

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorEmailAlreadyTaken));
        }

        /// <summary>
        /// Ensure that an access request which requests access to a group that has users, provides an
        /// error if the user attempts to choose a role other than <see cref="AccountRole.HeadOfDelegation"/> or
        /// <see cref="AccountRole.User"/>.
        /// </summary>
        [TestMethod]
        public void Validate_GivenIncorrectUserTypeForNonNhqc3sThatHasUsers_ReturnsError()
        {
            var sampleGroup = GroupModels.GetValidGroup();
            var sampleNation = NationModels.GetValidNation();
            var sampleUser = UserModels.GetValidUser();
            sampleUser.Nationality = sampleNation;
            var sampleAccount = AccountModels.GetValidAccount(AccountRole.User);
            sampleAccount.Group = sampleGroup;

            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { sampleGroup });
            var nationRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(
                new[] { sampleNation });
            var accountRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(
                new[] { sampleAccount });

            MockUnitOfWork.RegisterMockRepository(nationRepo.Object);
            MockUnitOfWork.RegisterMockRepository(groupRepo.Object);
            MockUnitOfWork.RegisterMockRepository(accountRepo.Object);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.OrganisationId = 3;
            accessRequest.GroupId = 1;
            accessRequest.UserType = AccountRole.GroupManager;
            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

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

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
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

            var validator = new AccessRequestValidator(accessRequest, MockUnitOfWorkObject, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            var result = validator.Validate();

            Assert.IsFalse(result.InvalidFields.ContainsValue(AccessRequestValidator.ErrorNonNatoCommunity));
        }
    }
}
