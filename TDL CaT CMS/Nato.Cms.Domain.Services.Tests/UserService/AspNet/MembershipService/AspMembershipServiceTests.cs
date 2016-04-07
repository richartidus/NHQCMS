using System;
using System.Web.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;

namespace Nato.Cms.Domain.Services.Tests.UserService.AspNet.MembershipService
{
    /// <summary>
    /// Unit tests for <see cref="AspMembershipService"/>.
    /// </summary>
    [TestClass]
    public class AspMembershipServiceTests
    {
        /// <summary>
        /// Instance of the service to test against.
        /// </summary>
        private IMembershipService _membershipService = new AspMembershipService();

        /// <summary>
        /// Ensure that the <see cref="MembershipUser"/> is there.
        /// </summary>
        [TestMethod]
        public void ResetPassword_ForMembershipUserService_CheckItIsNotNull()
        {
            try
            {
                _membershipService.ResetPassword(null, "]]Rnrg[&*wT&[-3$");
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

            _membershipService.ResetPassword(mockMembershipUser.Object, "]]Rnrg[&*wT&[-3$");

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

            _membershipService.ResetPassword(mockMembershipUser.Object, "]]Rnrg[&*wT&[-3$");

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

            try
            {
                _membershipService.ResetPassword(mockMembershipUser.Object, "]]Rnrg[&*wT&[-3$");
                Assert.Fail($"Reset password failed but did not throw a {nameof(MembershipPasswordException)}");
            }
            catch (MembershipPasswordException)
            {
                // Nothing to do here, expected behaviour was observed.
            }
        }
    }
}
