using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for the configuration items test
    /// </summary>
    [TestClass]
    public class ConfigurationItem_Tests
    {
        /// <summary>
        /// Ensure CI can be constructed
        /// </summary>
        [TestMethod]
        public void StandardConstructor_Test()
        {
            var ciName = "STANAG 5501";
            var ciAbbreviation = "5501";
            var documentOwner = new Nation("United Kingdom")
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB"
            };
            var custodian = new Account()
            {
                User = new User()
                {
                    FirstName = "John",
                    LastName = "Smith",
                    Nationality = documentOwner
                }
            };
            var ci = new ConfigurationItem(ciName, ciAbbreviation, documentOwner, custodian);
            Assert.AreEqual(ciName, ci.Name);
            Assert.AreEqual(ciAbbreviation, ci.Abbreviation);
            Assert.AreEqual(documentOwner, ci.DocumentOwner);
        }

        /// <summary>
        /// Enusre name of the configuration item can be set with valid values
        /// </summary>
        [TestMethod]
        public void SetNameProperty_Test()
        {
            var newName = "STANAG 5516";
            var ci = CreateConfigurationItem();
            ci.Name = newName;
            Assert.AreEqual(newName, ci.Name);
        }

        /// <summary>
        /// Enusre name of CI cannot be null
        /// </summary>
        [TestMethod]
        public void EnsureBadNameValuesRejected_Test()
        {
            var ci = CreateConfigurationItem();
            var badNames = new[] { string.Empty, " " };
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<ConfigurationItem, ArgumentException, string>(
                ci,
                badNames,
                x => x.Name);
        }

        /// <summary>
        /// Ensure null values for CI name are rejected
        /// </summary>
        [TestMethod]
        public void EnsureNullNameValueRejected_Test()
        {
            var ci = CreateConfigurationItem();
            TestHelpers.AssignNullValueFails_TestHelper(ci, x => x.Name);
        }

        /// <summary>
        /// Ensure the abbreviation cannot be null
        /// </summary>
        [TestMethod]
        public void SetAbbreviationNullFails_Test()
        {
            var ci = CreateConfigurationItem();
            TestHelpers.AssignNullValueFails_TestHelper(ci, x => x.Abbreviation);
        }

        /// <summary>
        /// Ensure bad values for the abbreviation fails
        /// </summary>
        [TestMethod]
        public void BadAbbreviationValuesFail_Test()
        {
            var ci = CreateConfigurationItem();
            var badValues = new[] { string.Empty, " " };
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<ConfigurationItem, ArgumentException, string>(
                ci,
                badValues,
                x => x.Abbreviation);
        }

        /// <summary>
        /// Ensure setting custodian to null fails
        /// </summary>
        [TestMethod]
        public void SetCustodianNullFails_Test()
        {
            var ci = CreateConfigurationItem();
            TestHelpers.AssignNullValueFails_TestHelper(ci, x => x.DocumentOwner);
        }

        /// <summary>
        /// Helper function that returns a configuration item for use in a test
        /// </summary>
        /// <returns></returns>
        private static ConfigurationItem CreateConfigurationItem()
        {
            var documentOwner = new Nation("United Kingdom")
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB"
            };
            var custodian = new Account()
            {
                User = new User()
                {
                    FirstName = "John",
                    LastName = "Smith",
                    Nationality = documentOwner
                }
            };

            var ci = new ConfigurationItem("STANAG 5501", "5501", documentOwner, custodian);
            return ci;
        }
    }
}
