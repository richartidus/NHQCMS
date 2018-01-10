using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.ActionItemStatusList
{
    /// <summary>
    /// View model containing the information to remove a response from a meeting action item.
    /// </summary>
    public class DeleteActionItemResponseViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteActionItemResponseViewModel"/> class.
        /// </summary>
        /// <param name="response">The meeting action item response.</param>
        public DeleteActionItemResponseViewModel(ActionItemResponse response)
        {
            if (response == null)
            {
                throw new ArgumentNullException(nameof(response));
            }

            ResponseId = response.Id;
            ActionItemNumber = response.ActionItem.FormattedNumber;
            ReceivedResponseName = response.Revision.DocumentName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteActionItemResponseViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteActionItemResponseViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ActionItemResponse"/> <see cref="DataStoreEntityBase.Id"/> value.
        /// </summary>
        [Required]
        public int ResponseId { get; set; }

        /// <summary>
        /// Gets the action item number for the response.
        /// </summary>
        [DisplayName("Action Item Number")]
        public string ActionItemNumber { get; }

        /// <summary>
        /// Gets the received response document name.
        /// </summary>
        [DisplayName("Received Response")]
        public string ReceivedResponseName { get; }
    }
}
