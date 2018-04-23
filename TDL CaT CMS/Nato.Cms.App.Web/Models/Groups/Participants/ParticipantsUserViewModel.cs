using System;
using System.ComponentModel;
using System.Linq;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Groups.Participants
{
    /// <summary>
    /// View model for a participant of a <see cref="Group"/>.
    /// </summary>
    public class ParticipantsUserViewModel : UserRowViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ParticipantsUserViewModel"/> class.
        /// </summary>
        /// <param name="account"><see cref="Account"/> for a <see cref="User"/> in a <see cref="Group"/>.</param>
        public ParticipantsUserViewModel(Account account)
            : base(account.User)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            AccountId = account.Id;
            GroupPosition = EnumHelper.GetValueDisplayName<AccountRole>(account.Role);
            PermissionRole = account.AdditionalAccountRole != null
                ? EnumHelper.GetValueDisplayName<AdditionalRole>(account.AdditionalAccountRole.Role)
                : GroupPosition;
            HasAdditionalPermissions = account.AccountPermissions.Any();
        }

        /// <summary>
        /// Gets or sets a value indicating wether the participant is a Head of Delegation or not.
        /// </summary>
        [DisplayName("User Type")]
        public string GroupPosition { get; set; }

        /// <summary>
        /// Gets or sets the id of the account that associates the user with the group
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="PermissionRole"/> of the <see cref="Account"/>.
        /// </summary>
        [DisplayName("Permission")]
        public string PermissionRole { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user already has additional permissions set.
        /// </summary>
        public bool HasAdditionalPermissions { get; set; }
    }
}
