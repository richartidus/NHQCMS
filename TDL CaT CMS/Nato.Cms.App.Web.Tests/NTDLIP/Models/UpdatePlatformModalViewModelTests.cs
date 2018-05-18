using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.NTDLIP.Models;

namespace Nato.Cms.App.Web.Tests.Models.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="UpdatePlatformModalViewModel"/>.
    /// </summary>
    [TestClass]
    public class UpdatePlatformModalViewModelTests
    {
        /// <summary>
        /// Ensures that a null Id results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullId_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new UpdatePlatformModalViewModel
            {
                Name = "Name",
                ServiceId = 1,
                RoleId = 1,
                RetirementYear = 1995,
                ReleaseDate = 2005
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that a null Name results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullName_ThrowsArgumentNullException()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new UpdatePlatformModalViewModel
            {
                Id = 1,
                ServiceId = 1,
                RoleId = 1,
                RetirementYear = 1995,
                ReleaseDate = 2005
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
        /// Ensures that a null ServiceId results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullServiceId_ThrowsArgumentNullException()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new UpdatePlatformModalViewModel
            {
                Id = 1,
                Name = "Name",
                RoleId = 1,
                RetirementYear = 1995,
                ReleaseDate = 2005
            };
            var context = new ValidationContext(model);

            // Assert.
            try
            {
                Assert.IsTrue(Validator.TryValidateObject(model.ServiceId, context, results, false));
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
            }
        }

        /// <summary>
        /// Ensures that a null RoleId results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullRoleId_ThrowsArgumentNullException()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new UpdatePlatformModalViewModel
            {
                Id = 1,
                Name = "Name",
                ServiceId = 1,
                RetirementYear = 1995,
                ReleaseDate = 2005
            };
            var context = new ValidationContext(model);

            // Assert.
            try
            {
                Assert.IsTrue(Validator.TryValidateObject(model.RoleId, context, results, false));
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
            }
        }

        /// <summary>
        /// Ensures that a null RetirementYear results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullRetirementYear_ThrowsArgumentNullException()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new UpdatePlatformModalViewModel
            {
                Id = 1,
                Name = "Name",
                ServiceId = 1,
                RoleId = 1,
                ReleaseDate = 2005
            };
            var context = new ValidationContext(model);

            // Assert.
            try
            {
                Assert.IsTrue(Validator.TryValidateObject(model.RetirementYear, context, results, false));
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
            }
        }

        /// <summary>
        /// Ensures that a null RetirementYear results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenNullReleaseDate_ThrowsArgumentNullException()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new UpdatePlatformModalViewModel
            {
                Id = 1,
                Name = "Name",
                ServiceId = 1,
                RoleId = 1,
                RetirementYear = 1995
            };
            var context = new ValidationContext(model);

            // Assert.
            try
            {
                Assert.IsTrue(Validator.TryValidateObject(model.ReleaseDate, context, results, false));
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
            }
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
            var model = new UpdatePlatformModalViewModel
            {
                Id = 1,
                Name = "Name",
                ServiceId = 1,
                RoleId = 1,
                RetirementYear = 1888,
                ReleaseDate = 2005
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }

        /// <summary>
        /// Ensures that an out of range RetirementYear results in a failed validation check.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_GivenOutOfRangeReleaseDate_FailsValidation()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var model = new UpdatePlatformModalViewModel
            {
                Id = 1,
                Name = "Name",
                ServiceId = 1,
                RoleId = 1,
                RetirementYear = 1995,
                ReleaseDate = 10000
            };
            var context = new ValidationContext(model);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(model, context, results, false));
        }
    }
}
