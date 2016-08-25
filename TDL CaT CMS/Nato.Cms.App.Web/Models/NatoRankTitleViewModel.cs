using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for <see cref="NatoRankTitle"/>.
    /// </summary>
    public class NatoRankTitleViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoRankTitleViewModel"/> class.
        /// </summary>
        public NatoRankTitleViewModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoRankTitleViewModel"/> class.
        /// </summary>
        /// <param name="natoRankTitle">Domain object to create view model from.</param>
        public NatoRankTitleViewModel(NatoRankTitle natoRankTitle)
        {
            Id = natoRankTitle.Id;
            Name = natoRankTitle.Name;
            RankOrTitle = natoRankTitle.RankOrTitle;
        }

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
        [DisplayName("Type")]
        [EnumDataType(typeof(RankTitle))]
        public RankTitle? RankOrTitle { get; set; }

        /// <summary>
        /// Converts the view model to a <see cref="NatoRankTitle"/>.
        /// </summary>
        /// <returns>Newly constructed <see cref="NatoRankTitle"/>, constructed from the view model.</returns>
        public NatoRankTitle ToDomainModel()
        {
            return new NatoRankTitle(Name, RankOrTitle.Value, Id);
        }
    }
}
