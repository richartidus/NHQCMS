using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Accounts
{
    /// <summary>
    /// View model used when deleting an <see cref="Account"/>.
    /// </summary>
    public class DeleteAccountViewModel
    {
        /// <summary>
        /// Gets or sets the data store ID of the <see cref="Account"/> to be deleted.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the data store ID of the <see cref="User"/> the <see cref="Account"/> belongs to.
        /// </summary>
        /// <remarks>Used to calculate which page to redirect to on cancel or deletion.</remarks>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the full name of the <see cref="User"/> the <see cref="Account"/> belongs to.
        /// </summary>
        [DisplayName("User's Name")]
        public string UserDisplayName { get; set; }

        /// <summary>
        /// Gets or sets the email address of the <see cref="User"/> the <see cref="Account"/> belongs to.
        /// </summary>
        [DisplayName("User's Email")]
        public string UserEmail { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="Group"/> the <see cref="Account"/> is for.
        /// </summary>
        [DisplayName("Group")]
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the role of the <see cref="Account"/>.
        /// </summary>
        public AccountRole Role { get; set; }

        /// <summary>
        /// Gets or sets the available users suitable for <see cref="AccountRole.HeadOfDelegation"/> selection.
        /// </summary>
        public SelectList AvailableHods { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [DisplayName("New Head of Delegation")]
        public int? SelectedHod { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user is the last <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        public bool IsLastHod { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="AvailableHods"/> select list has items.
        /// </summary>
        public bool HasAvailableHods => AvailableHods?.Count() != 0;

        /// <summary>
        /// Gets a value indicating whether the user can delete the account.
        /// </summary>
        public bool CanDelete => GetCanDelete();

        /// <summary>
        /// Retrieve a boolean value indicating whether the current <see cref="User"/>  can delete the <see cref="Account"/> .
        /// </summary>
        /// <returns>Boolean value indicating whether the current <see cref="User"/> can delete the <see cref="Account"/>.</returns>
        private bool GetCanDelete()
        {
            var canDelete = true;
            if (IsLastHod && HasAvailableHods == false)
            {
                canDelete = false;
            }

            return canDelete;
        }
    }
}