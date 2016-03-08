using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Tests for the AccessRequestValidator.
    /// </summary>
    [TestClass]
    public class AccessRequestValidator_Tests
    {
        /// <summary>
        /// Mock unit of work
        /// </summary>
        private Mock<UnitOfWork> m_UnitOfWorkMocker { get; set; }

        /// <summary>
        /// Mocked unit of work
        /// </summary>
        private UnitOfWork m_UnitOfWorkMock
        {
            get { return m_UnitOfWorkMocker.Object; }
        }

        /// <summary>
        /// Initializes items needed by all tests
        /// </summary>
        [TestInitialize]
        public void TestInitalise()
        {
            m_UnitOfWorkMocker = UnitOfWorkMocker.MockUnitOfWork();
            m_UnitOfWorkMocker.RegisterMockRepository<User>(UnitOfWorkMocker.MockUserSetup().Object);
            m_UnitOfWorkMocker.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
        }

        /// <summary>
        /// Ensures no errors are set if a valid view model is passed.
        /// </summary>
        [TestMethod]
        public void ValidViewModel_Test()
        {
            var validModel = AccessRequestTestShared.GetSampleAccessRequest();
            var validator = new AccessRequestValidator(validModel, m_UnitOfWorkMock);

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
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var validationResult = validator.Validate();

            Assert.IsFalse(validationResult.IsValid);
            Assert.AreEqual(1, validationResult.GlobalErrors.Count);
            Assert.IsTrue(validationResult.GlobalErrors.Contains(AccessRequestValidator.ERROR_ADDRESS_LINE_REQUIRED));
        }

        /// <summary>
        /// Ensures that if an invalid Status is passed the model is made invalid.
        /// </summary>
        [TestMethod]
        public void InvalidStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = (User.Statuses)9999;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_STATUS_INVALID));
        }

        /// <summary>
        /// Ensures a missing title when the Industry status is chosen marks model as invalid.
        /// </summary>
        [TestMethod]
        public void RequireTitleOnIndustry_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = User.Statuses.Industry;
            invalidModel.TitleId = null;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_TITLE_REQUIRED));
        }

        /// <summary>
        /// Ensures that sub status is required when status is set to NATO.
        /// </summary>
        [TestMethod]
        public void RequireSubStatusOnNato_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = User.Statuses.NATO;
            invalidModel.OrganisationId = 1;
            invalidModel.SubStatus = null;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_SUBSTATUS_REQUIRED));
        }

        /// <summary>
        /// Ensures that sub status is required when status is set to National.
        /// </summary>
        [TestMethod]
        public void RequireSubStatusOnNational_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = User.Statuses.National;
            invalidModel.SubStatus = null;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_SUBSTATUS_REQUIRED));
        }

        /// <summary>
        /// Ensures a missing title when the sub status is Civilian marks model as invalid.
        /// </summary>
        [TestMethod]
        public void RequireTitleOnCivilianSubStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = User.Statuses.NATO;
            invalidModel.OrganisationId = 1;
            invalidModel.SubStatus = User.SubStatuses.Civilian;
            invalidModel.TitleId = null;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_TITLE_REQUIRED));
        }

        /// <summary>
        /// Ensures a missing rank when the sub status is Civilian marks model as invalid.
        /// </summary>
        [TestMethod]
        public void RequireRankOnMilitarySubStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = User.Statuses.NATO;
            invalidModel.OrganisationId = 1;
            invalidModel.SubStatus = User.SubStatuses.Military;
            invalidModel.RankId = null;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_RANK_REQUIRED));
        }

        /// <summary>
        /// Ensures that if an invalid Status is passed it throws an exception.
        /// </summary>
        [TestMethod]
        public void InvalidSubStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = User.Statuses.NATO;
            invalidModel.SubStatus = (User.SubStatuses)3;
            invalidModel.OrganisationId = 1;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_SUBSTATUS_INVALID));
        }

        /// <summary>
        /// Ensures that organisation is required when a non-NATO status is chosen.
        /// </summary>
        [TestMethod]
        public void RequireOrganisationOnNonNato_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Organisation = null;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_ORGANISATION_REQUIRED));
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
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(2, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_GROUP_REQUIRED));
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_USERTYPE_REQUIRED));
        }

        /// <summary>
        /// Ensures that a NATO Organisation is selected if the NATO status is chosen.
        /// </summary>
        [TestMethod]
        public void RequireNatoOrganisationOnNatoStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = User.Statuses.NATO;
            invalidModel.SubStatus = User.SubStatuses.Civilian;
            invalidModel.OrganisationId = null;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_NATOORGANISATION_REQUIRED));
        }

        /// <summary>
        /// Ensures that a support staff group has been chosen if NATO Organisation is NHQC3S.
        /// </summary>
        [TestMethod]
        public void RequireSupportStaffOnNhqc3s_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = User.Statuses.NATO;
            invalidModel.SubStatus = User.SubStatuses.Civilian;
            invalidModel.OrganisationId = (int)User.NatoOrganisations.NHQC3S;
            invalidModel.AssociatedBodyId = null;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_SUPPORTSTAFF_REQUIRED));
        }

        /// <summary>
        /// Ensures group and user type are required when a non-NHQC3S NATO organisation is chosen.
        /// </summary>
        [TestMethod]
        public void RequireGroupUserTypeOnNonNhqc3s_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = User.Statuses.NATO;
            invalidModel.SubStatus = User.SubStatuses.Civilian;
            invalidModel.OrganisationId = 1;
            invalidModel.GroupId = null;
            invalidModel.UserType = null;
            var validator = new AccessRequestValidator(invalidModel, m_UnitOfWorkMock);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(2, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_GROUP_REQUIRED));
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_USERTYPE_REQUIRED));
        }

        /// <summary>
        /// Ensure that an access request which uses an existing email address fails validation
        /// </summary>
        [TestMethod]
        public void AccessRequestValidator_Validate_DuplicateEmailAddressFailsValidation()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Email = "foo.bar@borwell.com";

            var validator = new AccessRequestValidator(accessRequest, m_UnitOfWorkMock);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_EMAIL_ALREADY_TAKEN));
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
            m_UnitOfWorkMocker.Setup(unitOfWork => unitOfWork.GetRepository<Nation>().Get(It.IsAny<int>())).Returns(nation);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = User.Statuses.NATO;
            accessRequest.Email = "foo.bar@borwell.com";

            var validator = new AccessRequestValidator(accessRequest, m_UnitOfWorkMock);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_NON_NATO_NATIONALITY));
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

            m_UnitOfWorkMocker.Setup(unitOfWork => unitOfWork.GetRepository<Nation>().Get(It.IsAny<int>())).Returns(nation);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = User.Statuses.NATO;
            accessRequest.Email = "foo.bar@borwell.com";

            var validator = new AccessRequestValidator(accessRequest, m_UnitOfWorkMock);
            var result = validator.Validate();

            Assert.IsFalse(result.InvalidFields.ContainsValue(AccessRequestValidator.ERROR_NON_NATO_NATIONALITY));
        }
    }
}
