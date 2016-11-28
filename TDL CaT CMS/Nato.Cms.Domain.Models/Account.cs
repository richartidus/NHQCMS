using System;
using System.Collections.Generic;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a users account for a specific group.
    /// </summary>
    public class Account : DataStoreEntityBase
    {
        /// <summary>
        /// Member variable for <see cref="RequestReason"/> property.
        /// </summary>
        private string _requestReason = null;

        /// <summary>
        /// Member variable for <see cref="Status"/> property.
        /// </summary>
        private AccountStatus _status = AccountStatus.AwaitingApproval;

        /// <summary>
        /// Initializes a new instance of the <see cref="Account"/> class.
        /// </summary>
        public Account()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Account"/> class.
        /// </summary>
        /// <param name="id">The database identifier for the account.</param>
        public Account(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="User"/> identifier this <see cref="Account"/> belongs to.
        /// </summary>
        /// <remarks>Used for column annotations only.</remarks>
        public int UserId { get; protected set; }

        /// <summary>
        /// Gets or sets the navigation property of the <see cref="User"/> this <see cref="Account"/> belongs to.
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Group"/> identifier this <see cref="Account"/> belongs to.
        /// </summary>
        /// <remarks>Used for column annotations only.</remarks>
        public int GroupId { get; protected set; }

        /// <summary>
        /// Gets or sets the navigation property of the <see cref="Group"/> this <see cref="Account"/> belongs to.
        /// </summary>
        public virtual Group Group { get; set; }

        /// <summary>
        /// Gets or sets the status of the <see cref="Account"/> for this group.
        /// When changing to a status that is not a request the <see cref="RequestReason"/> property will be set to null.
        /// </summary>
        public AccountStatus Status
        {
            get
            {
                return _status;
            }

            set
            {
                _status = value;

                if (AccountIsRequest() == false)
                {
                    _requestReason = null;
                }
            }
        }

        /// <summary>
        /// Gets or sets the role of the <see cref="Account"/> within the group.
        /// </summary>
        public AccountRole Role { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Account"/> has been approved by the group's Head of Delegation.
        /// </summary>
        public bool Approved { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Account"/> reason for requesting access to the group.
        /// Set to null if account has been activated.
        /// </summary>
        public string RequestReason
        {
            get
            {
                return _requestReason;
            }

            set
            {
                if (AccountIsRequest() == false && value != null)
                {
                    throw new InvalidStatusException(
                        "Request reason can only be set on accounts that are pending approval/activation.");
                }

                if (AccountIsRequest() && string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException(
                        "Request reason cannot be null/whitespace for accounts pending approval/activation.");
                }

                _requestReason = value.TrimIfNotNull();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether <see cref="Account"/> wants to receive notifications.
        /// </summary>
        public bool RecieveEmailNotifications { get; set; }

        /// <summary>
        /// Gets or sets <see cref="Account"/> specific permissions that are granted in addition to permissions from the <see cref="Account"/>'s <see cref="Role"/>.
        /// </summary>
        public virtual ICollection<AccountPermission> AccountPermissions { get; set; }

        /// <summary>
        /// Gets or sets the additional, group-specific <see cref="AccountRole"/>.
        /// </summary>
        public AccountRole? AdditionalRole { get; set; }

        /// <summary>
        /// Gets the <see cref="PermissionRole"/> to use with the <see cref="Account"/>.
        /// </summary>
        /// <returns>The <see cref="PermissionRole"/>.</returns>
        public PermissionRole? AccountPermissionRole()
        {
            PermissionRole? returnRole = null;

            switch (Role)
            {
                case AccountRole.Administrator:

                    returnRole = PermissionRole.Administrator;
                    break;

                case AccountRole.GroupManager:

                    returnRole = PermissionRole.GroupManager;
                    break;

                case AccountRole.HeadOfDelegation:

                    if (User.Nationality.IsNatoNation)
                    {
                        returnRole = PermissionRole.HeadOfDelegation;
                    }
                    else
                    {
                        returnRole = PermissionRole.LimitedHeadOfDelegation;
                    }

                    break;

                case AccountRole.User:

                    if (User.Status == Statuses.Industry)
                    {
                        returnRole = PermissionRole.Industry;
                    }
                    else if (User.Nationality.IsNatoNation)
                    {
                        returnRole = PermissionRole.User;
                    }
                    else
                    {
                        returnRole = PermissionRole.LimitedUser;
                    }

                    break;
            }

            return returnRole;
        }

        /// <summary>
        /// Checks if the account is a request for access.
        /// </summary>
        /// <returns>True if the account is non-active and a request, false otherwise.</returns>
        public bool AccountIsRequest()
        {
            return Status == AccountStatus.AwaitingApproval || Status == AccountStatus.AwaitingActivation;
        }
    }
}
