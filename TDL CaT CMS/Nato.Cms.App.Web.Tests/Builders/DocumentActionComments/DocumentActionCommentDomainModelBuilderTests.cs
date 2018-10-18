using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Builders.DocumentActionComments;
using Nato.Cms.App.Web.Models.DocumentActionComments;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.App.Web.Tests.MockModels;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Tests.Builders.DocumentActionComments
{
    /// <summary>
    /// Tests for <see cref="DocumentActionCommentDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DocumentActionCommentDomainModelBuilderTests
    {
        /// <summary>
        /// The <see cref="DocumentActionCommentDomainModelBuilder"/> to test.
        /// </summary>
        private DocumentActionCommentDomainModelBuilder _builderToTest;

        /// <summary>
        /// Mock <see cref="IImsDocumentService"/> for use in tests.
        /// </summary>
        private Mock<IImsDocumentService> _imsDocumentService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _imsDocumentService = new Mock<IImsDocumentService>();
            _imsDocumentService.Setup(x => x.Get(It.IsAny<int>(), false)).Returns(DocumentModels.GetValidImsmDocument());
        }

        /// <summary>
        /// Ensures that when given null, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InitializeBuilder_GivenNullService_ThrowsArgumentNullException()
        {
            try
            {
                _builderToTest = new DocumentActionCommentDomainModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocumentService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when given null, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingViewModel_ThrowsArgumentNullException()
        {
            try
            {
                _builderToTest = new DocumentActionCommentDomainModelBuilder(_imsDocumentService.Object);
                _builderToTest
                    .SetAuthor(UserModels.GetValidUser())
                    .Build();
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("_viewModel or _breakSilenceViewModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you set both view models in the builder is throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingBothViewModels_ThrowsBuilderException()
        {
            try
            {
                _builderToTest = new DocumentActionCommentDomainModelBuilder(_imsDocumentService.Object);
                _builderToTest
                    .SetAuthor(UserModels.GetValidUserWithAccount())
                    .SetViewModel(BuildCommentViewModel())
                    .SetViewModel(BuildBreakSilenceViewModel())
                    .Build();
                Assert.Fail($"{nameof(BuilderException)}, not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_viewModel and _breakSilenceViewModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when given null, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingAuthor_ThrowsArgumentNullException()
        {
            try
            {
                _builderToTest = new DocumentActionCommentDomainModelBuilder(_imsDocumentService.Object);
                _builderToTest
                    .SetViewModel(BuildCommentViewModel())
                    .Build();
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("_author", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when given valid parameters and setting the <see cref="CommentViewModel"/>, it returns a built <see cref="DocumentActionComment"/>.
        /// </summary>
        [TestMethod]
        public void BuildWithCommentViewModel_GivenValidParameters_BuildsDomainModel()
        {
            _builderToTest = new DocumentActionCommentDomainModelBuilder(_imsDocumentService.Object);
            var viewModel = BuildCommentViewModel();
            var author = UserModels.GetValidUser();

            var domainModel = _builderToTest
                .SetAuthor(author)
                .SetViewModel(viewModel)
                .Build();

            Assert.AreEqual(viewModel.Comment, domainModel.Comment);
            Assert.AreEqual(author, domainModel.Author);
        }

        /// <summary>
        /// Ensures that when given valid parameters and setting the <see cref="BreakSilenceViewModel"/>, it returns a valid <see cref="DocumentActionComment"/>.
        /// </summary>
        [TestMethod]
        public void BuildWithBreakSilenceViewModel_GivenValidParameters_BuildsDomainModel()
        {
            _builderToTest = new DocumentActionCommentDomainModelBuilder(_imsDocumentService.Object);
            var viewModel = BuildBreakSilenceViewModel();
            var author = UserModels.GetValidUser();

            var domainModel = _builderToTest
                .SetAuthor(author)
                .SetViewModel(viewModel)
                .Build();

            Assert.AreEqual(viewModel.Comment, domainModel.Comment);
            Assert.AreEqual(author, domainModel.Author);
        }

        /// <summary>
        /// Builds a <see cref="BreakSilenceViewModel"/> for use in tests.
        /// </summary>
        /// <returns>A <see cref="BreakSilenceViewModel"/>.</returns>
        private BreakSilenceViewModel BuildBreakSilenceViewModel()
        {
            return new BreakSilenceViewModel()
            {
                Comment = "Silence broken by John Smith",
                DocumentId = 848
            };
        }

        /// <summary>
        /// Builds a <see cref="CommentViewModel"/> for use in tests.
        /// </summary>
        /// <returns>A <see cref="CommentViewModel"/>.</returns>
        private CommentViewModel BuildCommentViewModel()
        {
            return new CommentViewModel()
            {
                Comment = null,
                DocumentComments = DocumentActionCommentViewModelModels.GetDocumentActionCommentViewModels(5),
                DocumentId = 848
            };
        }
    }
}
