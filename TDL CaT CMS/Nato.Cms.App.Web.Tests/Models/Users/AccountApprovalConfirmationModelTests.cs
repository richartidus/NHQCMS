using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.App.Web.Models;

namespace Nato.Cms.App.Web.Tests.Models.Users
{
    /// <summary>
    /// Unit tests for the <see cref="AccountApprovalConfirmationModelTests"/>.
    /// </summary>
    [TestClass]
    public class AccountApprovalConfirmationModelTests
    {
        /// <summary>
        /// Ensures that the constructor throws a <see cref="ArgumentNullException"/>,
        /// if the provided <see cref="Account"/> is null.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenNullAccount_ThrowsArgumentNullException()
        {
            try
            {
                new AccountApprovalConfirmationModel(null, AccountRole.User, AccountApprovalActionType.Activate);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(nameof(Account), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the constructor sets the <see cref="AccountApprovalConfirmationModel.AccountId"/>
        /// from the <see cref="Account"/> provided.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenAccount_SetsAccountId()
        {
            const int accountId = 101;
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User, accountId);

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Activate);

            Assert.AreEqual(accountId, model.AccountId);
        }

        /// <summary>
        /// Ensures that the constructor sets the <see cref="AccountApprovalConfirmationModel.FirstName"/>
        /// from the <see cref="Account"/> provided.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenAccount_SetsFirstName()
        {
            const string accountFirstName = "John";
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            mockAccount.User.FirstName = accountFirstName;

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Activate);

            Assert.AreEqual(accountFirstName, model.FirstName);
        }

        /// <summary>
        /// Ensures that the constructor sets the <see cref="AccountApprovalConfirmationModel.LastName"/>
        /// from the <see cref="Account"/> provided.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenAccount_SetsLastName()
        {
            const string accountLastName = "Doe";
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            mockAccount.User.LastName = accountLastName;

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Approve);

            Assert.AreEqual(accountLastName, model.LastName);
        }

        /// <summary>
        /// Ensures that the constructor sets the <see cref="AccountApprovalConfirmationModel.Nationality"/>
        /// from the <see cref="Account"/> provided.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenAccount_SetsNationality()
        {
            const string nationality = "Example Nation";

            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            var nation = NationModels.GetValidNation();
            nation.Name = nationality;
            mockAccount.User.Nationality = nation;

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Approve);

