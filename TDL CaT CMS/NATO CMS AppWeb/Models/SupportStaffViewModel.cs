using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the SupportStaff model.
    /// </summary>
    public class SupportStaffViewModel
    {
        /// <summary>
        /// Database ID for the SupportStaff.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the Support Staff group.
        /// </summary>
        [Required]
        [MaxLength(ParticipatingEntity.NAME_MAX_LENGTH, ErrorMessage = "Name cannot exceed {1} characters.")]
        [RegularExpression(SupportStaff.VALID_NAME_CHARACTERS_REGULAR_EXPRESSION, ErrorMessage = "Name can only contain letters, numbers, spaces, /, - and &.")]
        public string Name { get; set; }
    }
}