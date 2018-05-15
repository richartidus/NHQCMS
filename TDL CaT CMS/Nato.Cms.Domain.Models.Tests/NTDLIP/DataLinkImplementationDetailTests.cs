using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="DataLinkImplementationDetail"/>
    /// </summary>
    [TestClass]
    public class DataLinkImplementationDetailTests
    {
        /// <summary>
        /// Ensures that new <see cref="DataLinkImplementationDetail"/> get properly set when given valid parameters.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidPlatform_SetPlatform()
        {
            var platform = new Mock<Platform>();
            var dataLink = new Mock<DataLink>();
            var priority = new Mock<DataLinkImplementationPriority>();

            DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                platform.Object,
                dataLink.Object,
                priority.Object);

            Assert.AreEqual(platform.Object, implementation.Platform);
        }

        /// <summary>
        /// Ensures that new <see cref="DataLinkImplementationDetail"/> get properly set when given valid parameters.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidDataLink_SetDataLink()
        {
            var platform = new Mock<Platform>();
            var dataLink = new Mock<DataLink>();
            var priority = new Mock<DataLinkImplementationPriority>();

            DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                platform.Object,
                dataLink.Object,
                priority.Object);

            Assert.AreEqual(dataLink.Object, implementation.DataLink);
        }

        /// <summary>
        /// Ensures that new <see cref="DataLinkImplementationDetail"/> get properly set when given valid parameters.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidPriority_SetPriority()
        {
            var platform = new Mock<Platform>();
            var dataLink = new Mock<DataLink>();
            var priority = new Mock<DataLinkImplementationPriority>();

            DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                platform.Object,
                dataLink.Object,
                priority.Object);

            Assert.AreEqual(priority.Object, implementation.DataLinkImplementationPriority);
        }

        /// <summary>
        /// Ensures that new <see cref="DataLinkImplementationDetail"/> get properly set when given valid parameters.
        /// </summary>
        [TestMethod]
        public void CreateNewModel2_WithValidDataLink_SetDataLink()
        {
            var dataLink = new Mock<DataLink>();
            var priority = new Mock<DataLinkImplementationPriority>();

            DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                dataLink.Object,
                priority.Object);

            Assert.AreEqual(dataLink.Object, implementation.DataLink);
        }

        /// <summary>
        /// Ensures that new <see cref="DataLinkImplementationDetail"/> get properly set when given valid parameters.
        /// </summary>
        [TestMethod]
        public void CreateNewModel2_WithValidPriority_SetPriority()
        {
            var dataLink = new Mock<DataLink>();
            var priority = new Mock<DataLinkImplementationPriority>();

            DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                dataLink.Object,
                priority.Object);

            Assert.AreEqual(priority.Object, implementation.DataLinkImplementationPriority);
        }

        /// <summary>
        /// Ensures that <see cref="NullReferenceException"/> is thrown when given a null <see cref="Platform"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithNullPlatform_ThrowsNullReferenceException()
        {
            var dataLink = new Mock<DataLink>();
            var priority = new Mock<DataLinkImplementationPriority>();
            try
            {
                DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                    null,
                    dataLink.Object,
                    priority.Object);
                Assert.Fail(nameof(NullReferenceException), "was not thrown.");
            }
            catch (NullReferenceException ex)
            {
                Assert.AreEqual("Object reference not set to an instance of an object.", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NullReferenceException"/> is thrown when given a null <see cref="DataLink"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithNullDataLink_ThrowsNullReferenceException()
        {
            var platform = new Mock<Platform>();
            var priority = new Mock<DataLinkImplementationPriority>();
            try
            {
                DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                    platform.Object,
                    null,
                    priority.Object);
                Assert.Fail(nameof(NullReferenceException), "was not thrown.");
            }
            catch (NullReferenceException ex)
            {
                Assert.AreEqual("Object reference not set to an instance of an object.", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NullReferenceException"/> is thrown when given a null <see cref="DataLinkImplementationPriority"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithNullPriority_ThrowsNullReferenceException()
        {
            var platform = new Mock<Platform>();
            var dataLink = new Mock<DataLink>();
            try
            {
                DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                    platform.Object,
                    dataLink.Object,
                    null);
                Assert.Fail(nameof(NullReferenceException), "was not thrown.");
            }
            catch (NullReferenceException ex)
            {
                Assert.AreEqual("Object reference not set to an instance of an object.", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NullReferenceException"/> is thrown when given a null <see cref="DataLink"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel2_WithNullDataLink_ThrowsNullReferenceException()
        {
            var priority = new Mock<DataLinkImplementationPriority>();
            try
            {
                DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                    null,
                    priority.Object);
                Assert.Fail(nameof(NullReferenceException), "was not thrown.");
            }
            catch (NullReferenceException ex)
            {
                Assert.AreEqual("Object reference not set to an instance of an object.", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NullReferenceException"/> is thrown when given a null <see cref="DataLinkImplementationPriority"/>.
        /// </summary>
        [TestMethod]
        public void CreateNewModel2_WithNullPriority_ThrowsNullReferenceException()
        {
            var dataLink = new Mock<DataLink>();
            try
            {
                DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                    dataLink.Object,
                    null);
                Assert.Fail(nameof(NullReferenceException), "was not thrown.");
            }
            catch (NullReferenceException ex)
            {
                Assert.AreEqual("Object reference not set to an instance of an object.", ex.Message);
            }
        }
    }
}
