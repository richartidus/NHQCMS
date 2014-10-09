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
                " ",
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
                " ",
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

        /// <summary>
        /// Makes sure valid first names can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidFirstName_Test()
        {
            var validNames = new string[]
            {
                "Bill",
                "Bob",
                "Jack",
                "Phil"
            };

            foreach (var name in validNames)
            {
                var userCandidate = new UserCandidate() { FirstName = name };
                Assert.AreEqual(name, userCandidate.FirstName);
            }
        }

        /// <summary>
        /// Makes sure valid last names can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidLastName_Test()
        {
            var validNames = new string[]
            {
                "Smith",
                "Bobbington",
                "Harker",
                "Davies"
            };

            foreach (var name in validNames)
            {
                var userCandidate = new UserCandidate() { LastName = name };
                Assert.AreEqual(name, userCandidate.LastName);
            }
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the FirstName property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnFirstName_Test()
        {
            var expectedValue = "Bob";
            var untrimmedValues = new string[]
                {
                    " Bob",
                    "Bob ",
                    " Bob ",
                    "   Bob  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var userCandidate = new UserCandidate(){ FirstName = untrimmedValue };
                Assert.AreEqual(expectedValue, userCandidate.FirstName);
            }
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the LastName property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnLastName_Test()
        {
            var expectedValue = "Smith";
            var untrimmedValues = new string[]
                {
                    " Smith",
                    "Smith ",
                    " Smith ",
                    "   Smith  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var userCandidate = new UserCandidate() { LastName = untrimmedValue };
                Assert.AreEqual(expectedValue, userCandidate.LastName);
            }
        }
    }
}
