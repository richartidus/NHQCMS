using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// A represenation of PlatformDetailsViewModel.
    /// </summary>
    public class PlatformDetailsViewModel
    {
        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        public int ID { get; set; }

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
        /// Gets or sets the NationID.
        /// </summary>
        public int NationID { get; set; }

        /// <summary>
        /// Gets or sets the Nation.
        /// </summary>
        public string Nation { get; set; }

        /// <summary>
        /// Gets or sets the RoleID.
        /// </summary>
        [DisplayName("Role Name")]
        [Required]
        public int RoleID { get; set; }

        /// <summary>
        /// Gets or sets the Rolename.
        /// </summary>
        [DisplayName("Role Name")]
        public string RoleName { get; set; }

        /// <summary>
        /// Gets or sets the Roles.
        /// </summary>
        public SelectList Roles { get; set; }

        /// <summary>
        /// Gets or sets the list of available data links for the user to add to the platform
        /// </summary>
        [DisplayName("Data Link")]
        public SelectList AvailableDataLinks { get; set; }

        /// <summary>
        /// Gets or sets the Id of the avaiable data link id.
        /// </summary>
        [DisplayName("Data Link")]
        public int AvailableDataLinkID { get; set; }

        /// <summary>
        /// Gets or sets the PriorityID of the a data link.
        /// </summary>
        public int PriorityId { get; set; }

        /// <summary>
        /// Gets or sets a select list of Priorities.
        /// </summary>
        [DisplayName("Priority")]
        public SelectList Priorities { get; set; }

        /// <summary>
        /// Gets or sets the StartYear for a data link implementation.
        /// </summary>
        [DisplayName("Start Year")]
        [Range(1900, 9999, ErrorMessage = "Start Year must be between 1900 and 9999")]
        public int StartYear { get; set; }

        /// <summary>
        /// Gets or sets the EndYear for a data link implementation.
        /// </summary>
        [DisplayName("End Year")]
        [Range(1900, 9999, ErrorMessage = "End Year must be between 1900 and 9999")]
        public int EndYear { get; set; }

        /// <summary>
        /// Gets or sets the Comment.
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the ServiceID.
        /// </summary>
        [Required]
        [DisplayName("Service")]
        public int ServiceID { get; set; }

        /// <summary>
        /// Gets or sets the Service.
        /// </summary>
        public string Service { get; set; }

        /// <summary>
        /// Gets or sets the Services.
        /// </summary>
        public SelectList Services { get; set; }

        /// <summary>
        /// Gets or sets the DataLinks.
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

        /// <summary>
        /// Gets or sets a value indicating whether ViewDetails is true or false.
        /// </summary>
        public bool ViewDetails { get; set; }
    }
}
