using System;
using System.Web.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.Tests.UserService
{
    /// <summary>
    /// Unit tests for <see cref="SystemUser"/>.
    /// </summary>
    [TestClass]
    public class SystemUserTests
    {
        /// <summary>
        /// Ensure that the <see cref="MembershipUser"/> is there.
        /// </summary>
        [TestMethod]
        public void ResetPassword_ForMembershipUserService_CheckItIsNotNull()
        {
            var userProfile = new Mock<IProfileService>();
            var user = new Mock<User>();
            var unitOfWork = new Mock<UnitOfWork>();
            var membershipService = new Mock<IMembershipService>();
            var systemUser = SystemUser.GetByUser(user.Object, membershipService.Object, userProfile.Object, unitOfWork.Object);

            try
            {
                systemUser.ResetPassword("]]Rnrg[&*wT&[-3$");
            }
            catch (NullReferenceException)
            {
                Assert.Fail($"Null check was not performed on {nameof(MembershipUser)}");
            }
        }

        /// <summary>
        /// Ensure that before the users password is reset, that the old password for the user is fetched.
        /// </summary>
        [TestMethod]
        public void ResetPassword_BeforeResetting_CallsMembershipResetPassword()
        {
            var mockMembershipUser = new Mock<MembershipUser>();
            mockMembershipUser.Setup(membershipUser => membershipUser.ResetPassword());
            mockMembershipUser.Setup(membershipUser => membershipUser.ChangePassword(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(true);

            var systemUser = new SystemUser(
                mockMembershipUser.Object,
                new Mock<IUserProfile>().Object,
                null,
                new Mock<UnitOfWork>().Object,
                new Mock<IMembershipService>().Object);

            systemUser.ResetPassword("]]Rnrg[&*wT&[-3$");

            mockMembershipUser.Verify(membershipUser => membershipUser.ResetPassword(), Times.Once);
        }

        /// <summary>
        /// Make sure ResetPassword() is called before ChangePassword().
        /// </summary>
        [TestMethod]
        public void ResetPassword_OnceResetPasswordIsCalled_CallsChangePassword()
        {
            var resetPassword = false;
            var changePassword = false;

            var mockMembershipUser = new Mock<MembershipUser>();

            mockMembershipUser.Setup(membershipUser => membershipUser.ResetPassword())
                .Callback(() => resetPassword = true);
            mockMembershipUser.Setup(membershipUser => membershipUser.ChangePassword(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(true)
                .Callback(() => changePassword = resetPassword);

            var systemUser = new SystemUser(
                mockMembershipUser.Object,
                new Mock<IUserProfile>().Object,
                null,
                new Mock<UnitOfWork>().Object,
                new Mock<IMembershipService>().Object);

            systemUser.ResetPassword("]]Rnrg[&*wT&[-3$");

            Assert.IsTrue(changePassword);
        }

        /// <summary>
        /// If the action to change password fails, throw a <see cref="MembershipPasswordException"/>.
        /// </summary>
        [TestMethod]
        public void ResetPassword_OnFailure_ThrowsMembershipPasswordException()
        {
            var mockMembershipUser = new Mock<MembershipUser>();
            mockMembershipUser.Setup(membershipUser => membershipUser.ResetPassword());
            mockMembershipUser.Setup(membershipUser => membershipUser.ChangePassword(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(false);

            var systemUser = new SystemUser(
                mockMembershipUser.Object,
                new Mock<IUserProfile>().Object,
                null,
                new Mock<UnitOfWork>().Object,
                new Mock<IMembershipService>().Object);

            try
            {
                systemUser.ResetPassword("]]Rnrg[&*wT&[-3$");
                Assert.Fail($"Reset password failed but did not throw a {nameof(MembershipPasswordException)}");
            }
            catch (MembershipPasswordException)
            {
                // Nothing to do here, expected behaviour was observed.
            }
        }
    }
}
