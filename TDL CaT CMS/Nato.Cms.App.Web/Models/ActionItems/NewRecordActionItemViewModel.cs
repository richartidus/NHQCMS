using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.ActioneeList;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.ActionItems
{
    /// <summary>
    /// View model for creating a new <see cref="RecordActionItem"/>.
    /// </summary>
    public class NewRecordActionItemViewModel
    {
        /// <summary>
        /// Gets or sets the database ID of the <see cref="Meeting"/> to raise the item against.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets the description of the action for the item.
        /// </summary>
        [Required]
        public string Action { get; set; }

        /// <summary>
        /// Gets or sets the date the action item must be completed by.
        /// </summary>
        [Required]
        [DataType(DataType.Date)]
        public DateTime Deadline { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the item is a silent procedure.
        /// </summary>
        [Required]
        [DisplayName("Silent Procedure")]
        public bool SilentProcedure { get; set; }

        /// <summary>
        /// Gets or sets the status of the item.
        /// </summary>
        /// <remarks>Nullable to make drop-down default to blank.</remarks>
        [Required]
        [EnumDataType(typeof(ActionItemStatus))]
        public ActionItemStatus? Status { get; set; }

        /// <summary>
        /// Gets or sets the view model containing the actionee lists.
        /// </summary>
        [Required]
        public ActioneeViewModel Actionees { get; set; }
            = new ActioneeViewModel();
    }
}
