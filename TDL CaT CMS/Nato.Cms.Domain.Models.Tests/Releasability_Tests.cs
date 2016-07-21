using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the Releasability model
    /// </summary>
    [TestClass]
    public class Releasability_Tests
    {
        /// <summary>
        /// Makes sure the constructor correctly sets values
        /// </summary>
        [TestMethod]
        public void ReleasabilityConstructor_Test()
        {
            var expectedName = "Releasable to EAPC";

            var releasability = new Releasability(expectedName);

            Assert.AreEqual(expectedName, releasability.Name);
        }

        /// <summary>
        /// Make sure blank names throw an exception
        /// </summary>
        [TestMethod]
        public void InvalidName_Test()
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
        /// Makes sure the Name property can be changed
        /// </summary>
        [TestMethod]
        public void SetName_Test()
        {
            var expectedNewName = "Releasable to EAPC";

            var releasability = new Releasability("Releasable to PfP");
            releasability.Name = expectedNewName;

            Assert.AreEqual(expectedNewName, releasability.Name);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the Name property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnName_Test()
        {
            var expectedValue = "Releasable to EAPC";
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
    }
}
