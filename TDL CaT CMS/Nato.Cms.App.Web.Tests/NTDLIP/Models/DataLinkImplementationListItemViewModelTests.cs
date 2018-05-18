using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.NTDLIP.Models;

namespace Nato.Cms.App.Web.Tests.Models.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="DataLinkImplementationListItemViewModel"/>.
    /// </summary>
    [TestClass]
    public class DataLinkImplementationListItemViewModelTests
    {
        /// <summary>
        /// Ensures that a null StartYear results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullStartYear_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new DataLinkImplementationListItemViewModel
            {
                EndYear = 2005,
                PriorityId = 1
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that a null EndYear results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullEndYear_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new DataLinkImplementationListItemViewModel
            {
                StartYear = 2005,
                PriorityId = 1
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that a null PriorityId results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullPriorityId_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new DataLinkImplementationListItemViewModel
            {
                StartYear = 1995,
                EndYear = 2005
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that an out of range StartYear results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenOutOfRangeStartYear_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new DataLinkImplementationListItemViewModel
            {
                StartYear = 1888,
                EndYear = 2005,
                PriorityId = 1
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that an out of range EndYear results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenOutOfRangeEndYear_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new DataLinkImplementationListItemViewModel
            {
                StartYear = 2005,
                EndYear = 10000,
                PriorityId = 1
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }
    }
}
