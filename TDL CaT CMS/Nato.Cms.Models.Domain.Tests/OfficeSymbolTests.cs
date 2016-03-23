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

        /// <summary>
        /// Ensures that the constructor throws if name is too long.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenNameWithInvalidLength_Throws()
        {
            var invalidLongName = new string('A', OfficeSymbol.NameMaxLength + 1);

            try
            {
                new OfficeSymbol(invalidLongName);
                Assert.Fail($"{nameof(ArgumentException)} was not thrown.");
            }
            catch (ArgumentException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbol.Name"/> property allows valid names.
        /// </summary>
        [TestMethod]
        public void Name_GivenValidNames_StoresName()
        {
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();
            var validNames = new[]
            {
                "ISB",
                "C3TGB",
                "SC3IB"
            };

            foreach (var validName in validNames)
            {
                officeSymbol.Name = validName;
                Assert.AreEqual(validName, officeSymbol.Name);
            }
        }

        /// <summary>
        /// Ensures that <see cref="OfficeSymbol.Name"/> throws if an invalid name is provided.
        /// </summary>
        [TestMethod]
        public void Name_GivenInvalidNames_Throws()
        {
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();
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
                    officeSymbol.Name = invalidName;
                    Assert.Fail($"{nameof(ArgumentException)} was not thrown for the name '{invalidName}'.");
                }
                catch (ArgumentException)
                {
                    // Expected.
                }
            }
        }

        /// <summary>
        /// Ensures that the value passed to <see cref="OfficeSymbol.Name"/> has whitespace removed from around it.
        /// </summary>
        [TestMethod]
        public void Name_GivenValidNameWithWhitespace_TrimsWhitespace()
        {
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();
            var validName = OfficeSymbolModels.GetValidOfficeSymbol().Name;
            var validNameWithWhitespace = $"   {validName}   ";

            officeSymbol.Name = validNameWithWhitespace;

            Assert.AreEqual(validName, officeSymbol.Name);
        }

        /// <summary>
        /// Ensures that <see cref="OfficeSymbol.Name"/> throws if the value is too long.
        /// </summary>
        [TestMethod]
        public void Name_GivenInvalidLength_Throws()
        {
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();
            var invalidLongName = new string('A', OfficeSymbol.NameMaxLength + 1);

            try
            {
                officeSymbol.Name = invalidLongName;
                Assert.Fail($"{nameof(ArgumentException)} was not thrown.");
            }
            catch (ArgumentException)
            {
                // Expected.
            }
        }
    }
}
