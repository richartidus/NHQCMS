using System;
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
        public String Section_Title { get; set; }

        /// <summary>
        /// Don't know what this is, is present in the old system.
        /// </summary>
        public Boolean Repeating { get; set; }

        /// <summary>
        /// A section header can have many Agenda Items.
        /// </summary>
        public virtual AgendaViewModel Agenda_Items { get; set; }
    }
}