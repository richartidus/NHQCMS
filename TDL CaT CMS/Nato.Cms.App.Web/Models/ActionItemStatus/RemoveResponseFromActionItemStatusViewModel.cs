using System.ComponentModel;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.ActionItemStatus
{
    /// <summary>
    /// View model containing the information to remove a response from a meeting action item.
    /// </summary>
    public class RemoveResponseFromActionItemStatusViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveResponseFromActionItemStatusViewModel"/> class.
        /// </summary>
        /// <param name="response">The meeting action item response.</param>
        public RemoveResponseFromActionItemStatusViewModel(ActionItemResponse response)
        {
            ResponseId = response.Id;
            ReceivedResponseName = response.Revision.DocumentName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveResponseFromActionItemStatusViewModel"/> class.
        /// </summary>
        public RemoveResponseFromActionItemStatusViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ActionItemResponse"/> <see cref="DataStoreEntityBase.Id"/> value.
        /// </summary>
        public int ResponseId { get; set; }

        /// <summary>
        /// Gets the received response document name.
        /// </summary>
        [DisplayName("Received Response")]
        public string ReceivedResponseName { get; private set; }
    }
}
