using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the NATO body views.
    /// </summary>
    public class NatoBodyViewModel
    {
        /// <summary>
        /// Database Id of the Nato Body
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the Nato Body
        /// </summary>
        [Required]
        [RegularExpression(ParticipatingEntity.VALID_NAME_CHARACTERS_REGULAR_EXPRESSION, ErrorMessage = "NATO body name can only contain characters from the Latin alphabet and spaces")]
        public string Name { get; set; }

        /// <summary>
        /// Abbreviation of the NATO body
        /// </summary>
        [Required]
        [StringLength(NatoBody.ABBREVIATION_LENGTH)]
        [RegularExpression(ParticipatingEntity.VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION,ErrorMessage = "Abbreviation can only contain upper characters from the Latin alphabet")]
        public string Abbreviation { get; set; }

    }

}