using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the <see cref="Releasability"/> model.
    /// </summary>
    [TestClass]
    public class ReleasabilityTests
    {
        /// <summary>
        /// Makes sure the constructor correctly sets values.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsName()
        {
            const string expectedName = "Releasable to EAPC";

            var releasability = new Releasability(expectedName);

            Assert.AreEqual(expectedName, releasability.Name);
        }

        /// <summary>
        /// Make sure blank values passed to <see cref="Releasability.Name"/> throw an exception.
        /// </summary>
        [TestMethod]
        public void Name_Empty_Throws()
        {
            var invalidNames = new[] { string.Empty, string.Empty };

            foreach (var name in invalidNames)
            {
                try
                {
                    var releasability = new Releasability(name);
                    Assert.Fail("Exception not thrown!");
                }
                catch (ArgumentException)
                {
                }
            }
        }

        /// <summary>
        /// Makes sure the <see cref="Releasability.Name"/> property can be changed.
        /// </summary>
        [TestMethod]
        public void Name_Valid_Sets()
        {
            const string expectedNewName = "Releasable to EAPC";

            var releasability = new Releasability("Releasable to PfP");
            releasability.Name = expectedNewName;

            Assert.AreEqual(expectedNewName, releasability.Name);
        }

        /// <summary>
        /// Make sure white space is correctly trimmed from the <see cref="Releasability.Name"/> property.
        /// </summary>
        [TestMethod]
        public void Name_WithWhitespace_Trims()
        {
            const string expectedValue = "Releasable to EAPC";
            var untrimmedValues = new[]
            {
                " Releasable to EAPC",
                "Releasable to EAPC ",
                " Releasable to EAPC ",
                "   Releasable to EAPC  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var releasability = new Releasability("Test");
                releasability.Name = untrimmedValue;
                Assert.AreEqual(expectedValue, releasability.Name);
            }
        }

        /// <summary>
        /// Ensures <see cref="Releasability.Name"/> throws if provided a value that exceeds
        /// <see cref="Releasability.NameMaxLength"/>.
        /// </summary>
        [TestMethod]
        public void Name_ExceedsMaxLength_Throws()
        {
            // Create a name that is longer than the allowed length.
            var longName = new string('a', Releasability.NameMaxLength + 1);
            var releasability = ReleasabilityModels.GetValidReleasability();

            try
            {
                // Attempt to set the name longer than allowed.
                releasability.Name = longName;
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                // Assert the model errors contains the error for the property.
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(Releasability.Name)));
            }
        }
    }
}
