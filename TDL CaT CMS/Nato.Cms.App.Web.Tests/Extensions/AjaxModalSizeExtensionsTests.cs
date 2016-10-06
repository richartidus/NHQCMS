using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Extensions;

namespace Nato.Cms.App.Web.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="AjaxModalSizeExtensions"/> class.
    /// </summary>
    [TestClass]
    public class AjaxModalSizeExtensionsTests
    {
        /// <summary>
        /// Ensures that the <see cref="AjaxModalSize.Small"/> returns the correct CSS class.
        /// </summary>
        [TestMethod]
        public void GetCssClass_GivenSmall_ReturnsClass()
        {
            const string expectedCssClass = "modal-sm";
            var modalSize = AjaxModalSize.Small;

            Assert.AreEqual(expectedCssClass, modalSize.GetCssClass());
        }

        /// <summary>
        /// Ensures that the <see cref="AjaxModalSize.Large"/> returns the correct CSS class.
        /// </summary>
        [TestMethod]
        public void GetCssClass_GivenLarge_ReturnsClass()
        {
            const string expectedCssClass = "modal-lg";
            var modalSize = AjaxModalSize.Large;

            Assert.AreEqual(expectedCssClass, modalSize.GetCssClass());
        }

        /// <summary>
        /// Ensures that the <see cref="AjaxModalSize.Medium"/> returns no CSS class.
        /// </summary>
        [TestMethod]
        public void GetCssClass_GivenMedium_ReturnsClass()
        {
            const string expectedCssClass = "";
            var modalSize = AjaxModalSize.Medium;

            Assert.AreEqual(expectedCssClass, modalSize.GetCssClass());
        }
    }
}
