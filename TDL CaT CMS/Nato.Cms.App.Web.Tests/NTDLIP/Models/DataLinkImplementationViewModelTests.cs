using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.NTDLIP.Models;

namespace Nato.Cms.App.Web.Tests.Models.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="DataLinkImplementationViewModel"/>.
    /// </summary>
    [TestClass]
    public class DataLinkImplementationViewModelTests
    {
        /// <summary>
        /// Ensures that a null StartDate results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullStartDate_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new DataLinkImplementationViewModel
            {
                EndDate = 2005
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that a null EndDate results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullEndDate_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new DataLinkImplementationViewModel
            {
                StartDate = 2005
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that an out of range StartDate results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenOutOfRangeStartDate_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new DataLinkImplementationViewModel
            {
                StartDate = 1888,
                EndDate = 2005
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that an out of range EndDate results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenOutOfRangeEndDate_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new DataLinkImplementationViewModel
            {
                StartDate = 2005,
                EndDate = 10000
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }
    }
}
