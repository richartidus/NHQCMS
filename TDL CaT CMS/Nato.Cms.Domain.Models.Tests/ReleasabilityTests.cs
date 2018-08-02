using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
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
        public void Constructor_ValidName_Sets()
        {
            const string expectedName = "Releasable to EAPC";

            var releasability = new Releasability(expectedName);

            Assert.AreEqual(expectedName, releasability.Name);
        }

        /// <summary>
        /// Make sure a blank name throw an exception.
        /// </summary>
        [TestMethod]
        public void Constructor_InvalidName_Throws()
        {
            var invalidName = string.Empty;

            try
            {
                new Releasability(invalidName);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(Releasability.Name), exception.ParamName);
            }
        }

        /// <summary>
        /// Makes sure the <see cref="Releasability.Name"/> property can be changed.
        /// </summary>
        [TestMethod]
        public void Name_Valid_Sets()
        {
            const string expectedNewName = "Releasable to EAPC";
            var releasability = ReleasabilityModels.GetValidReleasability();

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
                var releasability = ReleasabilityModels.GetValidReleasability();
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

        /// <summary>
        /// Ensures that <see cref="Releasability.AllNations"/> returns all <see cref="Nation"/> entities, including
        /// those included via a <see cref="Community"/>.
        /// </summary>
        [TestMethod]
        public void AllNations_WithCommunity_Returns()
        {
            // Create a nation with an ID that won't be used, so we can assert it is returned later.
            var expectedNation = NationModels.GetValidNation(99999);

            // Create a community and add the expected nation to it.
            var community = CommunityModels.GetValidCommunity();
            community.Nations = new List<Nation> { expectedNation };

            // Create a releasability and add the community to it.
            var releasability = ReleasabilityModels.GetValidReleasability();
            releasability.Communities = new List<Community> { community };

            CollectionAssert.Contains(releasability.AllNations.ToList(), expectedNation);
        }

        /// <summary>
        /// Ensures that <see cref="Releasability.AllNations"/> returns all <see cref="Nation"/> entities, including
        /// those included via the <see cref="Releasability.Nations"/> property.
        /// </summary>
        [TestMethod]
        public void AllNations_WithNation_Returns()
        {
            // Create a nation with an ID that won't be used, so we can assert it is returned later.
            var expectedNation = NationModels.GetValidNation(99999);

            // Create a releasability and add the nation to it.
            var releasability = ReleasabilityModels.GetValidReleasability();
            releasability.Nations = new List<Nation> { expectedNation };

            CollectionAssert.Contains(releasability.AllNations.ToList(), expectedNation);
        }

        /// <summary>
        /// Ensures that when using DisplayName when the <see cref="Releasability"/> is 'None', it returns the name of the 'None' <see cref="Releasability"/> instead of all the nations and SC's.
        /// </summary>
        [TestMethod]
        public void NoneReleasability_GetDisplayName_ReturnsNoneReleasabilityName()
        {
            var releasability = new Releasability(Releasability.NoneName);

            Assert.AreEqual(releasability.DisplayName, Releasability.NoneName);
        }
    }
}
