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
        public void CreateNewModel_WithValidPlatform_SetDataLink()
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
        public void CreateNewModel_WithValidPlatform_SetPriority()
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
    }
}
