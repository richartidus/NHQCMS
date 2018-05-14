using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Domain.Models.NTDLIP
{
    /// <summary>
    /// Contains details of a <see cref="Platform"/> implementation of a <see cref="DataLink"/>.
    /// </summary>
    public class DataLinkImplementationDetail : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkImplementationDetail"/> class.
        /// </summary>
        /// <param name="platform">The <see cref="Platform"/> implementing the <see cref="DataLink"/>.</param>
        /// <param name="dataLink">The <see cref="DataLink"/> being implemented.</param>
        /// <param name="priority">The <see cref="DataLinkImplementationPriority"/> of the implementation.</param>
        /// <param name="id">Id of the implementation detail.</param>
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
        /// Initializes a new instance of the <see cref="DataLinkImplementationDetail"/> class.
        /// </summary>
        /// <param name="dataLink">The <see cref="DataLink"/> being implemented.</param>
        /// <param name="priority">The <see cref="DataLinkImplementationPriority"/> of the implementation.</param>
        /// <param name="id">Id of the implementation detail.</param>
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
        /// Initializes a new instance of the <see cref="DataLinkImplementationDetail"/> class.
        /// </summary>
        protected DataLinkImplementationDetail()
        {
        }

        /// <summary>
        /// Gets or sets the starting date of the model.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the ending date of the model.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationStatus"/> of the implementation.
        /// </summary>
        public DataLinkImplementationStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Platform"/> implementing the <see cref="DataLink"/>.
        /// </summary>
        public virtual Platform Platform { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLink"/> being implemented.
        /// </summary>
        public virtual DataLink DataLink { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationPriority"/> of the implementation.
        /// </summary>
        public virtual DataLinkImplementationPriority DataLinkImplementationPriority { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Platform"/>.
        /// </summary>
        [ForeignKey("Platform")]
        public int PlatformId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="DataLink"/>.
        /// </summary>
        [ForeignKey("DataLink")]
        public int DataLinkId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="DataLinkImplementationPriority"/>.
        /// </summary>
        [ForeignKey("DataLinkImplementationPriority")]
        public int PriorityId { get; set; }
    }
}
