using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Tests for the <see cref="UserDetailsValidator"/> class.
    /// </summary>
    [TestClass]
    public class UserDetailsValidatorTests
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
            var validator = new UserDetailsValidator(validModel, MockUnitOfWorkObject);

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
            var validator = new UserDetailsValidator(invalidModel, MockUnitOfWorkObject);

            var validationResult = validator.Validate();

            Assert.IsFalse(validationResult.IsValid);
            Assert.AreEqual(1, validationResult.GlobalErrors.Count);
            Assert.IsTrue(validationResult.GlobalErrors.Contains(UserDetailsValidator.ErrorAddressLineRequired));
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
            var validator = new UserDetailsValidator(invalidModel, MockUnitOfWorkObject);

            var validationResult = validator.Validate();

            Assert.IsTrue(validationResult.InvalidFields.ContainsValue(UserDetailsValidator.ErrorMilitaryServiceRequired));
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
            var validator = new UserDetailsValidator(invalidModel, MockUnitOfWorkObject);

            var validationResult = validator.Validate();

            Assert.IsTrue(validationResult.InvalidFields.ContainsValue(UserDetailsValidator.ErrorMilitaryServiceNotExist));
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
            var validator = new UserDetailsValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(UserDetailsValidator.ErrorTitleRequired));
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
            var validator = new UserDetailsValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(UserDetailsValidator.ErrorSubstatusRequired));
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
            var validator = new UserDetailsValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(UserDetailsValidator.ErrorSubstatusRequired));
        }

        /// <summary>
        /// Ensures a missing title when the sub status is Civilian marks model as invalid.
        /// </summary>
        [TestMethod]
        public void RequireTitleOnCivilianSubStatus_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Status = Statuses.NATO;
            invalidModel.NatoGradeId = NatoRankTitleModels.GetValidNatoGrade().Id;
            invalidModel.OfficeSymbolId = 1;
            invalidModel.OrganisationId = 1;
            invalidModel.SubStatus = SubStatuses.Civilian;
            invalidModel.TitleId = null;
            var validator = new UserDetailsValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(UserDetailsValidator.ErrorTitleRequired));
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
            var validator = new UserDetailsValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(UserDetailsValidator.ErrorRankRequired));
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
            var validator = new UserDetailsValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(UserDetailsValidator.ErrorSubstatusInvalid));
        }

        /// <summary>
        /// Ensures that organisation is required when a non-NATO status is chosen.
        /// </summary>
        [TestMethod]
        public void RequireOrganisationOnNonNato_Test()
        {
            var invalidModel = AccessRequestTestShared.GetSampleAccessRequest();
            invalidModel.Organisation = null;
            var validator = new UserDetailsValidator(invalidModel, MockUnitOfWorkObject);

            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.IsTrue(result.InvalidFields.ContainsValue(UserDetailsValidator.ErrorOrganisationRequired));
        }

        /// <summary>
        /// Ensures that validation fails if an invalid <see cref="IUserDetailsViewModel.OfficeSymbolId"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void Validate_InvalidOfficeSymbol_Fails()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.OrganisationId = (int)NatoOrganisationType.Other;
            accessRequest.OfficeSymbolId = 99999; // This ID should not exist.

            var validator = new UserDetailsValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.InvalidFields.Values, UserDetailsValidator.ErrorOfficeSymbolInvalid);
        }

        /// <summary>
        /// Ensures that validation succeeds if <see cref="IUserDetailsViewModel.OfficeSymbolId"/> is set
        /// to a valid value.
        /// </summary>
        [TestMethod]
        public void Validate_NatoRequestValidOfficeSymbol_Valid()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.NatoGradeId = NatoRankTitleModels.GetValidNatoGrade().Id;
            accessRequest.OrganisationId = NatoAgencyModels.GetValidNatoAgency().Id;
            accessRequest.OfficeSymbolId = OfficeSymbolModels.GetValidOfficeSymbol().Id;

            var validator = new UserDetailsValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsTrue(result.IsValid);
        }

        /// <summary>
        /// Ensures that validation fails if <see cref="IUserDetailsViewModel.Status"/> is set to NATO,
        /// <see cref="IUserDetailsViewModel.SubStatus"/> is set to Civilian and <see cref="IUserDetailsViewModel.NatoGradeId"/> is null.
        /// </summary>
        [TestMethod]
        public void Validate_NatoCivilianRequestMissingNatoGrade_Fails()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.NatoGradeId = null;

            var validator = new UserDetailsValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.InvalidFields.Values, UserDetailsValidator.ErrorNatoGradeRequired);
        }

        /// <summary>
        /// Ensures that validation does not occur on <see cref="IUserDetailsViewModel.NatoGradeId"/> if
        /// <see cref="IUserDetailsViewModel.Status"/> is set to NATO and <see cref="IUserDetailsViewModel.SubStatus"/> is not set to Civilian.
        /// </summary>
        [TestMethod]
        public void Validate_NatoNonCivilianRequest_IgnoresNatoGrade()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Military;
            accessRequest.NatoGradeId = null;

            var validator = new UserDetailsValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            CollectionAssert.DoesNotContain(result.InvalidFields.Values, UserDetailsValidator.ErrorNatoGradeRequired);
        }

        /// <summary>
        /// Ensures that validation fails if an invalid <see cref="IUserDetailsViewModel.NatoGradeId"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void Validate_InvalidNatoGrade_Fails()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.NatoGradeId = 99999; // This ID should not exist.

            var validator = new UserDetailsValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.InvalidFields.Values, UserDetailsValidator.ErrorNatoGradeInvalid);
        }

        /// <summary>
        /// Ensures that validation succeeds if <see cref="IUserDetailsViewModel.NatoGradeId"/> is set
        /// to a valid value.
        /// </summary>
        [TestMethod]
        public void Validate_NatoRequestValidNatoGrade_Valid()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.NatoGradeId = NatoRankTitleModels.GetValidNatoGrade().Id;
            accessRequest.OfficeSymbolId = OfficeSymbolModels.GetValidOfficeSymbol().Id;
            accessRequest.OrganisationId = NatoAgencyModels.GetValidNatoAgency().Id;

            var validator = new UserDetailsValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            Assert.IsTrue(result.IsValid);
        }

        /// <summary>
        /// Ensures that validation does not require <see cref="IUserDetailsViewModel.NatoGradeId"/> if
        /// <see cref="IUserDetailsViewModel.Status"/> is not set to NATO but <see cref="IUserDetailsViewModel.SubStatus"/> is set to Civilian.
        /// </summary>
        [TestMethod]
        public void Validate_NonNatoCivilianRequest_NatoGradeNotRequired()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.National;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.NatoGradeId = null;

            var validator = new UserDetailsValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            CollectionAssert.DoesNotContain(result.InvalidFields.Values, UserDetailsValidator.ErrorNatoGradeRequired);
        }

        /// <summary>
        /// Ensures that validation fails if <see cref="IUserDetailsViewModel.NatoGradeId"/> is set when
        /// <see cref="IUserDetailsViewModel.Status"/> is not set to NATO but <see cref="IUserDetailsViewModel.SubStatus"/> is set to Civilian.
        /// </summary>
        [TestMethod]
        public void Validate_NonNatoCivilianRequest_NatoGradeInvalid()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.National;
            accessRequest.SubStatus = SubStatuses.Civilian;
            accessRequest.NatoGradeId = NatoRankTitleModels.GetValidNatoGrade().Id;

            var validator = new UserDetailsValidator(accessRequest, MockUnitOfWorkObject);
            var result = validator.Validate();

            CollectionAssert.Contains(result.InvalidFields.Values, UserDetailsValidator.ErrorNatoGradeInvalid);
        }
    }
}
