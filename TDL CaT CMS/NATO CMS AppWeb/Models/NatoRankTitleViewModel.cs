using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;
using Nato.Cms.Data.ModelMapping;
using System.ComponentModel;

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
        [MaxLength(NatoRankTitle.NAME_MAX_LENGTH, ErrorMessage = "Name cannot exceed {1} characters.")]
        [RegularExpression(NatoRankTitle.NAME_ALLOWED_REGEX, ErrorMessage = "Name can only contain letters, numbers and hyphens.")]
        public string Name { get; set; }

        /// <summary>
        /// Whether this item is a rank or a title.
        /// </summary>
        [Required]
        [DisplayName("Rank / Title")]
        public NatoRankTitle.RankTitle RankOrTitle { get; set; }
    }
}