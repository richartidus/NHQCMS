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
        /// Retriement date of the platform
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
        /// Version details of the platform
        /// </summary>
        public virtual PlatformVersion Version { get; set; }

        /// <summary>
        /// User to last modify the platform
        /// </summary>
        public virtual User LastModifiedBy { get; private set; }

        /// <summary>
        /// Role of the platform
        /// </summary>
        public virtual PlatformRole Role { get; set; }

        
        /// <summary>
        /// Constructor
        /// </summary>
        protected Platform() { }

        /// <summary>
        /// Main constructor
        /// </summary>
        /// <param name="name"></param>
        /// <param name="serviceId"></param>
        /// <param name="nationId"></param>
        /// <param name="versionId"></param>
        /// <param name="retirementDate"></param>
        /// <param name="reviewDate"></param>
        /// <param name="lastModifiedBy"></param>
        /// <param name="sourceReleaseDate"></param>
        /// <param name="roleId"></param>
        /// <param name="id"></param>
        public Platform(string name, int serviceId, int nationId, int? versionId, DateTime? retirementDate, DateTime reviewDate, 
            int lastModifiedBy,DateTime sourceReleaseDate, int? roleId, int id = default(int)) : base(id)
        {
            Name = name;
            ServiceId = serviceId;
            NationId = nationId;
            VersionId = versionId;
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

        [ForeignKey("Version")]
        public int? VersionId { get; private set; }

        [ForeignKey("LastModifiedBy")]
        public int LastModifiedById { get; private set; }

        [ForeignKey("Role")]
        public int? PlatformRoleId { get; private set; }



    }
}
