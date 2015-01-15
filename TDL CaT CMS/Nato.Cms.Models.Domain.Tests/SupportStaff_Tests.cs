using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the SupportStaff model.
    /// </summary>
    [TestClass]
    public class SupportStaff_Tests
    {
        /// <summary>
        /// Ensure that SupportStaff is constructed with name.
        /// </summary>
        [TestMethod]
        public void SupportStaffConstructorTest()
        {
            var expectedName = "C3S Support Staff";

            var supportStaff = new SupportStaff(expectedName);

            Assert.AreEqual(expectedName, supportStaff.Name);
        }

        /// <summary>
        /// Ensures valid values for name are accepted.
        /// </summary>
        [TestMethod]
        public void SetSupportStaffValidName_Test()
        {
            var validNames = new string[]
            {
                "C3S Support Staff",
                "MC3 Support Staff",
                "NPMA-NPAG Support Staff",
                "CaP/1 CIS Support Staff",
                "CaP/4 IA & Cyber Defense Support Staff" 
            };

            var supportStaff = new SupportStaff("CaP/2 Nav/Ident Support Staff");

            TestHelpers.AssignValidValuesToProperty_TestHelper(supportStaff, validNames, x => x.Name);
        }

        /// <summary>
        /// Ensures validation stops invalid characters for name.
        /// </summary>
        [TestMethod]
        public void SetSupportStaffInvalidName_Test()
        {
            var invalidNames = new string[]
            {
                "!C3S Support Staff",
                "",
                " ",
                "LOS<Comms>CaT<Support>Staff",
                "CaP/2 Nav/Ident Support Staff)"
            };

            var supportStaff = new SupportStaff("CaP/2 Nav/Ident Support Staff");

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<SupportStaff, ArgumentException, string>(supportStaff, invalidNames, x => x.Name);
        }

        /// <summary>
        /// Ensures that leading and trailing whitespace is removed from name.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnSupportStaffNameSet_Test()
        {
            var expectedValue = "Data Link Support Staff";
            var untrimmedValues = new string[]
                {
                    " Data Link Support Staff",
                    "Data Link Support Staff ",
                    " Data Link Support Staff ",
                    "   Data Link Support Staff  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var supportStaff = new SupportStaff(untrimmedValue);
                Assert.AreEqual(expectedValue, supportStaff.Name);
            }
        }

        /// <summary>
        /// Ensure validation on abbreviation property allows valid input.
        /// </summary>  
        [TestMethod]
        public void SetSupportStaffAbbreviation_Test()
        {
            var validAbbreviations = new string[]
            {
                "C3S",
                "MCS",
                "TWS",
                "C4S"
            };

            var supportStaff = new SupportStaff("Test");
            TestHelpers.AssignValidValuesToProperty_TestHelper(supportStaff, validAbbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Ensures that an abbreviation cannot exceed 5 characters in length.
        /// </summary>
        [TestMethod]
        public void InvalidSupportStaffAbbreviationLength_Test()
        {
            var invalidAbbreviations = new string[] {
                "C3SC3S",
                "MCSMCSMCS",
                "TWSTWSTWSTWS",
                "C4SC4SC"
            };

            var supportStaff = new SupportStaff("Test");
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<SupportStaff, ArgumentException, string>(supportStaff, invalidAbbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Ensure invalid characters cannot be added set.
        /// </summary>
        [TestMethod]
        public void IllegalCharactersAbbreviation_Test()
        {
            var invalidAbbreviations = new string[]
            {
                "!C3S",
                "a@",
                "e?",
                "DL."
            };
            
            var supportStaff = new SupportStaff("Test");
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<SupportStaff, ArgumentException, string>(supportStaff, invalidAbbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Ensures trailing and leading white space is trimmed from the abbreviation.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnAbbreviationSet_Test()
        {
            var expectedValue = "C3S";
            var untrimmedValues = new string[]
            {
                " C3S",
                "C3S ",
                " C3S ",
                "   C3S  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var supportStaff = new SupportStaff("United States");
                supportStaff.Abbreviation = untrimmedValue;
                Assert.AreEqual(expectedValue, supportStaff.Abbreviation);
            }
        }
    }
}
