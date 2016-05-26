using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the <see cref="McmDocument"/> model.
    /// </summary>
    [TestClass]
    public class McmDocumentTests
    {
        /// <summary>
        /// Ensure that <see cref="McmDocument.TteNumber"/> stores valid values.
        /// </summary>
        [TestMethod]
        public void TteNumber_GivenValidNumber_StoresNumber()
        {
            const int validTteNumber = 123456;
            var mcmDocument = McmDocumentModels.GetValidMcmDocument();

            mcmDocument.TteNumber = validTteNumber;

            Assert.AreEqual(validTteNumber, mcmDocument.TteNumber);
        }

        /// <summary>
        /// Ensure that <see cref="McmDocument.TteNumber"/> stores null.
        /// </summary>
        [TestMethod]
        public void TteNumber_GivenNull_AllowsNull()
        {
            var mcmDocument = McmDocumentModels.GetValidMcmDocument();

            mcmDocument.TteNumber = null;

            Assert.IsNull(mcmDocument.TteNumber);
        }

        /// <summary>
        /// Ensure that <see cref="McmDocument.TteNumber"/> throws if the value
        /// is less than <see cref="McmDocument.TteNumberMinimum"/>.
        /// </summary>
        [TestMethod]
        public void TteNumber_GivenLessThanMinimum_Throws()
        {
            const int invalidTteNumber = McmDocument.TteNumberMinimum - 1;
            var mcmDocument = McmDocumentModels.GetValidMcmDocument();

            try
            {
                mcmDocument.TteNumber = invalidTteNumber;

                Assert.Fail($"{nameof(ArgumentOutOfRangeException)} not thrown.");
            }
            catch (ArgumentOutOfRangeException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensure that <see cref="McmDocument.TteNumber"/> throws if the value
        /// is greater than <see cref="McmDocument.TteNumberMaximum"/>.
        /// </summary>
        [TestMethod]
        public void TteNumber_GivenGreaterThanMaximum_Throws()
        {
            const int invalidTteNumber = McmDocument.TteNumberMaximum + 1;
            var mcmDocument = McmDocumentModels.GetValidMcmDocument();

            try
            {
                mcmDocument.TteNumber = invalidTteNumber;

                Assert.Fail($"{nameof(ArgumentOutOfRangeException)} not thrown.");
            }
            catch (ArgumentOutOfRangeException)
            {
                // Expected.
            }
        }
    }
}
