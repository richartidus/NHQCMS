using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.ActionItemStatusList
{
    /// <summary>
    /// View model for displaying the status of a single <see cref="BaseActionItem"/> in a list.
    /// </summary>
    public class ActionItemStatusViewModel
    {
        /// <summary>
        /// Gets or sets the database ID of the item.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the formatted number (meeting and number) for the item.
        /// </summary>
        [DisplayName("Number")]
        public string FormattedNumber { get; set; }

        /// <summary>
        /// Gets or sets the action description for the item.
        /// </summary>
        [DisplayName("Description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether all actionees are included.
        /// </summary>
        public bool IncludeAll { get; set; }

        /// <summary>
        /// Gets or sets the actionees that are included in the item.
        /// </summary>
        /// <remarks>Not set if <see cref="IncludeAll"/> is true.</remarks>
        [DisplayName("Actionees")]
        public IEnumerable<ActioneeViewModel> IncludedActionees { get; set; }
            = new List<ActioneeViewModel>();

        /// <summary>
        /// Gets or sets the actionees that are exempt from the item.
        /// </summary>
        [DisplayName("Exemptions")]
        public IEnumerable<ActioneeViewModel> ExemptActionees { get; set; }

        /// <summary>
        /// Gets or sets the deadline for the item.
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm:ss}Z")]
        public DateTimeOffset Deadline { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the item is under a silence procedure.
        /// </summary>
        public bool SilenceProcedure { get; set; }

        /// <summary>
        /// Gets or sets a list of <see cref="Meeting"/> entities that have received responses to the <see cref="BaseActionItem"/>.
        /// </summary>
        [DisplayName("Responses Received")]
        public Dictionary<Meeting, List<ActionItemResponse>> MeetingsWithResponses { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user viewing the model can respond to the item.
        /// </summary>
        public bool CanRespond { get; set; }

        /// <summary>
        /// Gets or sets the state of the item.
        /// </summary>
        public AgendaItemElementState State { get; set; }

        /// <summary>
        /// Gets or sets the ID of the current <see cref="Meeting"/>.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="Meeting"/> the item was raised at.
        /// </summary>
        public int MeetingRasiedAtId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current logged in user is a Group Manager.
        /// </summary>
        public bool UserIsGroupManager { get; set; }
    }
}
