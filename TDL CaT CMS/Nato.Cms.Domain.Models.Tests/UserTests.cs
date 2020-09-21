using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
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
        public void LastName_Valid_Stores()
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
        public void LastName_Whitespace_Trims()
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
        public void FirstName_Valid_Stores()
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
        public void FirstName_Whitespace_Trims()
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
        public void Organisation_Valid_Stores()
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
        public void Organisation_Whitespace_Trims()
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
        public void Position_Valid_Stores()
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
        public void Position_Whitespace_Trims()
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
        public void Email_Invalid_Throws()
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
        public void Email_Valid_Stores()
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
        public void Email_Whitespace_Trims()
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
        public void AdditionalEmail_Invalid_Throws()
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
        public void AdditionalEmail_Valid_Stores()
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
        public void AdditionalEmail_Whitespace_Trims()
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
        public void Phone_Invalid_Throws()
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
        public void Phone_Valid_Stores()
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
        public void Phone_Whitespace_Trims()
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
        public void Fax_Invalid_Throws()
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
        public void Fax_Valid_Stores()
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
        public void Fax_Whitespace_Trims()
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
        public void AddressLine1_Valid_Stores()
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
        public void AddressLine1_Whitespace_Trims()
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
        public void AddressLine2_Valid_Stores()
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
        public void AddressLine2_Whitespace_Trims()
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
        public void AddressLine3_Valid_Stores()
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
        public void AddressLine3_Whitespace_Trims()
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
        public void ZipCode_Valid_Stores()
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
        public void ZipCode_Whitespace_Trims()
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
        public void State_Valid_Stores()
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
        public void State_Whitespace_Trims()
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
        public void SuperUser_Valid_Stores()
        {
            var expectedValue = true;

            var user = new User { SuperUser = expectedValue };
            Assert.AreEqual(expectedValue, user.SuperUser);
        }

        /// <summary>
        /// Ensures that <see cref="User.GetUserOwner()"/> returns the nation when
        /// the user does not have an associated body.
        /// </summary>
        [TestMethod]
        public void Owner_WithoutAssociatedBody_IsNation()
        {
            var nation = new Nation("Test Nation");
            var user = new User { Nationality = nation };

            var participatingEntity = user.GetUserOwner();

            Assert.AreEqual(nation, participatingEntity);
        }

        /// <summary>
        /// Ensures that the <see cref="User.GetDocumentOwner(Group)"/> method returns the
        /// <see cref="AdditionalAccountRole"/> if it has the role within the provided <see cref="Group"/>.
        /// </summary>
        [TestMethod]
        public void Owner_GivenGroupAndAdditionalRole_ReturnsAdditionalRole()
        {
            var additionalRole = AdditionalAccountRoleModels.GetValidAdditionalAccountRole("Secretary", AdditionalRole.Secretary, 1);
            var group = new Group("Test Group");
            var account = AccountModels.CreateUserAccountLinkedToGroup(group);
            account.AdditionalAccountRole = additionalRole;

            Assert.AreEqual(additionalRole, account.User.GetDocumentOwner(account.Group));
        }

        /// <summary>
        /// Ensures that if the <see cref="User.GetDocumentOwner(Group)"/> does not have a
        /// <see cref="AdditionalAccountRole"/> associated, the <see cref="User.GetUserOwner()"/>
        /// result is returned.
        /// </summary>
        [TestMethod]
        public void Owner_GivenGroupAndNoAdditionalRole_ReturnsOwner()
        {
            var group = new Group("Test Group");
            var account = AccountModels.CreateUserAccountLinkedToGroup(group);
            account.AdditionalAccountRole = null;

            Assert.AreEqual(account.User.GetUserOwner(), account.User.GetDocumentOwner(account.Group));
        }

        /// <summary>
        /// Ensures that <see cref="User.GetUserOwner"/> returns the associated body
        /// when the user has one.
        /// </summary>
        [TestMethod]
        public void Owner_WithAssociatedBody_IsAssociatedBody()
        {
            var nation = new Nation("Test Nation");
            var associatedBody = new NatoBody("Allied Command Operations");
            var user = new User { Nationality = nation, AssociatedBody = associatedBody };

            var participatingEntity = user.GetUserOwner();

            Assert.AreEqual(associatedBody, participatingEntity);
            Assert.AreNotEqual(nation, participatingEntity);
        }

        /// <summary>
        /// Ensures that the <see cref="User.OrganisationId"/> is set to the Agency Id of the user,
        /// if set.
        /// </summary>
        [TestMethod]
        public void OrganisationId_GivenNotNullAgency_SetsOrganisationIdToAgencyId()
        {
            var user = UserModels.GetValidUser();
            user.NatoAgency = NatoAgencyModels.GetValidNatoAgency();

            Assert.AreEqual(user.NatoAgency.Id, user.OrganisationId);
        }

        /// <summary>
        /// Ensures that the <see cref="User.OrganisationId"/> is set to the <see cref="NatoOrganisations.NHQC3S"/>
        /// if the <see cref="User.AssociatedBody"/> is a <see cref="SupportStaff"/>.
        /// </summary>
        [TestMethod]
        public void OrganisationId_GivenSupportStaffAssociatedBody_SetsOrganisationIdToNhqc3s()
        {
            var user = UserModels.GetValidUser();
            user.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();

            Assert.AreEqual((int)NatoOrganisations.NHQC3S, user.OrganisationId);
        }

        /// <summary>
        /// Ensures that the <see cref="User.OrganisationId"/> is set to the <see cref="User.AssociatedBody"/> value,
        /// if the <see cref="User.AssociatedBody"/> is set but is not a <see cref="SupportStaff"/>.
        /// </summary>
        [TestMethod]
        public void OrganisationId_GivenAssociatedBodyNotSupportStaff_SetsorganisationIdToAssociatedBody()
        {
            var user = UserModels.GetValidUser();
            user.AssociatedBody = DocumentOwnerModels.GetValidNatoBody(1);

            Assert.AreEqual(user.AssociatedBody.Id, user.OrganisationId);
        }

        /// <summary>
        /// Ensures that the <see cref="User.OrganisationId"/> is set to null if the <see cref="User.AssociatedBody"/>
        /// and <see cref="User.NatoAgency"/> is set to null.
        /// </summary>
        [TestMethod]
        public void Organisationid_GivenNullAssociatedBodyAndAgency_ReturnsNull()
        {
            var user = UserModels.GetValidUser();
            user.AssociatedBody = null;
            user.NatoAgency = null;

            Assert.IsNull(user.OrganisationId);
        }

        /// <summary>
        /// Ensures that <see cref="User.NatoGrade"/> throws if a non-NATO grade is set.
        /// </summary>
        [TestMethod]
        public void NatoGrade_NonNatoGrade_Throws()
        {
            var user = new User();

            try
            {
                user.NatoGrade = NatoRankTitleModels.GetValidTitle();
                Assert.Fail($"{nameof(User.NatoGrade)} did not throw {nameof(ArgumentException)}.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(User.NatoGrade), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="User.NatoGrade"/> allows null to be set.
        /// </summary>
        [TestMethod]
        public void NatoGrade_Null_Stores()
        {
            var user = new User
            {
                NatoGrade = null
            };

            Assert.IsNull(user.NatoGrade);
        }

        /// <summary>
        /// Ensures that <see cref="User.NatoGrade"/> allows valid values to be set.
        /// </summary>
        [TestMethod]
        public void NatoGrade_Valid_Stores()
        {
            var natoGrade = NatoRankTitleModels.GetValidNatoGrade();

            var user = new User
            {
                NatoGrade = natoGrade
            };

            Assert.AreEqual(natoGrade, user.NatoGrade);
        }

        /// <summary>
        /// Ensures that if the <see cref="User.Status"/> property is not set to <see cref="Statuses.NATO"/>,
        /// the <see cref="User.IsNato"/> method returns false.
        /// </summary>
        [TestMethod]
        public void IsNato_GivenNonNatoStatus_ReturnsFalse()
        {
            var user = new User
            {
                Status = Statuses.Industry
            };

            Assert.IsFalse(user.IsNato());
        }

        /// <summary>
        /// Ensures that if the <see cref="User.Status"/> property is set to <see cref="Statuses.NATO"/>,
        /// the <see cref="User.IsNato"/> method returns true.
        /// </summary>
        [TestMethod]
        public void IsNato_GivenNatoStatus_ReturnsTrue()
        {
            var user = new User
            {
                Status = Statuses.NATO
            };

            Assert.IsTrue(user.IsNato());
        }

        /// <summary>
        /// Ensures that calling the <see cref="User.SetArchivedEmail()"/> method sets email using the Id property.
        /// </summary>
        [TestMethod]
        public void SetArchivedEmail_WithUser_SetsId()
        {
            const int userId = 5325;
            var mockUser = UserModels.GetValidUser(userId);

            mockUser.SetArchivedEmail();

            Assert.AreEqual($"user{userId}@domain.invalid", mockUser.Email);
        }
    }
}
