using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain.NTDLIP
{
    /// <summary>
    /// Contains details of a platform within the NTDLIP
    /// </summary>
    public class Platform:DataStoreEntityBase<Platform,int>
    {
        /// <summary>
        /// Name of the platform
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Retirement date of the platform
        /// </summary>
        public DateTime? RetirementDate { get; set; }

        /// <summary>
        /// Review Date of the platform
        /// </summary>
        public DateTime ReviewDate { get; set; }
        
        /// <summary>
        /// Source release date of the platform
        /// </summary>
        public DateTime SourceReleaseDate { get; set; }

        /// <summary>
        /// Service of the platform
        /// </summary>
        public virtual Service Service { get; set; }

        /// <summary>
        /// Entity that owns the platform
        /// </summary>
        public virtual DocumentOwner Owner { get; set; }

        /// <summary>
        /// User to last modify the platform
        /// </summary>
        public virtual User LastModifiedBy { get; private set; }

        /// <summary>
        /// Role of the platform
        /// </summary>
        public virtual PlatformRole Role { get; set; }

        /// <summary>
        /// Data links implemented on this platform
        /// </summary>
        public virtual ICollection<DataLinkImplementationDetail> DataLinks { get; private set; }

        /// <summary>
        /// Version of the property
        /// </summary>
        public string Version { get; set; }
        
        /// <summary>
        /// Comments about the platform
        /// </summary>
        public string Comment { get;  set; }
        
        /// <summary>
        /// Start date of the platform 
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// End date for the platform
        /// </summary>
        public DateTime? EndDate { get; set; }

       
        /// <summary>
        /// Constructor
        /// </summary>
        protected Platform() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the platform</param>
        /// <param name="owner">Owner of the platform</param>
        /// <param name="service">Service</param>
        /// <param name="id">Id of the platform</param>
        public Platform(string name, DocumentOwner owner, Service service, int id = default(int))
            : base(id)
        {
            Name = name;
            Service = service;
            Owner = owner;
            DataLinks = new List<DataLinkImplementationDetail>();
        }

        [ForeignKey("Service")]
        public int ServiceId { get; private set; }

        [ForeignKey("Owner")]
        public int OwnerId { get; private set; }

        [ForeignKey("LastModifiedBy")]
        public int LastModifiedById { get; private set; }

        [ForeignKey("Role")]
        public int? PlatformRoleId { get; private set; }



    }
}
