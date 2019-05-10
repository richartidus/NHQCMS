using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="AssignNewUserContext"/> extension methods.
    /// </summary>
    [TestClass]
    public class AssignNewUserContextExtensionsTests
    {
        /// <summary>
        /// Ensures that when calling IsNewGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewDirector, it returns true.
        /// </summary>
        [TestMethod]
        public void IsNewGlobalRole_GivenNewDirector_ReturnsTrue()
        {
            Assert.IsTrue(AssignNewUserContext.NewDirector.IsNewGlobalRole());
        }

        /// <summary>
        /// Ensures that when calling IsNewGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewDeputyDirector, it returns true.
        /// </summary>
        [TestMethod]
        public void IsNewGlobalRole_GivenNewDeputyDirector_ReturnsTrue()
        {
            Assert.IsTrue(AssignNewUserContext.NewDeputyDirector.IsNewGlobalRole());
        }

        /// <summary>
        /// Ensures that when calling IsNewGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewNationalCoViceChairman, it returns true.
        /// </summary>
        [TestMethod]
        public void IsNewGlobalRole_GivenNewNationalCoViceChairman_ReturnsTrue()
        {
            Assert.IsTrue(AssignNewUserContext.NewNationalCoViceChairman.IsNewGlobalRole());
        }

        /// <summary>
        /// Ensures that when calling IsNewGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewDgims, it returns true.
        /// </summary>
        [TestMethod]
        public void IsNewGlobalRole_GivenNewDgims_ReturnsTrue()
        {
            Assert.IsTrue(AssignNewUserContext.NewDgims.IsNewGlobalRole());
        }

        /// <summary>
        /// Ensures that when calling IsNewGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewIHubPublisher, it returns true.
        /// </summary>
        [TestMethod]
        public void IsNewGlobalRole_GivenNewIHubPublisher_ReturnsTrue()
        {
            Assert.IsTrue(AssignNewUserContext.NewiHubPublisher.IsNewGlobalRole());
        }

        /// <summary>
        /// Ensures that when calling IsNewGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewDocumentOriginator, it returns false.
        /// </summary>
        [TestMethod]
        public void IsNewGlobalRole_GivenNewDocumentOriginator_ReturnsFalse()
        {
            Assert.IsFalse(AssignNewUserContext.NewDocumentOriginator.IsNewGlobalRole());
        }

        /// <summary>
        /// Ensures that when calling ToGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewDirector, it returns true.
        /// </summary>
        [TestMethod]
        public void ToGlobalRole_GivenNewDirector_ReturnsDirector()
        {
            Assert.AreEqual(AssignNewUserContext.NewDirector.ToGlobalRole(), GlobalRole.Director);
        }

        /// <summary>
        /// Ensures that when calling ToGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewDeputyDirector, it returns true.
        /// </summary>
        [TestMethod]
        public void ToGlobalRole_GivenNewDeputyDirector_ReturnsDeputyDirector()
        {
            Assert.AreEqual(AssignNewUserContext.NewDeputyDirector.ToGlobalRole(), GlobalRole.DeputyDirector);
        }

        /// <summary>
        /// Ensures that when calling ToGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewNationalCoViceChairman, it returns true.
        /// </summary>
        [TestMethod]
        public void ToGlobalRole_GivenNewNationalCoViceChairman_ReturnsNationalCoViceChairman()
        {
            Assert.AreEqual(AssignNewUserContext.NewNationalCoViceChairman.ToGlobalRole(), GlobalRole.NationalCoViceChairman);
        }

        /// <summary>
        /// Ensures that when calling ToGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewDgims, it returns true.
        /// </summary>
        [TestMethod]
        public void ToGlobalRole_GivenNewDgims_ReturnsDgims()
        {
            Assert.AreEqual(AssignNewUserContext.NewDgims.ToGlobalRole(), GlobalRole.Dgims);
        }

        /// <summary>
        /// Ensures that when calling ToGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewIHubPublisher, it returns true.
        /// </summary>
        [TestMethod]
        public void ToGlobalRole_GivenNewIHubPublisher_ReturnsIHubPublisher()
        {
            Assert.AreEqual(AssignNewUserContext.NewiHubPublisher.ToGlobalRole(), GlobalRole.iHubPublishing);
        }

        /// <summary>
        /// Ensures that when calling ToGlobalRole() on an <see cref="AssignNewUserContext"/> that is set to NewDocumentOriginator, it throws an <see cref="InvalidOperationException"/>.
        /// </summary>
        [TestMethod]
        public void ToGlobalRole_GivenNewDocumentOriginator_ThrowsInvalidOperationException()
        {
            try
            {
                var globalRole = AssignNewUserContext.NewDocumentOriginator.ToGlobalRole();
                Assert.Fail($"{nameof(InvalidOperationException)} was not thrown.");
            }
            catch (InvalidOperationException)
            {
                // Nothing to do, expected behaviour was observed.
            }
        }
    }
}
