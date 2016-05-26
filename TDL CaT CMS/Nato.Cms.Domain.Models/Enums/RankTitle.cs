using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// The type of a <see cref="NatoRankTitle"/>.
    /// </summary>
    public enum RankTitle
    {
        /// <summary>
        /// Represents a rank within the military.
        /// </summary>
        Rank = 0,

        /// <summary>
        /// Represents a civilian title.
        /// </summary>
        Title = 1,

        /// <summary>
        /// Represents a NATO grade for a civilian.
        /// </summary>
        [Display(Name = "NATO Grade - Civilian")]
        NatoGradeCivilian = 2
    }
}