            Assert.AreEqual(nationality, model.Nationality);
        }

        /// <summary>
        /// Ensures that the constructor sets <see cref="AccountApprovalConfirmationModel.WorkingEntity"/>
        /// from the <see cref="Account"/> provided.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenAccount_SetsWorkingEntity()
        {
            const Statuses workingEntity = Statuses.National;
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            mockAccount.User.Status = workingEntity;

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Approve);

            Assert.AreEqual(workingEntity, model.WorkingEntity);
        }

        /// <summary>
        /// Ensure that if the <see cref="User"/> is <see cref="Statuses.NATO"/>, and the 
        /// <see cref="User.AssociatedBody"/> is a Support Staff, the <see cref="AccountApprovalConfirmationModel.NatoOrganisation"/>
        /// is set to NHC3S.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenAccountWithNATOStatus_SetsNatoOrganisation()
        {
            const string natoOrganisation = "NHQC3S";
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            mockAccount.User.Status = Statuses.NATO;
            mockAccount.User.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Approve);

            Assert.IsTrue(mockAccount.User.IsNato());
            Assert.AreEqual(natoOrganisation, model.NatoOrganisation);
        }

        /// <summary>
        /// Ensure that if the <see cref="User"/> is not <see cref="Statuses.NATO"/>,
        /// the <see cref="AccountApprovalConfirmationModel.NatoOrganisation"/> is set to null.
        /// NHC3S.
        /// </summary>
        [TestMethod]
        public void Construct_GivenAccountWithNonNATOStatus_DoesNotSetNatoOrganisation()
        {
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            mockAccount.User.Status = Statuses.National;
            mockAccount.User.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Approve);

            Assert.IsFalse(mockAccount.User.IsNato());
            Assert.IsNull(model.NatoOrganisation);
        }

        /// <summary>
        /// Ensure that if the <see cref="User"/> is <see cref="Statuses.NATO"/>, and the 
        /// <see cref="User.AssociatedBody"/> is not a Support Staff, the <see cref="AccountApprovalConfirmationModel.NatoOrganisation"/> 
        /// is set to the <see cref="User.Organisation"/> name.
        /// </summary>
        [TestMethod]
        public void Construct_GivenAccountWithNATOStatusNonSupportStaff_SetsNatoOrganisation()
        {
            const string organisation = "Example Organisation";
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            mockAccount.User.Status = Statuses.NATO;
            mockAccount.User.Organisation = organisation;
            mockAccount.User.AssociatedBody = DocumentOwnerModels.GetValidNatoBody(1);

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Approve);

            Assert.IsTrue(mockAccount.User.IsNato());
            Assert.AreEqual(organisation, model.NatoOrganisation);
        }

        /// <summary>
        /// Ensures that providing an <see cref="Account"/> with a corresponding 
        /// <see cref="SupportStaff"/> sets the <see cref="AccountApprovalConfirmationModel.SupportStaff"/> field.
        /// /// </summary>
        [TestMethod]
        public void Construct_GivenAccountWithSupportStaff_SetsSupportStaff()
        {
            const string supportStaff = "Example Support Staff";
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            mockAccount.User.Status = Statuses.NATO;
            mockAccount.User.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();
            mockAccount.User.AssociatedBody.Name = supportStaff;

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Approve);

            Assert.IsTrue(mockAccount.User.IsNato());
            Assert.AreEqual(supportStaff, model.SupportStaff);
        }

        /// <summary>
        /// Ensures that if the provided <see cref="Account"/> does not have a <see cref="SupportStaff"/>
        /// then the <see cref="AccountApprovalConfirmationModel.SupportStaff"/> field is set to null.
        /// </summary>
        [TestMethod]
        public void Construct_GivenAccountWithoutSupportStaff_SetsSupportStaffToNull()
        {
            const string supportStaff = "Example Support Staff";
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            mockAccount.User.Status = Statuses.NATO;
            mockAccount.User.AssociatedBody = DocumentOwnerModels.GetValidNatoBody(1);
            mockAccount.User.AssociatedBody.Name = supportStaff;

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Approve);

            Assert.IsTrue(mockAccount.User.IsNato());
            Assert.IsNull(model.SupportStaff);
        }

        [TestMethod]
        public void Construct_GivenNonNATOAccount_SetsSupportStaffToNull()
        {
            const string supportStaff = "Example Support Staff";
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            mockAccount.User.Status = Statuses.National;
            mockAccount.User.AssociatedBody = DocumentOwnerModels.GetValidNatoBody(1);
            mockAccount.User.AssociatedBody.Name = supportStaff;

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Approve);

            Assert.IsFalse(mockAccount.User.IsNato());
            Assert.IsNull(model.SupportStaff);
        }

        /// <summary>
        /// Ensures that the provided <see cref="Account"/> sets the <see cref="AccountApprovalConfirmationModel.EmailAddress"/> field.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenAccount_SetsEmailAddress()
        {
            const string emailAddress = "example.user@example.com";
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);
            mockAccount.User.Email = emailAddress;

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, AccountApprovalActionType.Approve);

            Assert.AreEqual(emailAddress, model.EmailAddress);
        }

        /// <summary>
        /// Ensures that provided a <see cref="AccountApprovalActionType"/>, it will be set to the
        /// <see cref="AccountApprovalConfirmationModel.Action"/> field.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenApprovalType_SetsAction()
        {
            const AccountApprovalActionType approvalType = AccountApprovalActionType.Approve;
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);

            var model = new AccountApprovalConfirmationModel(mockAccount, AccountRole.User, approvalType);

            Assert.AreEqual(approvalType, model.Action);
        }

        /// <summary>
        /// Ensures that provided a <see cref="AccountRole"/>, it will be set to the
        /// <see cref="PendingAccountActionViewModel.ActualRole"/> field.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenAccountRole_SetsActualRole()
        {
            const AccountRole selectedRole = AccountRole.HeadOfDelegation;
            var mockAccount = AccountModels.GetValidAccount(AccountRole.User);

            var model = new AccountApprovalConfirmationModel(mockAccount, selectedRole, AccountApprovalActionType.Activate);

            Assert.AreEqual(selectedRole, model.ActualRole);
        }

        /// <summary>
        /// Ensure that if the <see cref="Account"/> is <see cref="Account.Approved"/>,
        /// the <see cref="PendingAccountActionViewModel.ActualRole"/> is set to its existing <see cref="Account.Role"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenAccountApproved_KeepsSelectedRole()
        {
            const AccountRole selectedRole = AccountRole.HeadOfDelegation;
            const AccountRole accountRole = AccountRole.User;

            var mockAccount = AccountModels.GetValidAccount(accountRole);
            mockAccount.Approved = true;

            var model = new AccountApprovalConfirmationModel(mockAccount, selectedRole, AccountApprovalActionType.Activate);

            Assert.AreEqual(accountRole, model.ActualRole);
        }
    }
}
