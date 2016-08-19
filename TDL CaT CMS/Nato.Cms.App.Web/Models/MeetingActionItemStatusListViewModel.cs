using System.Collections.Generic;
using Nato.Cms.App.Web.Models.Nations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Responsible for holding a given Action Item for a meeting/hod.
    /// </summary>
    public class MeetingActionItemStatusListViewModel
    {
        public int Id { get; set; }

        public int MeetingNumber { get; set; }

        public int ActionItemNumber { get; set; }

        /// <summary>
        /// Long description of the Action Item.
        /// </summary>
        public string ActionItemDescription { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether all Nations and SC's are included on the action item.
        /// </summary>
        public bool IncludeAll { get; set; }

        /// <summary>
        /// Actionees that are included in the given Action Item.
        /// </summary>
        public List<NationViewModel> IncludedActionees { get; set; }

        /// <summary>
        /// Actionees that have either Exempt themselves or are already exempt
        /// </summary>
        public List<NationViewModel> ExemptActionees { get; set; }

        public bool NationsAndSCs { get; set; }

        /// <summary>
        /// Date deadline for the given Action Item.
        /// </summary>
        public string Deadline { get; set; }

        /// <summary>
        /// Whether or not the given Action Item is a Silent Procedure.
        /// </summary>
        public bool SilenceProcedure { get; set; }

        /// <summary>
        /// Lists of all the documents as responses to a given Action Item.
        /// </summary>
        public List<AgendaItemResponseViewModel> ResponsesReceived { get; set; }

        /// <summary>
        /// Whether the Action Item is Open or Closed.
        /// </summary>
        public bool OpenClosed { get; set; }

        /// <summary>
        /// Whether the HoD can respond or not.
        /// </summary>
        public bool CanRespond { get; set; }

        public List<ActionItemResponse> DocumentNames { get; set; }

        /// <summary>
        /// The Meeting the action item was raised at
        /// </summary>
        public Meeting MeetingActionItemRaisedAt { get; set; }
    }
}
