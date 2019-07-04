using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.Documents
{
    /// <summary>
    /// Tests for the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel"/> model.
    /// </summary>
    [TestClass]
    public class DocumentUnderCommentOrSilenceDisplayViewModelTests
    {
        /// <summary>
        /// Ensures that if null is provided to the constructor, an <see cref="ArgumentNullException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocument", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided, the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.DocumentId"/>
        /// property is set.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocument_SetsId()
        {
            const int id = 537;
            var imsDocument = DocumentModels.GetValidAc322DocumentModel(id);
            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);

            Assert.AreEqual(id, viewModel.DocumentId);
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided, the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.DocumentNumber"/>
        /// property is set.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocument_SetsDocumentNumber()
        {
            var imsDocument = DocumentModels.GetValidAc322DocumentModel();
            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);

            Assert.AreEqual(imsDocument.DocumentNumber, viewModel.DocumentNumber);
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided, the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.Title"/>
        /// property is set.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocument_SetsTitle()
        {
            const string title = "EXAMPLE DOCUMENT";
            var imsDocument = DocumentModels.GetValidAc322DocumentModel();
            imsDocument.Title = title;
            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);

            Assert.AreEqual(title, viewModel.Title);
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided, the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.EndOfCommentPeriodOrSilenceProcedure"/>
        /// property is set.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocumentWithEndOfCommentOrSilence_SetsEndOfCommentOrSilence()
        {
            var endOfCommentOrSilence = DateTimeOffset.UtcNow;
            var imsDocument = DocumentModels.GetValidAc322DocumentModel();
            imsDocument.EndOfCommentOrSilence = endOfCommentOrSilence;

            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);

            Assert.AreEqual(endOfCommentOrSilence, viewModel.EndOfCommentPeriodOrSilenceProcedure);
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided, the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.DocumentId"/>
        /// property is set to the default value of a <see cref="DateTime"/> if the property is null.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocumentWithoutEndOfCommentOrSilence_SetsNullEndOfCommentOrSilence()
        {
            var imsDocument = DocumentModels.GetValidAc322DocumentModel();
            imsDocument.EndOfCommentOrSilence = null;

            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);

            Assert.AreEqual(default(DateTime), viewModel.EndOfCommentPeriodOrSilenceProcedure);
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided, the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.ActionType"/>
        /// property is set.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocument_SetsActionType()
        {
            const ImsDocumentActionType actionType = ImsDocumentActionType.UnderSilence;
            var imsDocument = DocumentModels.GetValidAc322DocumentModel();
            imsDocument.ActionType = ImsDocumentActionType.UnderSilence;

            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);

            Assert.AreEqual(actionType, viewModel.ActionType);
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided, the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.ActionOfficers"/>
        /// property is set.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocument_SetsActionOfficers()
        {
            var imsDocument = DocumentModels.GetValidAc322DocumentModel();
            imsDocument.ActionOfficers = new List<User>()
            {
                UserModels.GetValidUserWithAccount(1),
                UserModels.GetValidUserWithAccount(2),
                UserModels.GetValidUserWithAccount(3)
            };

            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);
            var displayNames = imsDocument.ActionOfficers
                .Select(officer => officer.DisplayName);

            CollectionAssert.AreEquivalent(displayNames.ToList(), viewModel.ActionOfficers.ToList());
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided, the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.Status"/>
        /// property is set.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocument_SetsStatus()
        {
            var imsDocument = DocumentModels.GetValidAc322DocumentModel();
            var status = imsDocument.Revisions.First().Status.GetPublishedOrDraftStatus();

            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);

            Assert.AreEqual(status, viewModel.Status);
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided, the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.SilenceBroken"/>
        /// property is set.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocument_SetsSilenceBroken()
        {
            const bool silenceBroken = true;
            var imsDocument = DocumentModels.GetValidAc322DocumentModel();
            imsDocument.SilenceBroken = silenceBroken;

            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);

            Assert.AreEqual(silenceBroken, viewModel.SilenceBroken);
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided and the <see cref="ImsDocument.SilenceBroken"/> is set to false,
        /// the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.ActionTypeString"/> property is set.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocumentWithNoSilenceBroken_GetsActionString()
        {
            var imsDocument = DocumentModels.GetValidAc322DocumentModel();
            imsDocument.SilenceBroken = false;
            imsDocument.ActionType = ImsDocumentActionType.CommentPeriod;

            var expectedValue = EnumHelper.GetValueDisplayName<ImsDocumentActionType>(imsDocument.ActionType);
            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);

            Assert.AreEqual(expectedValue, viewModel.ActionTypeString);
        }

        /// <summary>
        /// Ensure that if a <see cref="ImsDocument"/> is provided and the <see cref="ImsDocument.SilenceBroken"/> is set to true,
        /// the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel.ActionTypeString"/> property is set, and 'Silence Broken' appended.
        /// </summary>
        [TestMethod]
        public void DocumentUnderCommentOrSilenceDisplayViewModel_GivenDocumentWithSilenceBroken_GetsActionString()
        {
            var imsDocument = DocumentModels.GetValidAc322DocumentModel();
            imsDocument.SilenceBroken = true;
            imsDocument.ActionType = ImsDocumentActionType.UnderSilence;

            var expectedValue = $"{EnumHelper.GetValueDisplayName<ImsDocumentActionType>(imsDocument.ActionType)} - Silence Broken";
            var viewModel = new DocumentUnderCommentOrSilenceDisplayViewModel(imsDocument);

            Assert.AreEqual(expectedValue, viewModel.ActionTypeString);
        }
    }
}
