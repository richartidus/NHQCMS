using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="User"/> domain object.
    /// </summary>
    [TestClass]
    public class UserTests
    {
        /// <summary>
        /// Makes sure valid <see cref="User.LastName"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidLastName_Test()
        {
            var validValues = new[]
            {
                "Smith",
                "Mathieson",
                "Matheison",
                "Borwell",
                "Dumbledore"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.LastName);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.LastName"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnLastName_Test()
        {
            const string expectedValue = "Smith";
            var untrimmedValues = new[]
            {
                " Smith",
                "Smith ",
                " Smith ",
                "   Smith  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { LastName = untrimmedValue };
                Assert.AreEqual(expectedValue, user.LastName);
            }
        }

        /// <summary>
        /// Makes sure valid <see cref="User.FirstName"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidFirstName_Test()
        {
            var validValues = new[]
            {
                "John",
                "Jack",
                "Geoff",
                "Fred"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.FirstName);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.FirstName"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnFirstName_Test()
        {
            const string expectedValue = "John";
            var untrimmedValues = new[]
            {
                " John",
                "John ",
                " John ",
                "   John  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { FirstName = untrimmedValue };
                Assert.AreEqual(expectedValue, user.FirstName);
            }
        }

        /// <summary>
        /// Makes sure valid <see cref="User.Organisation"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidOrganisation_Test()
        {
            var validValues = new[]
            {
                "borwell",
                "Dell",
                "TP-Link",
                "Cisco",
                "NATO"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.Organisation);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.Organisation"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnOrganisation_Test()
        {
            const string expectedValue = "NATO";
            var untrimmedValues = new[]
            {
                " NATO",
                "NATO ",
                " NATO ",
                "   NATO  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { Organisation = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Organisation);
            }
        }

        /// <summary>
        /// Makes sure valid <see cref="User.Position"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidPosition_Test()
        {
            var validValues = new[]
            {
                "Software Engineer",
                "Corporal",
                "Manager",
                "CEO"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.Position);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.Position"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnPosition_Test()
        {
            const string expectedValue = "Engineer";
            var untrimmedValues = new[]
            {
                " Engineer",
                "Engineer ",
                " Engineer ",
                "   Engineer  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { Position = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Position);
            }
        }

        /// <summary>
        /// Make sure invalid <see cref="User.Email"/> values cannot be set.
        /// </summary>
        [TestMethod]
        public void InvalidEmail_Test()
        {
            var invalidValues = new[]
            {
                "some@really_£wrong.email.address.com.net",
                "A.b.c.d",
                "Invalid",
                "almost@valid..com",
                "not!£@right.com"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(
                user,
                invalidValues,
                x => x.Email);
        }

        /// <summary>
        /// Makes sure valid <see cref="User.Email"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidEmail_Test()
        {
            var validValues = new[]
            {
                "Ben.Newman@borwell.com",
                "test@example.com",
                "An+Email+address@thatsvalid.com",
                "unusual@tld.ninja"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.Email);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.Email"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnEmail_Test()
        {
            const string expectedValue = "test@example.com";
            var untrimmedValues = new[]
            {
                " test@example.com",
                "test@example.com ",
                " test@example.com ",
                "   test@example.com  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { Email = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Email);
            }
        }

        /// <summary>
        /// Make sure invalid <see cref="User.AdditionalEmail"/> values cannot be set.
        /// </summary>
        [TestMethod]
        public void InvalidAdditonalEmail_Test()
        {
            var invalidValues = new[]
            {
                "some@really_£wrong.email.address.com.net",
                "A.b.c.d",
                "Invalid",
                "almost@valid..com",
                "not!£@right.com"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(
                user,
                invalidValues,
                x => x.AdditionalEmail);
        }

        /// <summary>
        /// Makes sure valid <see cref="User.AdditionalEmail"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidAdditionalEmail_Test()
        {
            var validValues = new[]
            {
                "Ben.Newman@borwell.com",
                "test@example.com",
                "An+Email+address@thatsvalid.com",
                "unusual@tld.ninja"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.AdditionalEmail);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.AdditionalEmail"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnAdditionalEmail_Test()
        {
            const string expectedValue = "test@example.com";
            var untrimmedValues = new[]
            {
                " test@example.com",
                "test@example.com ",
                " test@example.com ",
                "   test@example.com  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { AdditionalEmail = untrimmedValue };
                Assert.AreEqual(expectedValue, user.AdditionalEmail);
            }
        }

        /// <summary>
        /// Make sure invalid <see cref="User.Phone"/> values cannot be set.
        /// </summary>
        [TestMethod]
        public void InvalidPhone_Test()
        {
            var invalidValues = new[]
            {
                "+g49ae4g98r8e4ga",
                "+44.2452456444",
                "+1-555-444-5487"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(
                user,
                invalidValues,
                x => x.Phone);
        }

        /// <summary>
        /// Makes sure valid <see cref="User.Phone"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidPhone_Test()
        {
            var validValues = new[]
            {
                "441684377980",
                "14564561231",
                "9541231234",
                "78946564864"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.Phone);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.Phone"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnPhone_Test()
        {
            const string expectedValue = "441684377980";
            var untrimmedValues = new[]
            {
                " 441684377980",
                "441684377980 ",
                " 441684377980 ",
                "   441684377980  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { Phone = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Phone);
            }
        }

        /// <summary>
        /// Make sure invalid <see cref="User.Fax"/> values cannot be set.
        /// </summary>
        [TestMethod]
        public void InvalidFax_Test()
        {
            var invalidValues = new[]
            {
                "+g49ae4g98r8e4ga",
                "+44.2452456444",
                "+1-555-444-5487"
            };

            var user = new User();

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<User, ArgumentException, string>(
                user,
                invalidValues,
                x => x.Fax);
        }

        /// <summary>
        /// Makes sure valid <see cref="User.Fax"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidFax_Test()
        {
            var validValues = new[]
            {
                "441684377980",
                "14564561231",
                "9541231234",
                "78946564864"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.Fax);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.Fax"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnFax_Test()
        {
            const string expectedValue = "441684377980";
            var untrimmedValues = new[]
            {
                " 441684377980",
                "441684377980 ",
                " 441684377980 ",
                "   441684377980  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { Fax = untrimmedValue };
                Assert.AreEqual(expectedValue, user.Fax);
            }
        }

        /// <summary>
        /// Makes sure valid <see cref="User.AddressLine1"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidAddressLine1_Test()
        {
            var validValues = new[]
            {
                "NATO HQ",
                "Unit 32"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.AddressLine1);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.AddressLine1"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnAddressLine1_Test()
        {
            const string expectedValue = "NATO HQ";
            var untrimmedValues = new[]
            {
                " NATO HQ",
                "NATO HQ ",
                " NATO HQ ",
                "   NATO HQ  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { AddressLine1 = untrimmedValue };
                Assert.AreEqual(expectedValue, user.AddressLine1);
            }
        }

        /// <summary>
        /// Makes sure valid <see cref="User.AddressLine2"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidAddressLine2_Test()
        {
            var validValues = new[]
            {
                "1",
                "10"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.AddressLine2);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.AddressLine2"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnAddressLine2_Test()
        {
            const string expectedValue = "5";
            var untrimmedValues = new[]
            {
                " 5",
                "5 ",
                " 5 ",
                "   5  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { AddressLine2 = untrimmedValue };
                Assert.AreEqual(expectedValue, user.AddressLine2);
            }
        }

        /// <summary>
        /// Makes sure valid <see cref="User.AddressLine3"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidAddressLine3_Test()
        {
            var validValues = new[]
            {
                "Geraldine Road",
                "High Street"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.AddressLine3);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.AddressLine3"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnAddressLine3_Test()
        {
            const string expectedValue = "High Street";
            var untrimmedValues = new[]
            {
                " High Street",
                "High Street ",
                " High Street ",
                "   High Street  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { AddressLine3 = untrimmedValue };
                Assert.AreEqual(expectedValue, user.AddressLine3);
            }
        }

        /// <summary>
        /// Makes sure valid <see cref="User.ZipCode"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidZip_Test()
        {
            var validValues = new[]
            {
                "WR10 1AB",
                "456781",
                "GL3 4AV"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.ZipCode);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the <see cref="User.ZipCode"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnZip_Test()
        {
            const string expectedValue = "AB12 3CD";
            var untrimmedValues = new[]
            {
                " AB12 3CD",
                "AB12 3CD ",
                " AB12 3CD ",
                "   AB12 3CD  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { ZipCode = untrimmedValue };
                Assert.AreEqual(expectedValue, user.ZipCode);
            }
        }

        /// <summary>
        /// Makes sure valid <see cref="User.State"/> values can be correctly set.
        /// </summary>
        [TestMethod]
        public void ValidState_Test()
        {
            var validValues = new[]
            {
                "Worcestershire",
                "New York",
                "Gloucestershire"
            };

            var user = new User();

            TestHelpers.AssignValidValuesToProperty_TestHelper(user, validValues, x => x.State);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from <see cref="User.State"/>.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnState_Test()
        {
            const string expectedValue = "Worcestershire";
            var untrimmedValues = new[]
            {
                " Worcestershire",
                "Worcestershire ",
                " Worcestershire ",
                "   Worcestershire  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var user = new User { State = untrimmedValue };
                Assert.AreEqual(expectedValue, user.State);
            }
        }

        /// <summary>
        /// Makes sure <see cref="User.SuperUser"/> can be set correctly.
        /// </summary>
        [TestMethod]
        public void SetSuperUser_Test()
        {
            var expectedValue = true;

            var user = new User { SuperUser = expectedValue };
            Assert.AreEqual(expectedValue, user.SuperUser);
        }

        /// <summary>
        /// Ensures that <see cref="User.GetParticipatingEntity"/> returns the nation when
        /// the user does not have an associated body.
        /// </summary>
        [TestMethod]
        public void GetParticipatingEntityWithoutAssocBody_Test()
        {
            var nation = new Nation("Test Nation");
            var user = new User { Nationality = nation };

            var participatingEntity = user.GetParticipatingEntity();

            Assert.AreEqual(nation, participatingEntity);
        }

        /// <summary>
        /// Ensures that <see cref="User.GetParticipatingEntity"/> returns the associated body
        /// when the user has one.
        /// </summary>
        [TestMethod]
        public void GetParticipatingEntityWithAssocBody_Test()
        {
            var nation = new Nation("Test Nation");
            var associatedBody = new NatoBody("Allied Command Operations");
            var user = new User { Nationality = nation, AssociatedBody = associatedBody };

            var participatingEntity = user.GetParticipatingEntity();

            Assert.AreEqual(associatedBody, participatingEntity);
            Assert.AreNotEqual(nation, participatingEntity);
        }

        /// <summary>
        /// Ensures that <see cref="User.NatoOrganisation"/> returns NHQC3S if the user
        /// is associated with a support staff team.
        /// </summary>
        [TestMethod]
        public void NatoOrganisation_SupportStaffUser_IsNhqc3s()
        {
            var user = UserModels.GetValidUser();
            user.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();

            Assert.AreEqual(User.NatoOrganisations.NHQC3S, user.NatoOrganisation);
        }

        /// <summary>
        /// Ensures that <see cref="User.NatoOrganisation"/> returns Other if the user
        /// is associated with a NATO body that is not a support staff team.
        /// </summary>
        [TestMethod]
        public void NatoOrganisation_NatoBodyUser_IsOther()
        {
            var user = UserModels.GetValidUser();
            user.AssociatedBody = DocumentOwnerModels.GetValidNatoBody(1);

            Assert.AreEqual(User.NatoOrganisations.Other, user.NatoOrganisation);
        }

        /// <summary>
        /// Ensures that <see cref="User.NatoOrganisation"/> returns null if the user
        /// is not associated with a NATO body or support staff team.
        /// </summary>
        [TestMethod]
        public void NatoOrganisation_NonNatoUser_Null()
        {
            var user = UserModels.GetValidUser();
            user.AssociatedBody = null;

            Assert.IsNull(user.NatoOrganisation);
        }
    }
}
