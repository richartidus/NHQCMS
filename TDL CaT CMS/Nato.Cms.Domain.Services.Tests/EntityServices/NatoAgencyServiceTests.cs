using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="NatoAgencyService"/>
    /// </summary>
    [TestClass]
    public class NatoAgencyServiceTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided
        /// as a parameter.
        /// </summary>
        public void NatoAgencyService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var natoAgencyService = new NatoAgencyService(null);
                Assert.Fail($"{nameof(natoAgencyService)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }
    }
}
