using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the UserCandidate model
    /// </summary>
    [TestClass]
    public class UserRegistration_Tests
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
                    var userCandidate = new UserRegistration() { FirstName = name };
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
                    var userCandidate = new UserRegistration() { LastName = name };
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
                var userCandidate = new UserRegistration() { FirstName = name };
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
                var userCandidate = new UserRegistration() { LastName = name };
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
                var userCandidate = new UserRegistration(){ FirstName = untrimmedValue };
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
                var userCandidate = new UserRegistration() { LastName = untrimmedValue };
                Assert.AreEqual(expectedValue, userCandidate.LastName);
            }
        }

        /// <summary>
        /// Make sure invalid Ranks or Titles cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidNatoRankTitle_Test()
        {
            var invalidValues = new string[]
            {
                "OR-1!",
                "OR 2",
                "Mr.",
                "Prof.",
                "B 1"
            };

            foreach (var value in invalidValues)
            {
                try
                {
                    var userCandidate = new UserRegistration() { NatoRankTitle = value };
                    Assert.Fail("Exception not thrown on rank: " + value);
                }
                catch (ArgumentException) { }
            }
        }

        /// <summary>
        /// Makes sure valid ranks can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidNatoRankTitle_Test()
        {
            var validValues = new string[]
            {
                "Mr",
                "Mrs",
                "OR-1",
                "OR-5",
                "OR-8",
                "WO",
                "B1",
                "A7"
            };

            foreach (var value in validValues)
            {
                var userCandidate = new UserRegistration() { NatoRankTitle = value };
                Assert.AreEqual(value, userCandidate.NatoRankTitle);
            }
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the NatoRankTitle property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnNatoRankTitle_Test()
        {
            var expectedValue = "OR-1";
            var untrimmedValues = new string[]
                {
                    " OR-1",
                    "OR-1 ",
                    " OR-1 ",
                    "   OR-1  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var userCandidate = new UserRegistration() { NatoRankTitle = untrimmedValue };
                Assert.AreEqual(expectedValue, userCandidate.NatoRankTitle);
            }
        }

        /// <summary>
        /// Make sure invalid Ranks or Titles cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidService_Test()
        {
            var invalidValues = new string[]
            {
                "Army_",
                "Navy!",
                "Air F0rce",
                "Mari4t4es",
                "Civ?"
            };

            foreach (var value in invalidValues)
            {
                try
                {
                    var userCandidate = new UserRegistration() { Service = value };
                    Assert.Fail("Exception not thrown on service: " + value);
                }
                catch (ArgumentException) { }
            }
        }

        /// <summary>
        /// Makes sure valid ranks can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidService_Test()
        {
            var validValues = new string[]
            {
                "Army",
                "Navy",
                "Air Force",
                "Marines",
                "Coast Guard",
                "Civ"
            };

            foreach (var value in validValues)
            {
                var userCandidate = new UserRegistration() { Service = value };
                Assert.AreEqual(value, userCandidate.Service);
            }
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the NatoRankTitle property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnService_Test()
        {
            var expectedValue = "Air Force";
            var untrimmedValues = new string[]
                {
                    " Air Force",
                    "Air Force ",
                    " Air Force ",
                    "   Air Force  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var userCandidate = new UserRegistration() { Service = untrimmedValue };
                Assert.AreEqual(expectedValue, userCandidate.Service);
            }
        }


    }
}
