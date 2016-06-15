using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Common.Extensions;

namespace Nato.Cms.Common.Tests.Extensions
{
    /// <summary>
    /// Extensions for the <see cref="object"/> class.
    /// </summary>
    [TestClass]
    public class ObjectExtensionsTests
    {
        /// <summary>
        /// Ensures that if an object is null, an <see cref="ArgumentException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void EnsureNotNull_IfArgumentNull_ThrowsArgumentException()
        {
            string value = null;
            try
            {
                value.EnsureNotNull(nameof(value));
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(nameof(value), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that if an object is null, populates the <see cref="ArgumentException"/> thrown with the correct
        /// <see cref="ArgumentException.ParamName"/> property.
        /// </summary>
        [TestMethod]
        public void EnsureNotNull_IfArgumentNull_ThrowsArgumentWithArgumentName()
        {
            string value = null;
            var valueName = "exampleValueName";

            try
            {
                value.EnsureNotNull(valueName);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(valueName, exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that if an object is not null, an <see cref="Exception"/> will not be thrown.
        /// </summary>
        [TestMethod]
        public void EnsureNotNull_IfArgumentNotNull_DoesNotThrowException()
        {
            string value = "Example text.";
            try
            {
                value.EnsureNotNull(nameof(value));
            }
            catch (Exception)
            {
                Assert.Fail($"{nameof(Exception)} thrown.");
            }
        }
    }
}
