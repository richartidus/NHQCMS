using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="DataLink"/>.
    /// </summary>
    [TestClass]
    public class DataLinkTests
    {
        /// <summary>
        /// Ensures that new <see cref="DataLink"/> get properly set when given valid parameters.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidName_SetName()
        {
            string dataLinkName = "DataLinkName";
            var dataLinkCategory = new Mock<DataLinkCategory>();

            DataLink dataLink = new DataLink(
                dataLinkName,
                dataLinkCategory.Object);

            Assert.AreEqual(dataLinkName, dataLink.Name);
        }

        /// <summary>
        /// Ensures that new <see cref="DataLink"/> get properly set when given valid parameters.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidDataLinkCategory_SetDataLinkCategory()
        {
            string dataLinkName = "DataLinkName";
            var dataLinkCategory = new Mock<DataLinkCategory>();

            DataLink dataLink = new DataLink(
                dataLinkName,
                dataLinkCategory.Object);

            Assert.AreEqual(dataLinkCategory.Object, dataLink.Category);
        }
    }
}
