using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the User domain object
    /// </summary>
    [TestClass]
    public class User_Tests
    {
        /// <summary>
        /// Make sure invalid Last Names cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidLastName_Test()
        {
            var invalidValues = new string[]
            {
                "Bob Bill",
                "%",
                "Ph1l",
                "A N Other",
                "<Smith>"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.LastName);
        }

        /// <summary>
        /// Makes sure valid Last Names can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidLastName_Test()
        {
            var validValues = new string[]
            {
                "Smith",
                "Mathieson",
                "Matheison",
                "Borwell",
                "Dumbledore"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.LastName);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the Last Name property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnLastName_Test()
        {
            const string expectedValue = "Smith";
            var untrimmedValues = new string[]
            {
                " Smith",
                "Smith ",
                " Smith ",
                "   Smith  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { LastName = untrimmedValue };
                Assert.AreEqual(expectedValue, user.LastName);
            }
        }

        /// <summary>
        /// Make sure invalid First Names cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidFirstName_Test()
        {
            var invalidValues = new string[]
            {
                "Fred d",
                "John!",
                "Ge0rge",
                "A f",
                "<Geoff>"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.FirstName);
        }

        /// <summary>
        /// Makes sure valid First Names can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidFirstName_Test()
        {
            var validValues = new string[]
            {
                "John",
                "Jack",
                "Geoff",
                "Fred"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.FirstName);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the Last Name property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnFirstName_Test()
        {
            const string expectedValue = "John";
            var untrimmedValues = new string[]
            {
                " John",
                "John ",
                " John ",
                "   John  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { FirstName = untrimmedValue };
                Assert.AreEqual(expectedValue, user.FirstName);
            }
        }

        /// <summary>
        /// Make sure invalid organisations cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidOrganisation_Test()
        {
            var invalidValues = new string[]
            {
                "Super Amazing Company Inc!",
                "Aéééééééééé",
                "Micro$oft",
                "__Some_Company_With_Underscores__",
                "<Angle Brackets Co.>"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.Organisation);
        }

        /// <summary>
        /// Makes sure valid organisations can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidOrganisation_Test()
        {
            var validValues = new string[]
            {
                "borwell",
                "Dell",
                "TP-Link",
                "Cisco",
                "NATO"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.Organisation);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the organisation property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnOrganisation_Test()
        {
            const string expectedValue = "NATO";
            var untrimmedValues = new string[]
            {
                " NATO",
                "NATO ",
                " NATO ",
                "   NATO  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { Organisation = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Organisation);
            }
        }

        /// <summary>
        /// Make sure invalid positions cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidPosition_Test()
        {
            var invalidValues = new string[]
            {
                "Super amazing job!",
                "A.b.c.d",
                "Invalid_Job.Title",
                "Cpl.",
                "E$££R4$£Tet"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.Position);
        }

        /// <summary>
        /// Makes sure valid positions can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidPosition_Test()
        {
            var validValues = new string[]
            {
                "Software Engineer",
                "Corporal",
                "Manager",
                "CEO"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.Position);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the position property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnPosition_Test()
        {
            const string expectedValue = "Engineer";
            var untrimmedValues = new string[]
            {
                " Engineer",
                "Engineer ",
                " Engineer ",
                "   Engineer  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { Position = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Position);
            }
        }

        /// <summary>
        /// Make sure invalid emails cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidEmail_Test()
        {
            var invalidValues = new string[]
            {
                "some@really_£wrong.email.address.com.net",
                "A.b.c.d",
                "Invalid",
                "almost@valid..com",
                "not!£@right.com"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.Email);
        }

        /// <summary>
        /// Makes sure valid emails can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidEmail_Test()
        {
            var validValues = new string[]
            {
                "Ben.Newman@borwell.com",
                "test@example.com",
                "An+Email+address@thatsvalid.com",
                "unusual@tld.ninja"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.Email);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the email property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnEmail_Test()
        {
            const string expectedValue = "test@example.com";
            var untrimmedValues = new string[]
            {
                " test@example.com",
                "test@example.com ",
                " test@example.com ",
                "   test@example.com  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { Email = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Email);
            }
        }

        /// <summary>
        /// Make sure invalid additional emails cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidAdditonalEmail_Test()
        {
            var invalidValues = new string[]
            {
                "some@really_£wrong.email.address.com.net",
                "A.b.c.d",
                "Invalid",
                "almost@valid..com",
                "not!£@right.com"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.AdditionalEmail);
        }

        /// <summary>
        /// Makes sure valid additonal emails can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidAdditionalEmail_Test()
        {
            var validValues = new string[]
            {
                "Ben.Newman@borwell.com",
                "test@example.com",
                "An+Email+address@thatsvalid.com",
                "unusual@tld.ninja"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.AdditionalEmail);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the addtional email property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnAdditionalEmail_Test()
        {
            const string expectedValue = "test@example.com";
            var untrimmedValues = new string[]
            {
                " test@example.com",
                "test@example.com ",
                " test@example.com ",
                "   test@example.com  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { AdditionalEmail = untrimmedValue };
                Assert.AreEqual(expectedValue, user.AdditionalEmail);
            }
        }

        /// <summary>
        /// Make sure invalid phones cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidPhone_Test()
        {
            var invalidValues = new string[]
            {
                "+g49ae4g98r8e4ga",
                "01234567890",
                "+44.2452456444",
                "+1-555-444-5487"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.Phone);
        }

        /// <summary>
        /// Makes sure valid phones can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidPhone_Test()
        {
            var validValues = new string[]
            {
                "+441684377980",
                "+14564561231",
                "+9541231234",
                "+78946564864"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.Phone);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the phone property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnPhone_Test()
        {
            const string expectedValue = "+441684377980";
            var untrimmedValues = new string[]
            {
                " +441684377980",
                "+441684377980 ",
                " +441684377980 ",
                "   +441684377980  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { Phone = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Phone);
            }
        }

        /// <summary>
        /// Make sure invalid fax cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidFax_Test()
        {
            var invalidValues = new string[]
            {
                "+g49ae4g98r8e4ga",
                "01234567890",
                "+44.2452456444",
                "+1-555-444-5487"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.Fax);
        }

        /// <summary>
        /// Makes sure valid fax can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidFax_Test()
        {
            var validValues = new string[]
            {
                "+441684377980",
                "+14564561231",
                "+9541231234",
                "+78946564864"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.Fax);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the fax property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnFax_Test()
        {
            const string expectedValue = "+441684377980";
            var untrimmedValues = new string[]
            {
                " +441684377980",
                "+441684377980 ",
                " +441684377980 ",
                "   +441684377980  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { Fax = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Fax);
            }
        }

        /// <summary>
        /// Make sure invalid addtional address information cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidAdditionalAddressInfo_Test()
        {
            var invalidValues = new string[]
            {
                "%this)Isn't!!valid",
                "G _ GR _G $G RA_ GRA£",
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.AdditionalAddressInfo);
        }

        /// <summary>
        /// Makes sure valid additional address info can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidAdditionalAddressInfo_Test()
        {
            var validValues = new string[]
            {
                "The house which is painted in blue.",
                "Some extra contact information for post."
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.AdditionalAddressInfo);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the addtional address info property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnAdditionalAddressInfo_Test()
        {
            const string expectedValue = "Some additional address information text.";
            var untrimmedValues = new string[]
            {
                " Some additional address information text.",
                "Some additional address information text. ",
                " Some additional address information text. ",
                "   Some additional address information text.  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { AdditionalAddressInfo = untrimmedValue };
                Assert.AreEqual(expectedValue, user.AdditionalAddressInfo);
            }
        }

        /// <summary>
        /// Make sure invalid streets cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidStreet_Test()
        {
            var invalidValues = new string[]
            {
                "%this)Isn't!!valid",
                "G _ GR _G $G RA_ GRA£"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.Street);
        }

        /// <summary>
        /// Makes sure valid streets can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidStreet_Test()
        {
            var validValues = new string[]
            {
                "Geraldine Road",
                "High Street"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.Street);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the addtional address info property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnStreet_Test()
        {
            const string expectedValue = "High Street";
            var untrimmedValues = new string[]
            {
                " High Street",
                "High Street ",
                " High Street ",
                "   High Street  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { Street = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Street);
            }
        }

        /// <summary>
        /// Make sure invalid house numbers cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidHouseNo_Test()
        {
            var invalidValues = new string[]
            {
                "Three",
                "A House"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.HouseNo);
        }

        /// <summary>
        /// Makes sure valid house numbers can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidHouseNo_Test()
        {
            var validValues = new string[]
            {
                "1",
                "10"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.HouseNo);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the house number property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnHouseNo_Test()
        {
            const string expectedValue = "5";
            var untrimmedValues = new string[]
            {
                " 5",
                "5 ",
                " 5 ",
                "   5  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { HouseNo = untrimmedValue };
                Assert.AreEqual(expectedValue, user.HouseNo);
            }
        }

        /// <summary>
        /// Make sure invalid zip codes cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidZip_Test()
        {
            var invalidValues = new string[]
            {
                "%this)Isn't!!valid",
                "G _ GR"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.ZipCode);
        }

        /// <summary>
        /// Makes sure valid zip codes can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidZip_Test()
        {
            var validValues = new string[]
            {
                "WR10 1AB",
                "456781",
                "GL3 4AV"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.ZipCode);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the addtional address info property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnZip_Test()
        {
            const string expectedValue = "AB12 3CD";
            var untrimmedValues = new string[]
            {
                " AB12 3CD",
                "AB12 3CD ",
                " AB12 3CD ",
                "   AB12 3CD  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { ZipCode = untrimmedValue };
                Assert.AreEqual(expectedValue, user.ZipCode);
            }
        }

        /// <summary>
        /// Make sure invalid states codes cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidState_Test()
        {
            var invalidValues = new string[]
            {
                "Worces_tershire",
                "New.York"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.State);
        }

        /// <summary>
        /// Makes sure valid states can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidState_Test()
        {
            var validValues = new string[]
            {
                "Worcestershire",
                "New York",
                "Gloucestershire"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.State);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the state property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnState_Test()
        {
            const string expectedValue = "Worcestershire";
            var untrimmedValues = new string[]
            {
                " Worcestershire",
                "Worcestershire ",
                " Worcestershire ",
                "   Worcestershire  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { State = untrimmedValue };
                Assert.AreEqual(expectedValue, user.State);
            }
        }

        /// <summary>
        /// Make sure invalid country cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidCountry_Test()
        {
            var invalidValues = new string[]
            {
                "United_Kingdom",
                "G3rmany"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(user, invalidValues, x => x.Country);
        }

        /// <summary>
        /// Makes sure valid countries can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidCountry_Test()
        {
            var validValues = new string[]
            {
                "United Kingdom",
                "France",
                "Germany"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper<User>(user, validValues, x => x.Country);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the country property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnCountry_Test()
        {
            const string expectedValue = "United Kingdom";
            var untrimmedValues = new string[]
            {
                " United Kingdom",
                "United Kingdom ",
                " United Kingdom ",
                "   United Kingdom  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User() { Country = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Country);
            }
        }
    }
}
