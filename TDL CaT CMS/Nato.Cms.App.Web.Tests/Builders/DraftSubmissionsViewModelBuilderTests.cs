using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Models.DraftSubmissions;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Builders
{
    /// <summary>
    /// Tests for the <see cref="DraftSubmissionsViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class DraftSubmissionsViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is passed into the constructor of the builder.
        /// </summary>
        [TestMethod]
        public void DraftSubmissionsViewModelBuilder_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DraftSubmissionsViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is passed into the <see cref="DraftSubmissionsViewModelBuilder.WithUser(Nato.Cms.Domain.Models.User)"/> method.
        /// </summary>
        [TestMethod]
        public void WithUser_GivenNullUser_ThrowsArgumentNullException()
        {
            try
            {
                var unitOfWork = new Mock<UnitOfWork>();
                var builder = new DraftSubmissionsViewModelBuilder(unitOfWork.Object);
                builder.WithUser(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="BuilderException"/> is thrown if the <see cref="DraftSubmissionsViewModelBuilder.Build"/> is called without the <see cref="DraftSubmissionsViewModelBuilder.WithUser(Nato.Cms.Domain.Models.User)"/> being called.
        /// </summary>
        [TestMethod]
        public void Build_WithoutGivingUser_ThrowsBuilderException()
        {
            try
            {
                var unitOfWork = new Mock<UnitOfWork>();
                var submissionsViewModel = new DraftSubmissionsViewModelBuilder(unitOfWork.Object)
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(
                    $"The user was null. A user must be provided, using the {nameof(DraftSubmissionsViewModelBuilder.WithUser)} method."));
            }
        }

        /// <summary>
        /// Ensures that the draft submissions for the user are returned for the <see cref="DraftSubmissionsViewModel.YourDraftImsSubmissions"/> property.
        /// </summary>
        [TestMethod]
        public void Build_GivenUser_ShowsDraftSubmissions()
        {
            var user = UserModels.GetValidUser();
            var submissions = new List<ImsDocument>
            {
                DocumentModels.GetValidAc322DocumentModel(1),
                DocumentModels.GetValidAc322DocumentModel(2),
                DocumentModels.GetValidAc322DocumentModel(3),
                DocumentModels.GetValidAc322DocumentModel(4)
            };

            var unitOfWork = GetMockUnitOfWorkWithSamples(submissions);

            var viewModel = new DraftSubmissionsViewModelBuilder(unitOfWork.Object)
                .WithUser(user)
                .Build();

            CollectionAssert.AreEqual(viewModel.YourDraftImsSubmissions.ToList(), submissions.ToList());
        }

        /// <summary>
        /// Ensures that draft submissions for other users are not returned for the <see cref="DraftSubmissionsViewModel.YourDraftImsSubmissions"/> property.
        /// </summary>
        [TestMethod]
        public void Build_GivenUser_DoesNotShowDraftSubmissionsThatAreNotUser()
        {
            var user = UserModels.GetValidUser(627);

            var submissions = new List<ImsDocument>
            {
                DocumentModels.GetValidAc322DocumentModel(1),
                DocumentModels.GetValidAc322DocumentModel(2),
                DocumentModels.GetValidAc322DocumentModel(3),
                DocumentModels.GetValidAc322DocumentModel(4)
            };

            var unitOfWork = GetMockUnitOfWorkWithSamples(submissions);

            var viewModel = new DraftSubmissionsViewModelBuilder(unitOfWork.Object)
                .WithUser(user)
                .Build();

            Assert.IsFalse(viewModel.YourDraftImsSubmissions.Any());
        }

        /// <summary>
        /// Ensures that draft submissions that are not in the <see cref="RevisionStatus.Draft"/> state are not returned for
        /// the <see cref="DraftSubmissionsViewModel.YourDraftImsSubmissions"/> property.
        /// </summary>
        [TestMethod]
        public void Build_GivenUser_DoesNotShowDraftSubmissionsThatAreNotInDraft()
        {
            var user = UserModels.GetValidUser();
            var submissions = new List<ImsDocument>
            {
                DocumentModels.GetValidAc322DocumentModel(1),
                DocumentModels.GetValidAc322DocumentModel(2),
                DocumentModels.GetValidAc322DocumentModel(3),
                DocumentModels.GetValidAc322DocumentModel(4)
            };

            submissions.ForEach(submission => submission.GetUnpublishedRevision().SetToApproved(DateTime.UtcNow));

            var unitOfWork = GetMockUnitOfWorkWithSamples(submissions);

            var viewModel = new DraftSubmissionsViewModelBuilder(unitOfWork.Object)
                .WithUser(user)
                .Build();

            Assert.IsFalse(viewModel.YourDraftImsSubmissions.Any());
        }

        /// <summary>
        /// Ensures that submission are returned for the <see cref="DraftSubmissionsViewModel.YourDraftImsSubmissions"/> property if the
        /// revision status is set to <see cref="RevisionStatus.UnderReview"/> status.
        /// </summary>
        [TestMethod]
        public void Build_GivenUser_ShowsSubmissionsInUnderReview()
        {
            var user = UserModels.GetValidUser();
            var submissions = new List<ImsDocument>
            {
                DocumentModels.GetValidAc322DocumentModel(1),
                DocumentModels.GetValidAc322DocumentModel(2),
                DocumentModels.GetValidAc322DocumentModel(3),
                DocumentModels.GetValidAc322DocumentModel(4)
            };

            submissions.ForEach(submission => submission.GetUnpublishedRevision().SetToUnderReview());

            var unitOfWork = GetMockUnitOfWorkWithSamples(submissions);

            var viewModel = new DraftSubmissionsViewModelBuilder(unitOfWork.Object)
                .WithUser(user)
                .Build();

            CollectionAssert.AreEqual(viewModel.YourDraftImsSubmissions.ToList(), submissions.ToList());
        }

        /// <summary>
        /// Ensures that the draft submissions are returned for the <see cref="DraftSubmissionsViewModel.OtherDraftImsSubmissions"/> property.
        /// </summary>
        [TestMethod]
        public void Build_GivenUser_ShowsDraftOtherSubmissions()
        {
            var user = UserModels.GetValidUser(610);
            var submissions = new List<ImsDocument>
            {
                DocumentModels.GetValidAc322DocumentModel(1),
                DocumentModels.GetValidAc322DocumentModel(2),
                DocumentModels.GetValidAc322DocumentModel(3),
                DocumentModels.GetValidAc322DocumentModel(4)
            };

            var unitOfWork = GetMockUnitOfWorkWithSamples(submissions);

            var viewModel = new DraftSubmissionsViewModelBuilder(unitOfWork.Object)
                .WithUser(user)
                .Build();

            CollectionAssert.AreEqual(viewModel.OtherDraftImsSubmissions.ToList(), submissions.ToList());
        }

        /// <summary>
        /// Ensures that draft submissions for the current user are not returned for the <see cref="DraftSubmissionsViewModel.OtherDraftImsSubmissions"/> property.
        /// </summary>
        [TestMethod]
        public void Build_GivenUser_DoesNotShowDraftSubmissionsThatAreUser()
        {
            var user = UserModels.GetValidUser();

            var submissions = new List<ImsDocument>
            {
                DocumentModels.GetValidAc322DocumentModel(1),
                DocumentModels.GetValidAc322DocumentModel(2),
                DocumentModels.GetValidAc322DocumentModel(3),
                DocumentModels.GetValidAc322DocumentModel(4)
            };

            var unitOfWork = GetMockUnitOfWorkWithSamples(submissions);

            var viewModel = new DraftSubmissionsViewModelBuilder(unitOfWork.Object)
                .WithUser(user)
                .Build();

            Assert.IsFalse(viewModel.OtherDraftImsSubmissions.Any());
        }

        /// <summary>
        /// Ensures that draft submissions that are not in the <see cref="RevisionStatus.Draft"/> state are not returned for
        /// the <see cref="DraftSubmissionsViewModel.OtherDraftImsSubmissions"/> property.
        /// </summary>
        [TestMethod]
        public void Build_GivenUser_DoesNotShowOtherDraftSubmissionsThatAreNotInDraft()
        {
            var user = UserModels.GetValidUser(610);
            var submissions = new List<ImsDocument>
            {
                DocumentModels.GetValidAc322DocumentModel(1),
                DocumentModels.GetValidAc322DocumentModel(2),
                DocumentModels.GetValidAc322DocumentModel(3),
                DocumentModels.GetValidAc322DocumentModel(4)
            };

            submissions.ForEach(submission => submission.GetUnpublishedRevision().SetToApproved(DateTime.UtcNow));

            var unitOfWork = GetMockUnitOfWorkWithSamples(submissions);

            var viewModel = new DraftSubmissionsViewModelBuilder(unitOfWork.Object)
                .WithUser(user)
                .Build();

            Assert.IsFalse(viewModel.YourDraftImsSubmissions.Any());
        }

        /// <summary>
        /// Ensures that submission are returned for the <see cref="DraftSubmissionsViewModel.OtherDraftImsSubmissions"/> property if the
        /// revision status is set to <see cref="RevisionStatus.UnderReview"/> status.
        /// </summary>
        [TestMethod]
        public void Build_GivenUser_ShowsOtherSubmissionsInUnderReview()
        {
            var user = UserModels.GetValidUser(610);
            var submissions = new List<ImsDocument>
            {
                DocumentModels.GetValidAc322DocumentModel(1),
                DocumentModels.GetValidAc322DocumentModel(2),
                DocumentModels.GetValidAc322DocumentModel(3),
                DocumentModels.GetValidAc322DocumentModel(4)
            };

            submissions.ForEach(submission => submission.GetUnpublishedRevision().SetToUnderReview());

            var unitOfWork = GetMockUnitOfWorkWithSamples(submissions);

            var viewModel = new DraftSubmissionsViewModelBuilder(unitOfWork.Object)
                .WithUser(user)
                .Build();

            CollectionAssert.AreEqual(viewModel.OtherDraftImsSubmissions.ToList(), submissions.ToList());
        }

        /// <summary>
        /// Creates and returns a new <see cref="UnitOfWork"/> object, with the provided samples.
        /// </summary>
        /// <param name="samples">Samples to populate the mock <see cref="UnitOfWork"/> object.</param>
        /// <returns>Mock <see cref="UnitOfWork"/> object, populated with the provided samples.</returns>
        private Mock<UnitOfWork> GetMockUnitOfWorkWithSamples(IEnumerable<ImsDocument> samples)
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();

            var docRepo = RepositoryMockingHelpers.GetEmptyMockedRepository<GenericRepository<Document>, Document>();
            mockUnitOfWork.RegisterMockRepository(docRepo.Object);

            var imsRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<ImsDocument>, ImsDocument>(samples);
            mockUnitOfWork.RegisterMockRepository(imsRepo.Object);

            return mockUnitOfWork;
        }
    }
}
