using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Extensions.Documents;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="ImsDocumentActionType"/> extension methods.
    /// </summary>
    [TestClass]
    public class ImsDocumentActionTypeExtensionsTests
    {
        /// <summary>
        /// Ensures that when using GetName() when the ActionType is CommentPeriod, it returns 'Comment Period'.
        /// </summary>
        [TestMethod]
        public void GetName_WhenActionTypeIsCommentPeriod_ReturnsCommentPeriod()
        {
            // Arrange.
            var document = DocumentModels.GetValidImsmDocument();
            document.ActionType = ImsDocumentActionType.CommentPeriod;

            // Act.
            var output = document.ActionType.GetName();

            // Assert.
            Assert.AreEqual("Comment Period", output);
        }

        /// <summary>
        /// Ensures that when using GetName() when the ActionType is UnderSilence, it returns 'Silence Procedure'.
        /// </summary>
        [TestMethod]
        public void GetName_WhenActionTypeIsUnderSilence_ReturnsSilenceProcedure()
        {
            // Arrange.
            var document = DocumentModels.GetValidImsmDocument();
            document.ActionType = ImsDocumentActionType.UnderSilence;

            // Act.
            var output = document.ActionType.GetName();

            // Assert.
            Assert.AreEqual("Silence Procedure", output);
        }

        /// <summary>
        /// Ensures that when using GetName() when the ActionType is None, it returns 'No Action'.
        /// </summary>
        [TestMethod]
        public void GetName_WhenActionTypeIsNone_ReturnsNoAction()
        {
            // Arrange.
            var document = DocumentModels.GetValidImsmDocument();
            document.ActionType = ImsDocumentActionType.None;

            // Act.
            var output = document.ActionType.GetName();

            // Assert.
            Assert.AreEqual("No Action", output);
        }
    }
}
