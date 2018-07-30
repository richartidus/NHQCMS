using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Builders.DocumentActionComments;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Tests.Builders.DocumentActionComments
{
    /// <summary>
    /// Tests for the <see cref="DocumentActionCommentViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DocumentActionCommentViewModelBuilderTests
    {
        /// <summary>
        /// Constant for the number of <see cref="DocumentActionComment"/>s to get.
        /// </summary>
        private const int _commentsCount = 5;

        /// <summary>
        /// Service for interaction with <see cref="DocumentActionComment"/> entities.
        /// </summary>
        private Mock<IDocumentActionCommentService> _documentActionCommentService;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private Mock<IImsDocumentService> _imsDocumentService;

        /// <summary>
        /// The <see cref="DocumentActionCommentViewModelBuilder"/> to test.
        /// </summary>
        private DocumentActionCommentViewModelBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _documentActionCommentService = new Mock<IDocumentActionCommentService>();
            _imsDocumentService = new Mock<IImsDocumentService>();
            _documentActionCommentService.Setup(x => x.GetComments(It.IsAny<int>())).Returns(DocumentActionCommentModels.GetValidComments(_commentsCount));
            var returnDocument = DocumentModels.GetValidImsmDocument();
            returnDocument.ActionType = ImsDocumentActionType.CommentPeriod;
            returnDocument.EndOfCommentOrSilence = DateTime.UtcNow.AddDays(5);
            _imsDocumentService.Setup(x => x.Get(It.IsAny<int>(), false)).Returns(returnDocument);
        }

        /// <summary>
        /// Ensures that when given null, it throws an <see cref="ArgumentNullException"/>
        /// </summary>
        [TestMethod]
        public void InitializeBuilder_GivenNullDocumentActionCommentService_ThrowsArgumentNullException()
        {
            try
            {
                _builderToTest = new DocumentActionCommentViewModelBuilder(null, _imsDocumentService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentActionCommentService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when given null, it throws an <see cref="ArgumentNullException"/>
        /// </summary>
        [TestMethod]
        public void InitializeBuilder_GivenImsDocumentService_ThrowsArgumentNullException()
        {
            try
            {
                _builderToTest = new DocumentActionCommentViewModelBuilder(_documentActionCommentService.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocumentService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling build without calling GetComments, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutCallingGetComments_ThrowsArgumentNullException()
        {
            try
            {
                _builderToTest = new DocumentActionCommentViewModelBuilder(_documentActionCommentService.Object, _imsDocumentService.Object);
                _builderToTest
                    .Build();
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("_documentActionComments", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the <see cref="DocumentActionCommentViewModelBuilder"/> builds a valid <see cref="CommentViewModel"/> when given valid parameters.
        /// </summary>
        [TestMethod]
        public void Build_GivenValidParameters_ReturnsBuiltViewModel()
        {
            var document = DocumentModels.GetValidImsmDocument();

            _builderToTest = new DocumentActionCommentViewModelBuilder(_documentActionCommentService.Object, _imsDocumentService.Object);
            var viewModel = _builderToTest
                .SetDocument(document)
                .Build();

            Assert.AreEqual(document.Id, viewModel.DocumentId);
            Assert.AreEqual(_commentsCount, viewModel.DocumentComments.Count);
            Assert.AreEqual(null, viewModel.Comment);
        }
    }
}
