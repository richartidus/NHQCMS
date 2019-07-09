using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.DocumentService.Extensions;

namespace Nato.Cms.App.Web.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="ImsDocument"/> extension methods.
    /// </summary>
    [TestClass]
    public class ImsDocumentExtensionsTests
    {
        /// <summary>
        /// Ensures that when calling IsOpenForComments() on a null <see cref="ImsDocument"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IsOpenForComment_UsingNullDocument_ThrowsArgumentNullException()
        {
            var document = default(ImsDocument);
            try
            {
                var openForComment = document.IsOpenForComments();
                Assert.Fail(nameof(ArgumentNullException), "Not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocument", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling IsOpenForComments() on an <see cref="ImsDocument"/> under a Comment Period, it returns true.
        /// </summary>
        [TestMethod]
        public void IsOpenForComments_UsingDocumentUnderCommentPeriod_ReturnsTrue()
        {
            var document = DocumentModels.GetValidImsmDocument() as ImsDocument;

            document.EndOfCommentOrSilence = DateTimeOffset.UtcNow.AddDays(1);
            document.ActionType = ImsDocumentActionType.CommentPeriod;

            Assert.IsTrue(document.IsOpenForComments(), "Returned false.");
        }

        /// <summary>
        /// Ensures that when calling IsOpenForComments() on an <see cref="ImsDocument"/> not under a Comment Period, it returns false.
        /// </summary>
        [TestMethod]
        public void IsOpenForComments_UsingDocumentNotUnderCommentPeriod_ReturnsFalse()
        {
            var document = DocumentModels.GetValidImsmDocument() as ImsDocument;

            document.EndOfCommentOrSilence = DateTimeOffset.UtcNow.AddDays(-5);
            document.ActionType = ImsDocumentActionType.None;

            Assert.IsFalse(document.IsOpenForComments(), "Returned true.");
        }

        /// <summary>
        /// Ensures that when calling IsActionOfficer() on a null <see cref="ImsDocument"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IsActionOfficer_UsingNullDocument_ThrowsArgumentNullException()
        {
            var document = default(ImsDocument);
            var user = UserModels.GetValidUserWithAccount(5);
            try
            {
                document.IsActionOfficer(user);
                Assert.Fail(nameof(ArgumentNullException), "Not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocument", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling IsActionOfficer() on an <see cref="ImsDocument"/> given a null <see cref="User"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IsActionOfficer_GivenNullUser_ThrowsArgumentNullException()
        {
            var document = DocumentModels.GetValidImsmDocument() as ImsDocument;
            try
            {
                document.IsActionOfficer(null);
                Assert.Fail(nameof(ArgumentNullException), "Not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the IsActionOfficer() method on an <see cref="ImsDocument"/> where the ActionOfficers are null, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IsActionOfficer_UsingDocumentWithNullActionOfficers_ThrowsArgumentNullException()
        {
            var document = DocumentModels.GetValidImsmDocument() as ImsDocument;
            document.ActionOfficers = null;
            var user = UserModels.GetValidUserWithAccount(5);
            try
            {
                document.IsActionOfficer(user);
                Assert.Fail(nameof(ArgumentNullException), "Not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("ActionOfficers", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the IsActionOfficer() on an <see cref="ImsDocument"/> where the given <see cref="User"/> is an action officer, it returns true.
        /// </summary>
        [TestMethod]
        public void IsActionOfficer_UsingDocumentWithUserAsActionOfficer_ReturnsTrue()
        {
            var document = DocumentModels.GetValidImsmDocument() as ImsDocument;
            document.ActionOfficers = new List<User>();

            var user = UserModels.GetValidUserWithAccount(5);
            document.ActionOfficers.Add(user);

            Assert.IsTrue(document.IsActionOfficer(user));
        }

        /// <summary>
        /// Ensures taht when calling IsActionOfficer() on an <see cref="ImsDocument"/> where the given <see cref="User"/> is not an action officer, it returns false.
        /// </summary>
        [TestMethod]
        public void IsActionOfficer_UsingDocumentWithUserNotAsActionOfficer_ReturnsFalse()
        {
            var document = DocumentModels.GetValidImsmDocument() as ImsDocument;

            var user = UserModels.GetValidUserWithAccount(5);

            Assert.IsFalse(document.IsActionOfficer(user));
        }

        /// <summary>
        /// Ensures that when calling IsOriginator() on a null <see cref="ImsDocument"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IsOriginator_UsingNullDocument_ThrowsArgumentNullException()
        {
            var document = default(ImsDocument);
            var user = UserModels.GetValidUserWithAccount(5);
            try
            {
                document.IsOriginator(user);
                Assert.Fail(nameof(ArgumentNullException), "Not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocument", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling IsOriginator() on an <see cref="ImsDocument"/> given a null <see cref="User"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IsOriginator_GivenNullUser_ThrowsArgumentNullException()
        {
            var document = DocumentModels.GetValidImsmDocument() as ImsDocument;
            try
            {
                document.IsOriginator(null);
                Assert.Fail(nameof(ArgumentNullException), "Not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the IsOriginator() on an <see cref="ImsDocument"/> where the given <see cref="User"/> is an action officer, it returns true.
        /// </summary>
        [TestMethod]
        public void IsOriginator_UsingDocumentWithUserAsOriginator_ReturnsTrue()
        {
            var user = UserModels.GetValidUserWithAccount(5);
            var document = new ImsmDocument(
                GroupModels.GetValidGroup(),
                user,
                "Document",
                DocumentOwnerModels.GetValidNatoBody(1),
                DocumentTypeModels.GetValidImsDocumentType());

            Assert.IsTrue(document.IsOriginator(user));
        }

        /// <summary>
        /// Ensures taht when calling IsOriginator() on an <see cref="ImsDocument"/> where the given <see cref="User"/> is not an action officer, it returns false.
        /// </summary>
        [TestMethod]
        public void IsOriginator_UsingDocumentWithUserNotAsOriginator_ReturnsFalse()
        {
            var user = UserModels.GetValidUserWithAccount(5);
            var document = new ImsmDocument(
                GroupModels.GetValidGroup(),
                UserModels.GetValidUserWithAccount(),
                "Document",
                DocumentOwnerModels.GetValidNatoBody(1),
                DocumentTypeModels.GetValidImsDocumentType());

            Assert.IsFalse(document.IsOriginator(user));
        }
    }
}
