using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain.NTDLIP
{
    public class Platform:DataStoreEntityBase<Platform,int>
    {
        public string Name { get; private set; }

        public DateTime? RetirementDate { get; private set; }

        public DateTime ReviewDate { get; private set; }

        public DateTime SourceReleaseDate { get; private set; }

        [ForeignKey("Service")]
        public int ServiceId { get; private set; }

        [ForeignKey("Nation")]
        public int NationId { get; private set; }

        [ForeignKey("Version")]
        public int? VersionId { get; private set; }

        [ForeignKey("User")]
        public int LastModifiedBy { get; private set; }

        [ForeignKey("Role")]
        public int? PlatformRoleId { get; private set; }

        protected Platform() { }

        /// <summary>
        /// 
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
            LastModifiedBy = lastModifiedBy;
            SourceReleaseDate = sourceReleaseDate;
            PlatformRoleId = roleId;
        }

        public virtual Service Service { get; set; }

        public virtual ParticipatingEntity Nation { get; set; }

        public virtual PlatformVersion Version { get; set; }

        public virtual User User { get; set; }

        public virtual PlatformRole Role { get; set; }
    }
}
