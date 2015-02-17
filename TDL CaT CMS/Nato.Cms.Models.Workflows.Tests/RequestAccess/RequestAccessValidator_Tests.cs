using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Workflows.RequestAccess;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Models.Workflows.Tests.RequestAccess
{
    /// <summary>
    /// Tests for the RequestAccessValidator.
    /// </summary>
    [TestClass]
    public class RequestAccessValidator_Tests
    {
        /// <summary>
        /// Ensures no errors are set if a valid view model is passed.
        /// </summary>
        [TestMethod]
        public void ValidViewModel_Test()
        {
            var validModel = new RequestAccessViewModel
            {
                TitleId = 1,
                LastName = "Newman",
                FirstName = "Ben",
                NationId = 1,
                Status = User.Statuses.Industry,
                Organisation = "borwell Ltd.",
                Position = "Software Engineer",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                City = "Malvern",
                State = "Worcestershire",
                ZipCode = "WR14 3SZ",
                CountryId = 1,
                UserType = Account.Roles.User,
                GroupId = 1,
                Email = "Ben.Newman@borwell.com",
                Phone = "441684377980"
            };

            var validator = new RequestAccessValidator(validModel);
            var validationResult = validator.Validate();

            Assert.IsTrue(validationResult.IsValid);
            Assert.AreEqual(0, validationResult.GlobalErrors.Count);
            Assert.AreEqual(0, validationResult.InvalidFields.Count);
        }

        /// <summary>
        /// Ensures ValidateAddressLineFields returns an invalid result if no address line fields have been filled in.
        /// </summary>
        [TestMethod]
        public void InvalidAddressLine_Test()
        {
            var invalidModel = new RequestAccessViewModel
            {
                AddressLine1 = null,
                AddressLine2 = string.Empty,
                AddressLine3 = "    "
            };
            var validator = new RequestAccessValidator(invalidModel);

            var validationResult = validator.Validate();

            Assert.IsFalse(validationResult.IsValid);
            Assert.IsTrue(validationResult.GlobalErrors.Contains(RequestAccessValidator.ERROR_ADDRESS_LINE_REQUIRED));
        }
    }
}
