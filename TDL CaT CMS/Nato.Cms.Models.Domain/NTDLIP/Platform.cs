using System;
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
        public virtual ParticipatingEntity Nation { get; set; }

        /// <summary>
        /// User to last modify the platform
        /// </summary>
        public virtual User LastModifiedBy { get; private set; }

        /// <summary>
        /// Role of the platform
        /// </summary>
        public virtual PlatformRole Role { get; set; }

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

        
        public Platform(string name, int serviceId, int nationId, DateTime? retirementDate, DateTime reviewDate, 
            int lastModifiedBy,DateTime sourceReleaseDate, int? roleId, int id = default(int)) : base(id)
        {
            Name = name;
            ServiceId = serviceId;
            NationId = nationId;
            RetirementDate = retirementDate;
            ReviewDate = reviewDate;
            LastModifiedById = lastModifiedBy;
            SourceReleaseDate = sourceReleaseDate;
            PlatformRoleId = roleId;
        }

        

        [ForeignKey("Service")]
        public int ServiceId { get; private set; }

        [ForeignKey("Nation")]
        public int NationId { get; private set; }

        [ForeignKey("LastModifiedBy")]
        public int LastModifiedById { get; private set; }

        [ForeignKey("Role")]
        public int? PlatformRoleId { get; private set; }



    }
}
