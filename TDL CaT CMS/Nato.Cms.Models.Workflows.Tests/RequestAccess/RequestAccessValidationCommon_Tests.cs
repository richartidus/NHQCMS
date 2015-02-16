using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Workflows.RequestAccess;
using Nato.Cms.App.Web.Models;

namespace Nato.Cms.Models.Workflows.Tests.RequestAccess
{
    /// <summary>
    /// Tests for the RequestAccessValidationCommon class.
    /// </summary>
    [TestClass]
    public class RequestAccessValidationCommon_Tests
    {
        /// <summary>
        /// Ensures no errors are set if at least one address line is passed to the ValidateAddressLineFields method.
        /// </summary>
        [TestMethod]
        public void ValidateAddress_ValidData_Test()
        {
            var validModels = new[] {
                new RequestAccessViewModel
                {
                    AddressLine1 = "Unit 32"
                },
                new RequestAccessViewModel
                {
                    AddressLine2 = "Malvern Hills Science Park"
                },
                new RequestAccessViewModel
                {
                    AddressLine3 = "Geraldine Road"
                },
                new RequestAccessViewModel
                {
                    AddressLine1 = "Unit 32",
                    AddressLine2 = "Malvern Hills Science Park",
                    AddressLine3 = "Geraldine Road"
                }
            };

            foreach (var validModel in validModels)
            {
                var validationResult = new RequestAccessValidationResult();

                RequestAccessValidationCommon.ValidateAddressLineFields(validModel, validationResult);

                Assert.IsTrue(validationResult.IsValid);
                Assert.AreEqual(0, validationResult.GlobalErrors.Count);
                Assert.AreEqual(0, validationResult.InvalidFields.Count);
            }
        }

        /// <summary>
        /// Ensures ValidateAddressLineFields returns an invalid result if no address line fields have been filled in.
        /// </summary>
        [TestMethod]
        public void ValidateAddress_InvalidData_Test()
        {
            var validationResult = new RequestAccessValidationResult();
            var invalidModel = new RequestAccessViewModel
            {
                AddressLine1 = null,
                AddressLine2 = string.Empty,
                AddressLine3 = "    "
            };

            RequestAccessValidationCommon.ValidateAddressLineFields(invalidModel, validationResult);

            Assert.IsFalse(validationResult.IsValid);
            Assert.IsTrue(validationResult.GlobalErrors.Contains(RequestAccessValidationCommon.ERROR_ADDRESS_LINE_REQUIRED));
        }
    }
}
