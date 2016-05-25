using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for <see cref="NatoRankTitle"/>.
    /// </summary>
    public class NatoRankTitleViewModel
    {
        /// <summary>
        /// Gets or sets the database ID for the <see cref="NatoRankTitle"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="NatoRankTitle"/>.
        /// </summary>
        [Required]
        [MaxLength(NatoRankTitle.NameMaxLength, ErrorMessage = "Name cannot exceed {1} characters.")]
        [RegularExpression(
            NatoRankTitle.NameAllowedRegex,
            ErrorMessage = "Name can only contain letters, numbers, spaces and hyphens.")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the type of the <see cref="NatoRankTitle"/>.
        /// </summary>
        /// <remarks>Nullable to allow drop-down in view to default to blank option.</remarks>
        [Required]
        [DisplayName("Rank / Title")]
        [EnumDataType(typeof(RankTitle))]
        public RankTitle? RankOrTitle { get; set; }
    }
}
