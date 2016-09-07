using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="ImsHeaderLogoService"/> class.
    /// </summary>
    [TestClass]
    public class ImsHeaderLogoSeviceTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown when null is provided for the
        /// unit of work.
        /// </summary>
        [TestMethod]
        public void ImsHeaderLogoService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var service = new ImsHeaderLogoService(null, MockObject.Get<IImsHeaderLogoFileService>());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure that a <see cref="ArgumentNullException"/> is thrown when null is provided for the
        /// file service.
        /// </summary>
        public void ImsHeaderLogoService_GivenNullFileService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new ImsHeaderLogoService(MockObject.Get<UnitOfWork>(), null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("fileService", exception.ParamName);
            }
        }
    }
}
