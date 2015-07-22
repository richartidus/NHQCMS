using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Common;
using Nato.Cms.Models.Domain.Exceptions;

namespace Nato.Cms.Models.Domain
{
    [AttributeUsage(System.AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
    public class ShowOnRequestAccessPageAttribute : System.Attribute
    {
        public ShowOnRequestAccessPageAttribute() { }
    }

    /// <summary>
    /// Represents a users account for a specific group.
    /// </summary>
    public class Account : DataStoreEntityBase
    {
        /// <summary>
        /// Possible account statuses.
        /// </summary>
        public enum AccountStatus
        {
            [Display(Name="Awaiting Head of Delegation Approval")]
            AwaitingApproval = 0,
            [Display(Name="Awaiting Manager Activation")]
            AwaitingActivation = 1,
            [Display(Name="Awaiting User Registration")]
            AwaitingUserCreation = 2, //Used when user needs to create/verify their account via email link
            Activated = 3,
            Deactivated = 4,
            Rejected = 5,
            [Display(Name = "Awaiting Support Staff Activation")]
            AwaitingSupportStaffActivation = 6,
        };

        /// <summary>
        /// The possible roles a user can have in a group.
        /// </summary>
        public enum Roles
        {
            None = -1, //Used in auth filters for no specific role required to access action.
            Administrator = 0,
 	        Manager = 1,
            [ShowOnRequestAccessPage]
            [Display(Name="Head of Delegation")]
 	        HeadOfDelegation = 2,
            [ShowOnRequestAccessPage]
 	        User = 3,
            [Display(Name="Limited User")]
	        LimitedUser = 4,
            [Display(Name="Approved Partner")]
 	        ApprovedPartner = 5
        };

        /// <summary>
        /// Member variable for <see cref="Status"/> property.
        /// </summary>
        private AccountStatus m_Status = AccountStatus.Deactivated;

        /// <summary>
        /// Member variable for <see cref="Role"/> property.
        /// </summary>
        private Roles m_Role = default(Roles);

        /// <summary>
        /// Member variable for <see cref="Approved"/> property.
        /// </summary>
        private bool m_approved = false;

        /// <summary>
        /// Member variable for <see cref="Activated"/> property.
        /// </summary>
        private bool m_activated = false;

        /// <summary>
        /// Member variable for <see cref="RequestReason"/> property.
        /// </summary>
        private string m_requestReason = null;

        /// <summary>
        /// Reason for the accounts rejection (if rejected).
        /// </summary>
        public virtual AccountRejection AccountRejection { get; set; }

        /// <summary>
        /// Id of the user the account is for. Used by EF for navigation.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// The user this account belongs to.
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// Id of the group the account is for. Used by EF for navigation.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// The group this account belongs to.
        /// </summary>
        public virtual Group Group { get; set; }

        /// <summary>
        /// The status of the users account for this group.
        /// When changing to a status that is not a request the RequestReason property will be set to null.
        /// </summary>
        public AccountStatus Status
        {
            get { return m_Status; }
            set
            {
                m_Status = value;
                if (!AccountIsRequest())
                {
                    m_requestReason = null;
                }
            }
        }

        /// <summary>
        /// The role of the user within the group.
        /// </summary>
        public Roles Role
        {
            get { return m_Role; }
            set { m_Role = value; }
        }

        /// <summary>
        /// Whether this account has been approved by the group Head of Delegation.
        /// </summary>
        public bool Approved
        {
            get { return m_approved; }
            set { m_approved = value; }
        }

        /// <summary>
        /// Whether this account has been approved by a group manager.
        /// </summary>
        public bool Activated
        {
            get { return m_activated; }
            set { m_activated = value; }
        }

        /// <summary>
        /// The users reason for requesting access to the group.
        /// Set to null if account has been activated.
        /// </summary>
        public string RequestReason
        {
            get
            {
                return m_requestReason;
            }
            set
            {
                if (!AccountIsRequest() && value != null)
                {
                    throw new InvalidStatusException("Request reason can only be set on accounts that are pending approval/activation.");
                }

                if (AccountIsRequest() && string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Request reason cannot be null/whitespace for accounts pending approval/activation.");
                }

                m_requestReason = value.TrimIfNotNull();
            }
        }

        /// <summary>
        /// Checks if the account is a request for access.
        /// </summary>
        /// <returns>True if the account is non-active and a request, false otherwise.</returns>
        private bool AccountIsRequest()
        {
            return Status == AccountStatus.AwaitingApproval ||
                   Status == AccountStatus.AwaitingActivation ||
                   Status == AccountStatus.AwaitingSupportStaffActivation;
        }

        /// <summary>
        /// Creates a new Account.
        /// </summary>
        public Account() { }

        /// <summary>
        /// Creates a new Account using the passed database id.
        /// </summary>
        /// <param name="id">The database ID for the account.</param>
        public Account(int id) : base(id) { }
    }
}
