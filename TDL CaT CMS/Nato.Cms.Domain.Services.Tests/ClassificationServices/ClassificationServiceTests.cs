using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.ClassificationServices;

namespace Nato.Cms.Domain.Services.Tests.ClassificationServices
{
    /// <summary>
    /// Tests for the <see cref="ClassificationService"/> class.
    /// </summary>
    [TestClass]
    public class ClassificationServiceTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown when null is provided as a
        /// <see cref="UnitOfWork"/> argument to a <see cref="ClassificationService"/>.
        /// </summary>
        [TestMethod]
        public void ClassificationService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var classificationService = new ClassificationService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(exception.ParamName, "unitOfWork");
            }
        }
    }
}
