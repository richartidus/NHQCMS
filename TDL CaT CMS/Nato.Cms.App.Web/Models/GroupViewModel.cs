using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Basic view model for the Group
    /// </summary>
    public class GroupViewModel
    {
        public MyCollaborationViewModel CollaborationsViewModel { get; set; }
        
        /// <summary>
        /// Gets or sets Database Id for the Group
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the group
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the parent id of the group
        /// </summary>
        [DisplayName("Parent")]
        public int? ParentId { get; set; }

        /// <summary>
        /// Gets or sets the data for the parent
        /// </summary>
        [DisplayName("Parent")]
        public string ParentName { get; set; }

        /// <summary>
        /// Gets or sets the group type supported
        /// </summary>
        [DisplayName("Group Type")]
        [Required]
        public GroupType? GroupType { get; set; }

        /// <summary>
        /// Gets or sets the existing name of the Group (used for renaming SharePoint sites)
        /// </summary>
        public string ExistingName { get; set; }

        /// <summary>
        /// Gets or sets the full name of the group.
        /// </summary>
        [DisplayName("Full Name")]
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the identifier used for the group used within the document number
        /// </summary>
        [DisplayName("Document Prefix")]
        public string DocumentPrefix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a manager or not. Used to show/hide manager options.
        /// </summary>
        public bool CurrentUserIsManager { get; set; }

        /// <summary>
        /// Gets or sets the ID of the groups support staff (if any).
        /// </summary>
        [DisplayName("Support Staff Group")]
        [Required]
        public int SupportStaffId { get; set; }

        /// <summary>
        /// Gets or sets the name of the groups support staff group.
        /// </summary>
        [DisplayName("Support Staff Group")]
        public string SupportStaffName { get; set; }

        /// <summary>
        /// Gets or sets a list of available parent groups for the group being edited.
        /// </summary>
        public IEnumerable<SelectListItem> AvailableParentGroups { get; set; }

        /// <summary>
        /// Gets or sets a list of available support staff teams for the group being edited.
        /// </summary>
        public IEnumerable<SelectListItem> AvailableSupportStaffs { get; set; }
    }
}
