using System;
using System.ComponentModel;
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
        /// Initializes a new instance of the <see cref="DeleteAccountViewModel"/> class.
        /// </summary>
        /// <param name="account"><see cref="Account"/> being deleted.</param>
        public DeleteAccountViewModel(Account account)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            AccountId = account.Id;
            UserId = account.User.Id;
            UserDisplayName = account.User.DisplayName;
            UserEmail = account.User.Email;
            GroupName = account.Group.Name;
            Role = account.Role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAccountViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public DeleteAccountViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the data store ID of the <see cref="Account"/> to be deleted.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets the data store ID of the <see cref="User"/> the <see cref="Account"/> belongs to.
        /// </summary>
        /// <remarks>Used to calculate which page to redirect to on cancel or deletion.</remarks>
        public int UserId { get; private set; }

        /// <summary>
        /// Gets the full name of the <see cref="User"/> the <see cref="Account"/> belongs to.
        /// </summary>
        [DisplayName("User's Name")]
        public string UserDisplayName { get; private set; }

        /// <summary>
        /// Gets the email address of the <see cref="User"/> the <see cref="Account"/> belongs to.
        /// </summary>
        [DisplayName("User's Email")]
        public string UserEmail { get; private set; }

        /// <summary>
        /// Gets the name of the <see cref="Group"/> the <see cref="Account"/> is for.
        /// </summary>
        [DisplayName("Group")]
        public string GroupName { get; private set; }

        /// <summary>
        /// Gets the role of the <see cref="Account"/>.
        /// </summary>
        public AccountRole Role { get; private set; }
    }
}