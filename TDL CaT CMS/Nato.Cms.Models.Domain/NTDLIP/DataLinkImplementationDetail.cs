using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain.NTDLIP
{
    /// <summary>
    /// Contains details of a platforms implementation of a DataLink
    /// </summary>
    public class DataLinkImplementationDetail : DataStoreEntityBase
    {
        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected DataLinkImplementationDetail()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="platform">Platform implementing the data link</param>
        /// <param name="dataLink">The data link being implemented</param>
        /// <param name="priority">Priority of the implementation</param>
        /// <param name="id">Id of the implementation detail</param>
        public DataLinkImplementationDetail(
            Platform platform, 
            DataLink dataLink, 
            DataLinkImplementationPriority priority, 
            int id = default(int))
            : base(id)
        {
            Platform = platform;
            PlatformId = platform.Id;
            DataLinkId = dataLink.Id;
            DataLink = dataLink;
            DataLinkImplementationPriority = priority;
            PriorityId = priority.Id;
        }

        /// <summary>
        /// Constructor for creating a new data link implementation detail, without specifying the platform
        /// </summary>
        /// <param name="dataLink">The data link being implemented</param>
        /// <param name="priority">Priority of the implementation</param>
        /// <param name="id">Id of the implementation detail</param>
        public DataLinkImplementationDetail(
            DataLink dataLink, 
            DataLinkImplementationPriority priority, 
            int id = default(int))
            : base(id)
        {
            PlatformId = 0;
            DataLinkId = dataLink.Id;
            DataLink = dataLink;
            DataLinkImplementationPriority = priority;
            PriorityId = priority.Id;
        }

        /// <summary>
        /// Date the platform implemented the data link
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Data the platform will end implementing the data link
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Status of the implementation
        /// </summary>
        public DataLinkImplementationStatus Status { get; set; }

        /// <summary>
        /// Platform implementing the data link
        /// </summary>
        public virtual Platform Platform { get; set; }

        /// <summary>
        /// The data link being implemented
        /// </summary>
        public virtual DataLink DataLink { get; set; }

        /// <summary>
        /// Priority of the implementation
        /// </summary>
        public virtual DataLinkImplementationPriority DataLinkImplementationPriority { get; set; }

        /// <summary>
        /// Id property for EF
        /// </summary>
        [ForeignKey("Platform")]
        public int PlatformId { get; set; }

        /// <summary>
        /// Id property for EF. Relates to the DataLink property
        /// </summary>
        [ForeignKey("DataLink")]
        public int DataLinkId { get; set; }

        /// <summary>
        /// Id property for EF. Relates to the Priority property
        /// </summary>
        [ForeignKey("DataLinkImplementationPriority")]
        public int PriorityId { get; set; }
    }
}
