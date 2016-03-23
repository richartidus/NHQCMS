using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="OfficeSymbol"/> domain model.
    /// </summary>
    [TestClass]
    public class OfficeSymbolTests
    {
        /// <summary>
        /// Ensure that the constructor correctly sets the <see cref="OfficeSymbol.Name"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenValidNames_StoresName()
        {
            var validNames = new[]
            {
                "ISB",
                "C3TGB",
                "SC3IB"
            };

            foreach (var validName in validNames)
            {
                var officeSymbol = new OfficeSymbol(validName);
                Assert.AreEqual(validName, officeSymbol.Name);
            }
        }

        /// <summary>
        /// Ensures that the constructor throws if an invalid name is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenInvalidNames_Throws()
        {
            var invalidNames = new[]
            {
                null,
                string.Empty,
                "    "
            };

            foreach (var invalidName in invalidNames)
            {
                try
                {
                    new OfficeSymbol(invalidName);
                    Assert.Fail($"{nameof(ArgumentException)} was not thrown for the name '{invalidName}'.");
                }
                catch (ArgumentException)
                {
                    // Expected.
                }
            }
        }

        /// <summary>
        /// Ensures that the name passed to the constructor has whitespace removed from around it.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenValidNameWithWhitespace_TrimsWhitespace()
        {
            var validName = OfficeSymbolModels.GetValidOfficeSymbol().Name;
            var validNameWithWhitespace = $"   {validName}   ";

            var officeSymbol = new OfficeSymbol(validNameWithWhitespace);

            Assert.AreEqual(validName, officeSymbol.Name);
        }
    }
}
