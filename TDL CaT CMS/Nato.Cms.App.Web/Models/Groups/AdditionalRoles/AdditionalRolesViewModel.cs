using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Groups.AdditionalRoles
{
    /// <summary>
    /// Represents the view model for modifying the <see cref="AdditionalRole"/>s for a <see cref="Group"/>.
    /// </summary>
    public class AdditionalRolesViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="Group"/>
        /// /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the view model for the <see cref="AdditionalRole.Chairperson"/>.
        /// </summary>
        [Display(Name = "Chairperson")]
        public AdditionalRoleUserViewModel ChairpersonRole { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation for the <see cref="AdditionalRole.Chairperson"/>.
        /// </summary>
        public string ChairpersonRoleAbbreviation { get; set; }

        /// <summary>
        /// Gets or sets the view model for the <see cref="AdditionalRole.CoChairperson"/>.
        /// </summary>
        [Display(Name = "Co-Chairperson")]
        public IEnumerable<AdditionalRoleUserViewModel> CoChairpersonRoleUsers { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation for the <see cref="AdditionalRole.CoChairperson"/>.
        /// </summary>
        public string CoChairpersonRoleAbbreviation { get; set; }

        /// <summary>
        /// Gets or sets the view model for the <see cref="AdditionalRole.ViceChairperson"/>.
        /// </summary>
        [Display(Name = "Vice-Chairperson")]
        public AdditionalRoleUserViewModel ViceChairpersonRole { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation for the <see cref="AdditionalRole.ViceChairperson"/>.
        /// </summary>
        public string ViceChairpersonRoleAbbreviation { get; set; }

        /// <summary>
        /// Gets or sets the view model for the <see cref="AdditionalRole.CoViceChairperson"/>.
        /// </summary>
        [Display(Name = "Co-Vice-Chairperson")]
        public IEnumerable<AdditionalRoleUserViewModel> CoViceChairpersonRoleUsers { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation for the <see cref="AdditionalRole.CoViceChairperson"/>.
        /// </summary>
        public string CoViceChairpersonRoleAbbreviation { get; set; }

        /// <summary>
        /// Gets or sets the view model for the <see cref="AdditionalRole.Secretary"/>.
        /// </summary>
        [Display(Name = "Secretary")]
        public IEnumerable<AdditionalRoleUserViewModel> SecretaryRoleUsers { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation for the <see cref="AdditionalRole.Secretary"/>.
        /// </summary>
        public string SecretaryRoleAbbreviation { get; set; }
    }
}