using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain.NTDLIP
{
    public class PlatformDataLinkPriority:DataStoreEntityBase<PlatformDataLinkPriority,int>
    {
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public DataLinkImplementationStatus Status { get; private set; }

        [ForeignKey("Platform")]
        public int PlatformId { get; private set; }

        [ForeignKey("DataLink")]
        public int DataLinkId { get; private set; }

        [ForeignKey("DataLinkImplementationPriority")]
        public int PriorityId { get; private set; }

        protected PlatformDataLinkPriority() { }

        public PlatformDataLinkPriority(DateTime start, DateTime end, DataLinkImplementationStatus status, int platformId, int dataLinkId,
            int priorityId, int id = default(int)) : base(id)
        {
            StartDate = start;
            EndDate = end;
            Status = status;
            PlatformId = platformId;
            DataLinkId = dataLinkId;
            PriorityId = priorityId;
        }

        public virtual Platform Platform { get; set; }

        public virtual DataLink DataLink { get; set; }

        public virtual DataLinkImplementationPriority DataLinkImplementationPriority { get; set; }
    }
}
