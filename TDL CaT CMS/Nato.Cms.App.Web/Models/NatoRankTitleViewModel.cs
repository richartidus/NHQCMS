using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the NatoRankTitle model
    /// </summary>
    public class NatoRankTitleViewModel
    {
        /// <summary>
        /// Database ID for the NATO rank / title
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the NATO rank or title
        /// </summary>
        [Required]
        [MaxLength(NatoRankTitle.NameMaxLength, ErrorMessage = "Name cannot exceed {1} characters.")]
        [RegularExpression(
            NatoRankTitle.NameAllowedRegex,
            ErrorMessage = "Name can only contain letters, numbers and hyphens.")]
        public string Name { get; set; }

        /// <summary>
        /// Whether this item is a rank or a title.
        /// </summary>
        /// <remarks>Nullable to allow drop-down in view to default to blank option.</remarks>
        [Required]
        [DisplayName("Rank / Title")]
        [EnumDataType(typeof(RankTitle))]
        public RankTitle? RankOrTitle { get; set; }
    }
}
