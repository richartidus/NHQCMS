using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models
{
    /// <summary>
    /// Unit tests for <see cref="AccessRequestViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class AccessRequestViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that the constructor throws if a null <see cref="UnitOfWork"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new AccessRequestViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> throws if
        /// <see cref="AccessRequestViewModelBuilder.SetViewModel"/> has not been called.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNotCalled_Throws()
        {
            var builder = GetBuilderWithMockedUnitOfWork();

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(AccessRequestViewModelBuilder.SetViewModel)));
            }
        }

        /// <summary>
        /// Creates a new instance of <see cref="AccessRequestViewModelBuilder"/> using a
        /// mocked <see cref="UnitOfWork"/>.
        /// </summary>
        /// <returns>Created builder.</returns>
        private static AccessRequestViewModelBuilder GetBuilderWithMockedUnitOfWork()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockGroupSetup().Object);

            return new AccessRequestViewModelBuilder(mockUnitOfWork.Object);
        }
    }
}
