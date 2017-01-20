using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// View model containing properties used by all views representing a child entity of <see cref="BaseActionItem"/>.
    /// </summary>
    public abstract class BaseActionItemViewModel
    {
        /// <summary>
        /// Gets or sets the description of the action for the item.
        /// </summary>
        [Required]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the date and time the item must be completed by.
        /// </summary>
        [Required]
        public DateTimeOffset? Deadline { get; set; }

        /// <summary>
        /// Gets or sets the view model containing the actionee lists.
        /// </summary>
        [Required]
        public Editors.ActioneeList.ActioneeViewModel Actionees { get; set; }
            = new Editors.ActioneeList.ActioneeViewModel();

        /// <summary>
        /// Gets or sets a value indicating whether the item is a silence procedure.
        /// </summary>
        [Required]
        [DisplayName("Silence Procedure")]
        public bool SilenceProcedure { get; set; }
    }
}
