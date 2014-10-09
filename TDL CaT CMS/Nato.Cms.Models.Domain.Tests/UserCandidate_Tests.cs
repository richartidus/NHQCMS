using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the UserCandidate model
    /// </summary>
    [TestClass]
    public class UserCandidate_Tests
    {
        /// <summary>
        /// Makes sure invalid first names throw exceptions
        /// </summary>
        [TestMethod]
        public void InvalidFirstName_Test()
        {
            var invalidNames = new string[]
            {
                "Bil1",
                "B0b",
                "J a c k",
                "Bill-Bob",
                "Some!Invalid_Name",
                " _Phil",
                "☃"
            };

            foreach (var name in invalidNames)
            {
                try
                {
                    var userCandidate = new UserCandidate() { FirstName = name };
                    Assert.Fail("Exception not thrown on name: " + name);
                }
                catch (ArgumentException) { }
            }
        }

        /// <summary>
        /// Makes sure invalid last names throw exceptions
        /// </summary>
        [TestMethod]
        public void InvalidLastName_Test()
        {
            var invalidNames = new string[]
            {
                "Bil1",
                "B0b",
                "J a c k",
                "Bill-Bob",
                "Some!Invalid_Name",
                " _Phil",
                "☃"
            };

            foreach (var name in invalidNames)
            {
                try
                {
                    var userCandidate = new UserCandidate() { LastName = name };
                    Assert.Fail("Exception not thrown on name: " + name);
                }
                catch (ArgumentException) { }
            }
        }
    }
}
