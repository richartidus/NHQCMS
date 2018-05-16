using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// A representation of <see cref="PlatformDetailsViewModel"/>.
    /// </summary>
    public class PlatformDetailsViewModel
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Message.
        /// </summary>
        public ProcessViewModelMessage Message { get; set; }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [Required(ErrorMessage = "Name of the platform is required")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the NationId.
        /// </summary>
        public int NationId { get; set; }

        /// <summary>
        /// Gets or sets the Nation.
        /// </summary>
        public string Nation { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="PlatformRole"/> Id.
        /// </summary>
        [DisplayName("Role Name")]
        [Required]
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="PlatformRole"/> name.
        /// </summary>
        [DisplayName("Role Name")]
        public string RoleName { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="PlatformRole"/>s.
        /// </summary>
        public SelectList Roles { get; set; }

        /// <summary>
        /// Gets or sets a <see cref="SelectList"/> of available <see cref="DataLink"/>s for the user to add to the <see cref="Platform"/>.
        /// </summary>
        [DisplayName("Data Link")]
        public SelectList AvailableDataLinks { get; set; }

        /// <summary>
        /// Gets or sets the Id of the avaiable <see cref="DataLink"/> Id.
        /// </summary>
        [DisplayName("Data Link")]
        public int AvailableDataLinkId { get; set; }

        /// <summary>
        /// Gets or sets the PriorityId of the a <see cref="DataLink"/>.
        /// </summary>
        public int PriorityId { get; set; }

        /// <summary>
        /// Gets or sets a <see cref="SelectList"/> of <see cref="DataLinkImplementationPriority"/>s.
        /// </summary>
        [DisplayName("Priority")]
        public SelectList Priorities { get; set; }

        /// <summary>
        /// Gets or sets the StartYear for a <see cref="DataLink"/> implementation.
        /// </summary>
        [DisplayName("Start Year")]
        [Range(1900, 9999, ErrorMessage = "Start Year must be between 1900 and 9999")]
        public int StartYear { get; set; }

        /// <summary>
        /// Gets or sets the EndYear for a <see cref="DataLink"/> implementation.
        /// </summary>
        [DisplayName("End Year")]
        [Range(1900, 9999, ErrorMessage = "End Year must be between 1900 and 9999")]
        public int EndYear { get; set; }

        /// <summary>
        /// Gets or sets the Comment.
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Service"/> Id.
        /// </summary>
        [Required]
        [DisplayName("Service")]
        public int ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Service"/>.
        /// </summary>
        public string Service { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Service"/>s.
        /// </summary>
        public SelectList Services { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="List{DataLink}"/>.
        /// </summary>
        [DisplayName("Data Links")]
        public List<DataLinkViewModel> DataLinks { get; set; }

        /// <summary>
        /// Gets or sets the Version.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the RetirementYear.
        /// </summary>
        [Range(1900, 9999, ErrorMessage = "Retirement Year must be between 1900 and 9999")]
        [DisplayName("Retirement Year")]
        public int RetirementYear { get; set; }

        /// <summary>
        /// Gets or sets the SourceReleaseDate.
        /// </summary>
        [Range(1900, 9999, ErrorMessage = "Source Release must be between 1900 and 9999")]
        [DisplayName("Source Release Date")]
        public int SourceReleaseDate { get; set; }

        /// <summary>
        /// Gets or sets the FeedbackMessage.
        /// </summary>
        public string FeedbackMessage { get; set; }
    }
}
