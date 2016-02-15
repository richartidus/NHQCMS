using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the <see cref="ConfigurationItemEdition"/> class
    /// </summary>
    [TestClass]
    public class ConfigurationItemEdition_Tests
    {
        /// <summary>
        /// Standard constructor test
        /// </summary>
        [TestMethod]
        public void Constructor_Test()
        {
            var editionName = "Ed 2 Original";
            var ciEd = new ConfigurationItemEdition(editionName);
            Assert.AreEqual(editionName, ciEd.Name);
        }

        /// <summary>
        /// Ensure bad values for name never get assign
        /// </summary>
        [TestMethod]
        public void SetBadNameValuesFail_Test()
        {
            var badValues = new[] { string.Empty, " " };
            var ciEd = new ConfigurationItemEdition("Ed 2 Original");
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<ConfigurationItemEdition, ArgumentException, string>(
                ciEd, 
                badValues, 
                x => x.Name);
        }

        /// <summary>
        /// Ensure the name of a configuration item to null fails
        /// </summary>
        [TestMethod]
        public void SetNameNullFail_Test()
        {
            var ciEd = new ConfigurationItemEdition("Ed 2 Original");
            TestHelpers.AssignNullValueFails_TestHelper(ciEd, x => x.Name);
        }

        /// <summary>
        /// Ensures both Configuration item and the edition represent the change in relationship correctly.
        /// </summary>
        [TestMethod]
        public void SetConfigurationItem_Test()
        {
            var custodian = new Nation("United States");
            var ciEd = new ConfigurationItemEdition("Ed 2 Original");
            var ci = new ConfigurationItem("STANAG 5511", "5511", custodian);

            ciEd.SetConfigurationItem(ci);

            Assert.IsTrue(ci.Editions.Contains(ciEd));
            Assert.AreEqual(ci, ciEd.ConfigurationItem);
        }
    }
}
