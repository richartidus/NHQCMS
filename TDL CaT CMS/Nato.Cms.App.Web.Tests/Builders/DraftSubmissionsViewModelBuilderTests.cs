using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Repositories;
using System;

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
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is passed into the <see cref="DraftSubmissionsViewModelBuilder.WithUser(Cms.Models.Domain.User)"/> method.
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
        /// Ensures that a <see cref="BuilderException"/> is thrown if the <see cref="DraftSubmissionsViewModelBuilder.Build"/> is called without the <see cref="DraftSubmissionsViewModelBuilder.WithUser(Cms.Models.Domain.User)"/> being called.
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
    }
}
