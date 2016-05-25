using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    [TestClass]
    public class DgwmDocumentCommentLineTests
    {
        /// <summary>
        /// Dummy string comment for use in tests
        /// </summary>
        private const string comment = "This is a test review line comment";

        /// <summary>
        /// Test that providing a null user produces an Argument Null Exception
        /// </summary>
        [TestMethod]
        public void TestNullUserReviewLine()
        {
            try
            {
                var commentLine = new DgwmWorkflowComment("This is a test comment", null);
                Assert.Fail(); // ArgumentNullException was not caught
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that providing a null comment produces an Argument Null Exception
        /// </summary>
        [TestMethod]
        public void TestNullCommentReviewLine()
        {
            try
            {
                var commentLine = new DgwmWorkflowComment(null, new User());
                Assert.Fail(); // ArgumentNullException was not caught
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("comment", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that providing a whitespace comment produces an Argument Null Exception
        /// </summary>
        [TestMethod]
        public void TestWhitespaceCommentReviewLine()
        {
            try
            {
                var commentLine = new DgwmWorkflowComment(string.Empty, new User());
                Assert.Fail(); // ArgumentNullException was not caught
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("comment", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that providing a comment string assigns it to the Comment property
        /// </summary>
        [TestMethod]
        public void TestReviewLineConstructorComment()
        {
            var user = UserModels.GetValidUser();
            var commentLine = new DgwmWorkflowComment(comment, user);

            Assert.AreEqual(comment, commentLine.Comment);
        }

        /// <summary>
        /// Test that providing a user assigns it to the User property
        /// </summary>
        [TestMethod]
        public void TestReviewLineConstructorUser()
        {
            var user = UserModels.GetValidUser();
            var commentLine = new DgwmWorkflowComment(comment, user);

            Assert.AreEqual(user, commentLine.User);
        }
    }
}
