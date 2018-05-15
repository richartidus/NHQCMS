using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="Platform"/>.
    /// </summary>
    [TestClass]
    public class PlatformTests
    {
        /// <summary>
        /// Ensures that when creating a new <see cref="Platform"/>, the parameteres are set properly.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidName_SetName()
        {
            string platformName = "PlatformName";
            var documentOwner = new Mock<DocumentOwner>();
            var service = new Mock<Service>();

            Platform platform = new Platform(
                platformName,
                documentOwner.Object,
                service.Object);

            Assert.AreEqual(platformName, platform.Name);
        }

        /// <summary>
        /// Ensures that when creating a new <see cref="Platform"/>, the parameteres are set properly.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidDocumentOwner_SetDocumentOwner()
        {
            string platformName = "PlatformName";
            var documentOwner = new Mock<DocumentOwner>();
            var service = new Mock<Service>();

            Platform platform = new Platform(
                platformName,
                documentOwner.Object,
                service.Object);

            Assert.AreEqual(documentOwner.Object, platform.Owner);
        }

        /// <summary>
        /// Ensures that when creating a new <see cref="Platform"/>, the parameteres are set properly.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidService_SetService()
        {
            string platformName = "PlatformName";
            var documentOwner = new Mock<DocumentOwner>();
            var service = new Mock<Service>();

            Platform platform = new Platform(
                platformName,
                documentOwner.Object,
                service.Object);

            Assert.AreEqual(service.Object, platform.Service);
        }

        /// <summary>
        /// Ensures that when creating a new <see cref="Platform"/>, the parameteres are set properly.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidId_SetId()
        {
            string platformName = "PlatformName";
            var documentOwner = new Mock<DocumentOwner>();
            var service = new Mock<Service>();
            int id = 69;

            Platform platform = new Platform(
                platformName,
                documentOwner.Object,
                service.Object,
                id);

            Assert.AreEqual(id, platform.Id);
        }

        /// <summary>
        /// Ensures that when given a null parameter, it will throw a <see cref="NullReferenceException"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithNullName_ThrowsNullReferenceException()
        {
            var documentOwner = new Mock<DocumentOwner>();
            var service = new Mock<Service>();

            try
            {
                Platform platform = new Platform(
                null,
                documentOwner.Object,
                service.Object);
            }
            catch (NullReferenceException ex)
            {
                Assert.AreEqual("Object reference not set to an instance of an object.", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that when given a null parameter, it will throw a <see cref="NullReferenceException"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithNullDocumentOwner_ThrowsNullReferenceException()
        {
            var platformName = "PlatformName";
            var service = new Mock<Service>();

            try
            {
                Platform platform = new Platform(
                platformName,
                null,
                service.Object);
            }
            catch (NullReferenceException ex)
            {
                Assert.AreEqual("Object reference not set to an instance of an object.", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that when given a null parameter, it will throw a <see cref="NullReferenceException"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithNullService_ThrowsNullReferenceException()
        {
            var platformName = "PlatformName";
            var documentOwner = new Mock<DocumentOwner>();

            try
            {
                Platform platform = new Platform(
                platformName,
                documentOwner.Object,
                null);
            }
            catch (NullReferenceException ex)
            {
                Assert.AreEqual("Object reference not set to an instance of an object.", ex.Message);
            }
        }
    }
}
