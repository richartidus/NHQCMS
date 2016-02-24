using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="PasswordReset"/> class.
    /// </summary>
    [TestClass]
    public class PasswordResetTests
    {
        /// <summary>
        /// Ensure that the Key is set in the Constructor.
        /// </summary>
        [TestMethod]
        public void PasswordReset_GivenKey_SetsKey()
        {
            var key = Guid.NewGuid().ToString();

            var passwordReset = new PasswordReset(key, DateTime.UtcNow, new User());

            Assert.AreEqual(key, passwordReset.Key);
        }

        /// <summary>
        /// Ensure that the Date is set in the Constructor.
        /// </summary>
        [TestMethod]
        public void PasswordReset_GivenDate_SetsDate()
        {
            var date = DateTime.UtcNow;

            var passwordReset = new PasswordReset(Guid.NewGuid().ToString(), date, new User());

            Assert.AreEqual(date, passwordReset.DateTime);
        }

        /// <summary>
        /// Ensure that the Key contains a value.
        /// </summary>
        [TestMethod]
        public void PasswordReset_KeyCannotBeEmpty_ThrowsArgumentException()
        {
            var key = string.Empty;

            try
            {
                new PasswordReset(key, DateTime.UtcNow, new User());
                Assert.Fail($"Did not throw {nameof(ArgumentException)}");
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// Ensure that the Key contains a value.
        /// </summary>
        [TestMethod]
        public void PasswordReset_KeyCannotBeWhiteSpace_ThrowsArgumentException()
        {
            var key = " ";

            try
            {
                new PasswordReset(key, DateTime.UtcNow, new User());
                Assert.Fail($"Did not throw {nameof(ArgumentException)}");
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// Ensure that the Key contains a value.
        /// </summary>
        [TestMethod]
        public void PasswordReset_HasMinimumLengthOf32_ThrowsArgumentException()
        {
            // 31.
            var key = "...............................";

            try
            {
                new PasswordReset(key, DateTime.UtcNow, new User());
                Assert.Fail($"Did not throw {nameof(ArgumentException)}");
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// Ensure that the <see cref="PasswordReset"/> cannot be initialized with a null user.
        /// </summary>
        [TestMethod]
        public void PasswordReset_GivenNullUser_ThrowsArgumentException()
        {
            try
            {
                new PasswordReset("superrandomkeykeykey", DateTime.UtcNow, null);
                Assert.Fail($"Did not throw {nameof(ArgumentException)}");
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }
    }
}
