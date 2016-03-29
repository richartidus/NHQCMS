using System;
using System.Linq;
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
        /// Array of valid values for <see cref="OfficeSymbol.Name"/>.
        /// </summary>
        private static readonly string[] ValidNames =
        {
            "CMC",
            "CMC-DCMC",
            "IMS-OPS",
            "IMS-O&P-COB",
            "IMS-O&P-DD",
            "IMAS-CS-CPPB-P&PS",
            "IMS-L&R-I&FB-FS",
            "IMS-L&R-I&FB-IS",
            "IMS-L&R-MB-PES",
            "IMS-EXCO",
            "IMS-INT-DSS",
            "IMS-L&R-MED",
            "IMS-DGIMS",
            "IMS-CMC",
            "NHQC3S-EXCO",
            "NHQC3S-ISB",
            "NHQC3S-SC3IB",
            "NHQC3S-IACDB",
            "NHQC3S-ORPB",
            "NHQC3S-PPAB"
        };

        /// <summary>
        /// Valid value for <see cref="OfficeSymbol.Name"/> but has whitespace surrounding it.
        /// </summary>
        /// <remarks>Uses the first item in <see cref="ValidNames"/> as the valid name.</remarks>
        private static readonly string ValidNameWithWhitespace =
            $"   {ValidNames.First()}   ";

        /// <summary>
        /// Array of invalid values for <see cref="OfficeSymbol.Name"/>.
        /// </summary>
        private static readonly string[] InvalidNames =
        {
            null,
            string.Empty,
            "    ",
            "not a valid name"
        };

        /// <summary>
        /// Invalid length string for <see cref="OfficeSymbol.Name"/>.
        /// </summary>
        private static readonly string InvalidLongName =
            new string('A', OfficeSymbol.NameMaxLength + 1);

        /// <summary>
        /// Ensure that the constructor correctly sets the <see cref="OfficeSymbol.Name"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenValidNames_StoresName()
        {
            foreach (var validName in ValidNames)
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
            foreach (var invalidName in InvalidNames)
            {
                try
                {
                    new OfficeSymbol(invalidName);
                    Assert.Fail($"{nameof(ArgumentException)} was not thrown for the name '{invalidName}'.");
                }
                catch (ArgumentException argumentException)
                {
                    Assert.AreEqual(nameof(OfficeSymbol.Name), argumentException.ParamName);
                }
            }
        }

        /// <summary>
        /// Ensures that the name passed to the constructor has whitespace removed from around it.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenValidNameWithWhitespace_TrimsWhitespace()
        {
            var officeSymbol = new OfficeSymbol(ValidNameWithWhitespace);

            Assert.AreEqual(ValidNames.First(), officeSymbol.Name);
        }

        /// <summary>
        /// Ensures that the constructor throws if name is too long.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenNameWithInvalidLength_Throws()
        {
            try
            {
                new OfficeSymbol(InvalidLongName);
                Assert.Fail($"{nameof(ArgumentException)} was not thrown.");
            }
            catch (ArgumentException argumentException)
            {
                Assert.AreEqual(nameof(OfficeSymbol.Name), argumentException.ParamName);
            }
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbol.Name"/> property allows valid names.
        /// </summary>
        [TestMethod]
        public void Name_GivenValidNames_StoresName()
        {
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();

            foreach (var validName in ValidNames)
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

            foreach (var invalidName in InvalidNames)
            {
                try
                {
                    officeSymbol.Name = invalidName;
                    Assert.Fail($"{nameof(ArgumentException)} was not thrown for the name '{invalidName}'.");
                }
                catch (ArgumentException argumentException)
                {
                    Assert.AreEqual(nameof(OfficeSymbol.Name), argumentException.ParamName);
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

            officeSymbol.Name = ValidNameWithWhitespace;

            Assert.AreEqual(ValidNames.First(), officeSymbol.Name);
        }

        /// <summary>
        /// Ensures that <see cref="OfficeSymbol.Name"/> throws if the value is too long.
        /// </summary>
        [TestMethod]
        public void Name_GivenInvalidLength_Throws()
        {
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();

            try
            {
                officeSymbol.Name = InvalidLongName;
                Assert.Fail($"{nameof(ArgumentException)} was not thrown.");
            }
            catch (ArgumentException argumentException)
            {
                Assert.AreEqual(nameof(OfficeSymbol.Name), argumentException.ParamName);
            }
        }
    }
}
