using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.NTDLIP.Models;

namespace Nato.Cms.App.Web.Tests.Models.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="DataLinkViewModel"/>.
    /// </summary>
    [TestClass]
    public class DataLinkViewModelTests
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
            var model = new DataLinkViewModel
            {
                PlatformId = 1
            };
            var context = new ValidationContext(model);

            // Assert.
            try
            {
                Assert.IsTrue(Validator.TryValidateObject(model.DataLinkName, context, results, false));
                Assert.Fail(nameof(ArgumentNullException), "was not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Nothing to do here, Expected behaviour was observed.
            }
        }
    }
}
