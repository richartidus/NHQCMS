using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Model for the list of Agenda Items.
    /// </summary>
    public class AgendaItems
    {
        /// <summary>
        /// Unique Identifier.
        /// </summary>
        [Required]
        public Int32 Id { get; set; }

        /// <summary>
        /// The name of the Agenda.
        /// </summary>
        [Required]
        [Display(Name = "Agenda")]
        public String Agenda_Text { get; set; }

        /// <summary>
        /// Property specifies the order in which Agenda Items will appear in the list.
        /// An element with a greater value will appear before an element with a lower value.
        /// </summary>
        [Required]
        public Int32 Item_Order { get; set; }

        /// <summary>
        /// Determines whether this agenda item should be copied into the next agenda.
        /// </summary>
        [Required]
        public Boolean Repeating { get; set; }

        ///
        /// Todo: Implement these;
        ///
        //public virtual ICollection<References> References { get; set; }
        //public virtual ICollection<MeetingActions> Meeting_Actions { get; set; }
        //public virtual ICollection<ActionItems> Action_Items { get; set; }
    }
}