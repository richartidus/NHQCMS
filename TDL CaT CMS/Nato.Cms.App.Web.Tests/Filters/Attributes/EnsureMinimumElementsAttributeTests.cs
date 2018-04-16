using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Filters.Validation;

namespace Nato.Cms.App.Web.Tests.Filters.Attributes
{
    /// <summary>
    /// Tests for the <see cref="EnsureMinimumElementsAttribute"/>.
    /// </summary>
    [TestClass]
    public class EnsureMinimumElementsAttributeTests
    {
        /// <summary>
        /// Ensure that an empty list returns false on IsValid.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenNoItemsInList_ReturnsFalse()
        {
            // Arrange.
            var requiredListAttribute = new EnsureMinimumElementsAttribute(1);

            // Act.
            var actual = requiredListAttribute.IsValid(new List<string>());

            // Assert.
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Ensure that a populated list returns true on IsValid.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenItemsInList_ReturnsTrue()
        {
            // Arrange.
            var requiredListAttribute = new EnsureMinimumElementsAttribute(1);

            // Act.
            var actual = requiredListAttribute.IsValid(new List<string> { "something" });

            // Assert.
            Assert.IsTrue(actual);
        }
    }
}
