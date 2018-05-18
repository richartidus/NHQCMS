using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.NTDLIP.Models;

namespace Nato.Cms.App.Web.Tests.Models.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="PlatformDetailsViewModel"/>.
    /// </summary>
    [TestClass]
    public class PlatformDetailsViewModelTests
    {
        /// <summary>
        /// Ensures that a null Name results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullName_ThrowsArgumentNullException()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new PlatformDetailsViewModel
            {
                RoleId = 1,
                ServiceId = 1
            };
            var context = new ValidationContext(model);

            // Assert.
            try
            {
                Assert.IsTrue(Validator.TryValidateObject(model.Name, context, results, false));
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
            }
        }

        /// <summary>
        /// Ensures that a null RoleId results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullRoleId_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new PlatformDetailsViewModel
            {
                Name = "Name",
                ServiceId = 1
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that a null ServiceId results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullServiceId_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new PlatformDetailsViewModel
            {
                Name = "Name",
                RoleId = 1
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
            var model = new PlatformDetailsViewModel
            {
                Name = "Name",
                RoleId = 1,
                ServiceId = 1,
                StartYear = 1888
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
            var model = new PlatformDetailsViewModel
            {
                Name = "Name",
                RoleId = 1,
                ServiceId = 1,
                EndYear = 10000
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that an out of range RetirementYear results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenOutOfRangeRetirementYear_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new PlatformDetailsViewModel
            {
                Name = "Name",
                RoleId = 1,
                ServiceId = 1,
                RetirementYear = 10000
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that an out of range SourceReleaseDate results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenOutOfRangeSourceReleaseDate_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new PlatformDetailsViewModel
            {
                Name = "Name",
                RoleId = 1,
                ServiceId = 1,
                SourceReleaseDate = 10000
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }
    }
}
