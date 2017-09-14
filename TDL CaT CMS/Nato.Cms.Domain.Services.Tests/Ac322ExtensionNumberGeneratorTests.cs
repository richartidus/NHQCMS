using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Tests for the Ac322ExtensionNumberGenerator class
    /// </summary>
    [TestClass]
    public class Ac322ExtensionNumberGeneratorTests
    {
        /// <summary>
        /// Tests that attempting to retireve the number for a document when the base document property has not been
        /// provided a value throws a null reference exception
        /// </summary>
        [TestMethod]
        public void TestGetNumberNull()
        {
            var generator = new Ac322ExtensionNumberGenerator(new Mock<UnitOfWork>().Object);
            try
            {
                generator.GetNumber();
                Assert.Fail("Null Reference Exception was not thrown.");
            }
            catch (NullReferenceException ex)
            {
                Assert.AreEqual("BaseDocument cannot be null.", ex.Message);
            }
        }

        /// <summary>
        /// Tests that providing a null object within the constructor throws an argument null exception.
        /// </summary>
        [TestMethod]
        public void TestNullUnitOfWork()
        {
            try
            {
                var generator = new Ac322ExtensionNumberGenerator(default(UnitOfWork));
                Assert.Fail("Null Reference Exception was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Tests that providing a abbreviation that is not an exception type (MOD,
        /// </summary>
        [TestMethod]
        public void TestAbbreviationWrongType()
        {
            var generator = new Ac322ExtensionNumberGenerator(new Mock<UnitOfWork>().Object);
            var document = new Mock<Ac322Document>();
            generator.BaseDocument = document.Object;
            generator.DocumentType = Ac322DocumentSubType.Document;
            try
            {
                generator.GetNumber();
                Assert.Fail("NotSupportException not thrown.");
            }
            catch (NotSupportedException ex)
            {
                Assert.AreEqual("This AC322 Extended Document subtype is not supported.", ex.Message);
            }
        }
    }
}
