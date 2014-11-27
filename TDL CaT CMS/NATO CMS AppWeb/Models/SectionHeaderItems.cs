using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Model for the list of Section Headers.
    /// </summary>
    public class SectionHeaderItems
    {
        /// <summary>
        /// Unique Identifier.
        /// </summary>
        [Required]
        public Int32 Id { get; set; }

        /// <summary>
        /// Property specifies the order in which Section Headers will appear in the list.
        /// An element with a greater value will appear before an element with a lower value.
        /// </summary>
        [Required]
        public Int32 Section_Order { get; set; }

        /// <summary>
        /// Name of the section.
        /// </summary>
        [Required]
        [Display(Name = "Section")]
        public String Section_Title { get; set; }

        /// <summary>
        /// Determines whether this Section should be copied into the next agenda
        /// </summary>
        [Required]
        public Boolean Repeating { get; set; }

        /// <summary>
        /// A section header can have many Agenda Items.
        /// </summary>
        /// public virtual ICollection<AgendaItems> Agenda_Items { get; set; }
    }
}