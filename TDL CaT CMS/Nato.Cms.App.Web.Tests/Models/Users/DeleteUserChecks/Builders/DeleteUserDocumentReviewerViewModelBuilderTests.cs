using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentReviewerViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentReviewerViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentReviewerViewModelBuilder.Build"/> without setting the <see cref="DeleteUserDocumentReviewerRequest"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDomainModel_ThrowsBuilderException()
        {
            try
            {
                var builder = new DeleteUserDocumentReviewerViewModelBuilder();
                var viewModel = builder
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_domainModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentReviewerViewModelBuilder.SetDomainModel(DeleteUserDocumentReviewerRequest)"/>
        /// </summary>
        [TestMethod]
        public void Build_GivenValidDomainModel_BuildsValidDomainModel()
        {
            var domainModel = DeleteUserModels.GetDocumentReviewerRequest();
            var builder = new DeleteUserDocumentReviewerViewModelBuilder();
            var viewModel = builder
                .SetDomainModel(domainModel)
                .Build();

            Assert.AreEqual(domainModel.ReviewLines.Count(), viewModel.ReviewLines.Count());
            Assert.AreEqual(domainModel.UserId, viewModel.UserId);
            Assert.AreEqual(domainModel.CanBeDeleted, viewModel.CanBeDeleted);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentReviewerViewModelBuilder.Build"/> after calling <see cref="DeleteUserDocumentReviewerViewModelBuilder.SetDomainModel(DeleteUserDocumentReviewerRequest)"/>, it builds the <see cref="DeleteUserDocumentReviewerViewModel"/> using the <see cref="DeleteUserDocumentReviewerRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenInvalidDomainModel_BuildsInvalidViewModel()
        {
            var domainModel = DeleteUserModels.GetDocumentReviewerRequest(false);
            var builder = new DeleteUserDocumentReviewerViewModelBuilder();
            var viewModel = builder
                .SetDomainModel(domainModel)
                .Build();

            Assert.AreEqual(domainModel.ReviewLines.Count(), viewModel.ReviewLines.Count());
            Assert.AreEqual(domainModel.UserId, viewModel.UserId);
            Assert.AreEqual(domainModel.CanBeDeleted, viewModel.CanBeDeleted);
        }
    }
}
