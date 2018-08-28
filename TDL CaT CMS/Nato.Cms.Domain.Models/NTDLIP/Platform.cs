using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.NTDLIP
{
    /// <summary>
    /// Contains details of a <see cref="Platform"/> within the NTDLIP.
    /// </summary>
    public class Platform : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Platform"/> class.
        /// </summary>
        /// <param name="name">Name of the <see cref="Platform"/>.</param>
        /// <param name="owner">Owner of the <see cref="Platform"/>.</param>
        /// <param name="service">Service.</param>
        /// <param name="id">Id of the <see cref="Platform"/>.</param>
        public Platform(string name, DocumentOwner owner, Service service, int id = default(int))
            : base(id)
        {
            Name = name;
            Service = service;
            Owner = owner;
            DataLinks = new List<DataLinkImplementationDetail>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Platform"/> class.
        /// </summary>
        protected Platform()
        {
        }

        /// <summary>
        /// Gets or sets the name of the <see cref="Platform"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the retirement date of the <see cref="Platform"/>.
        /// </summary>
        public DateTime? RetirementDate { get; set; }

        /// <summary>
        /// Gets or sets the review date of the <see cref="Platform"/>.
        /// </summary>
        public DateTime? ReviewDate { get; set; }

        /// <summary>
        /// Gets or sets the source release date of the <see cref="Platform"/>.
        /// </summary>
        public DateTime SourceReleaseDate { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Service"/> of the <see cref="Platform"/>.
        /// </summary>
        public virtual Service Service { get; set; }

        /// <summary>
        /// Gets or sets the entity that owns the <see cref="Platform"/>.
        /// </summary>
        public virtual DocumentOwner Owner { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="PlatformRole"/> of the <see cref="Platform"/>.
        /// </summary>
        public virtual PlatformRole Role { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationDetail"/> on this <see cref="Platform"/>.
        /// </summary>
        public virtual ICollection<DataLinkImplementationDetail> DataLinks { get; set; }

        /// <summary>
        /// Gets or sets the version of the <see cref="Platform"/>.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the comments about the <see cref="Platform"/>.
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the start date of the <see cref="Platform"/>.
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date for the <see cref="Platform"/>.
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ServiceId"/> of the <see cref="Platform"/>.
        /// </summary>
        [ForeignKey("Service")]
        public int ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DocumentOwner"/> Id of the <see cref="Platform"/>.
        /// </summary>
        [ForeignKey("Owner")]
        public int OwnerId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="PlatformRole"/> Id of the <see cref="Platform"/>.
        /// </summary>
        [ForeignKey("Role")]
        public int? PlatformRoleId { get; set; }
    }
}
