using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mock <see cref="DataLinkImplementationDetail"/> models for use in tests.
    /// </summary>
    public static class DataLinkImplementationDetailModels
    {
        /// <summary>
        /// Gets a <see cref="DataLinkImplementationDetail"/> which is considered to be valid in tests.
        /// </summary>
        /// <param name="platform">The <see cref="Platform"/> tied to the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <param name="dataLink">The <see cref="DataLink"/> property of the model.</param>
        /// <param name="priority">The <see cref="DataLinkImplementationPriority"/> of the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <param name="validId">The Id of the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <returns>A mock <see cref="DataLinkImplementationDetail"/> which is considered to be valid in tests.</returns>
        public static DataLinkImplementationDetail GetValidDataLinkImplementationDetail(
            Platform platform,
            DataLink dataLink,
            DataLinkImplementationPriority priority,
            int validId = 1)
        {
            return GetValidDataLinkImplementationDetailMock(platform, dataLink, priority, validId).Object;
        }

        /// <summary>
        /// Gets a <see cref="DataLinkImplementationDetail"/> which is considered to be valid in tests.
        /// </summary>
        /// <param name="dataLink">The <see cref="DataLink"/> property of the model.</param>
        /// <param name="priority">The <see cref="DataLinkImplementationPriority"/> of the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <param name="validId">The Id of the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <returns>A mock <see cref="DataLinkImplementationDetail"/> which is considered to be valid in tests.</returns>
        public static DataLinkImplementationDetail GetValidDataLinkImplementationDetail(
            DataLink dataLink,
            DataLinkImplementationPriority priority,
            int validId = 1)
        {
            return GetValidDataLinkImplementationDetailMock(dataLink, priority, validId).Object;
        }

        /// <summary>
        /// Gets a <see cref="DataLinkImplementationDetail"/> mock which is considered to be valid in tests.
        /// </summary>
        /// <param name="platform">The <see cref="Platform"/> tied to the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <param name="dataLink">The <see cref="DataLink"/> property of the model.</param>
        /// <param name="priority">The <see cref="DataLinkImplementationPriority"/> of the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <param name="validId">The Id of the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <returns>Mock <see cref="DataLinkImplementationDetail"/> that is considered valid in tests.</returns>
        public static Mock<DataLinkImplementationDetail> GetValidDataLinkImplementationDetailMock(
            Platform platform,
            DataLink dataLink,
            DataLinkImplementationPriority priority,
            int validId = 1)
        {
            var mockDataLinkImplementationDetail = new Mock<DataLinkImplementationDetail>(platform, dataLink, priority, validId);
            mockDataLinkImplementationDetail.SetupAllProperties();
            return mockDataLinkImplementationDetail;
        }

        /// <summary>
        /// Gets a <see cref="DataLinkImplementationDetail"/> mock which is considered to be valid in tests.
        /// </summary>
        /// <param name="dataLink">The <see cref="DataLink"/> property of the model.</param>
        /// <param name="priority">The <see cref="DataLinkImplementationPriority"/> of the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <param name="validId">The Id of the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <returns>Mock <see cref="DataLinkImplementationDetail"/> that is considered valid in tests.</returns>
        public static Mock<DataLinkImplementationDetail> GetValidDataLinkImplementationDetailMock(
            DataLink dataLink,
            DataLinkImplementationPriority priority,
            int validId = 1)
        {
            var mockDataLinkImplementationDetail = new Mock<DataLinkImplementationDetail>(dataLink, priority, validId);
            mockDataLinkImplementationDetail.SetupAllProperties();
            return mockDataLinkImplementationDetail;
        }
    }
}
