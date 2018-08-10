using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="ImsDocument"/> extension methods.
    /// </summary>
    [TestClass]
    public class ImsDocumentExtensionsTests
    {
        /// <summary>
        /// Ensures that when calling GetDocumentCommentStatus() on an <see cref="ImsDocument"/> under a Comment Period, it returns true.
        /// </summary>
        [TestMethod]
        public void IsOpenForComments_UsingDocumentUnderCommentPeriod_ReturnsTrue()
        {
            var document = DocumentModels.GetValidImsmDocument() as ImsDocument;

            document.EndOfCommentOrSilence = DateTime.UtcNow.AddDays(1);
            document.ActionType = ImsDocumentActionType.CommentPeriod;

            Assert.IsTrue(document.IsOpenForComments(), "Returned false.");
        }

        /// <summary>
        /// Ensures that when calling GetDocumentCommentStatus() on an <see cref="ImsDocument"/> not under a Comment Period, it returns false.
        /// </summary>
        [TestMethod]
        public void IsOpenForComments_UsingDocumentNotUnderCommentPeriod_ReturnsFalse()
        {
            var document = DocumentModels.GetValidImsmDocument() as ImsDocument;

            document.EndOfCommentOrSilence = DateTime.UtcNow.AddDays(-5);
            document.ActionType = ImsDocumentActionType.None;

            Assert.IsFalse(document.IsOpenForComments(), "Returned true.");
        }
    }
}
