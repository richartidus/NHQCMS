using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="UserExtensions"/>.
    /// </summary>
    [TestClass]
    public class UserExtensionTests
    {
        /// <summary>
        /// Ensures that when calling HasActiveAccount with a null user, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void HasActiveAccount_WithNullUser_ThrowsArgumentNullException()
        {
            var user = default(User);
            try
            {
                user.HasActiveAccount();
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling HasActiveAccount with a user with an active account, it returns true.
        /// </summary>
        [TestMethod]
        public void HasActiveAccount_WithUseWithAnActiveAccount_ReturnsTrue()
        {
            var user = UserModels.GetValidUserWithAccount(5);
            Assert.IsTrue(user.HasActiveAccount());
        }

        /// <summary>
        /// Ensures that when calling HasActiveAccount with a user without an active account, it returns false.
        /// </summary>
        [TestMethod]
        public void HasActiveAccount_WithUserWithoutAnActiveAccount_ReturnsFalse()
        {
            var user = UserModels.GetValidUser(5);
            var account = AccountModels.GetValidAccount();
            account.Status = AccountStatus.AwaitingApproval;
            user.Accounts.Add(account);
            Assert.IsFalse(user.HasActiveAccount());
        }

        /// <summary>
        /// Ensures that a valid status is returned.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithValidStatus_ReturnStatus()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = Enums.Statuses.Industry;

            const string expectedOutput = "Nation (GBR)";

            Assert.AreEqual(expectedOutput, mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that the appropriate string/abbreviation is returned when given an unknown status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithInvalidStatus_ReturnsStatusString()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = 0;
            Assert.AreEqual("Unknown", mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that the appropriate string/abbreviation is returned when given a valid status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithStatusAsNational_ReturnsStatusString()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = Enums.Statuses.National;
            Assert.AreEqual($"Nation ({mockUser.Nationality.Abbreviation})", mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that the appropriate string/abbreviation is returned when given a valid status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithStatusAsNATO_ReturnsStatusString()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = Enums.Statuses.NATO;
            Assert.AreEqual("NATO", mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that the appropriate string/abbreviation is returned when given a valid status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithStatusAsIndustry_ReturnsStatusString()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = Enums.Statuses.Industry;
            Assert.AreEqual($"Nation ({mockUser.Nationality.Abbreviation})", mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that the appropriate string/abbreviation is returned when given a valid status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithStatusAsMultinationalOrganisation_ReturnsStatusString()
        {
            var mockUser = UserModels.GetValidUser(395);
            var multiNationalOrganisation = MultinationalOrganisationModels.GetValidMultinationalOrganisation();
            mockUser.MultinationalOrganisation = multiNationalOrganisation;
            mockUser.Status = Enums.Statuses.MultinationalOrganisation;
            Assert.AreEqual($"Multi-National ({mockUser.MultinationalOrganisation.Abbreviation})", mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that the Head of Delegations for the user is returned.
        /// </summary>
        [TestMethod]
        public void GetHeadOfDelegates_WithValidUser_ReturnsHeadOfDelegatesForUser()
        {
            var mockUser = UserModels.GetValidUser(5);
            var group = GroupModels.GetValidGroup();
            var hod = AccountModels.CreateUserAccountLinkedToGroup(group);
            hod.Role = AccountRole.HeadOfDelegation;
            hod.Status = AccountStatus.Activated;
            mockUser.Accounts.Add(
                new Account()
                {
                    Role = AccountRole.User,
                    Status = AccountStatus.Activated,
                    Group = group
                });

            group.Accounts.Add(mockUser.Accounts.FirstOrDefault());
            group.Accounts.Add(hod);

            var returnedHod = mockUser.GetHeadOfDelegates();

            Assert.AreEqual(hod, returnedHod.First());
        }

        /// <summary>
        /// Ensures that calling the <see cref="UserExtensions.SetArchivedEmail(User)"/> method sets email using the Id property.
        /// </summary>
        [TestMethod]
        public void SetArchivedEmail_WithUser_SetsId()
        {
            const int userId = 5325;
            var mockUser = UserModels.GetValidUser(userId);

            mockUser.SetArchivedEmail();

            Assert.AreEqual($"ArchivedUser{userId}@example.com", mockUser.Email);
        }
    }
}
