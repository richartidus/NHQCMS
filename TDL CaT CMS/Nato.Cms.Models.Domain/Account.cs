using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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
    public class Account : DataStoreEntityBase<Account, int>
    {
        /// <summary>
        /// Possible account statuses.
        /// </summary>
        public enum AccountStatus
        {
            [Display(Name="Awaiting Head of Delegation Approval")]
            AwaitingHoDApproval = 0,
            [Display(Name="Awaiting Manager Activation")]
            AwaitingManagerActivation = 1,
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
        /// Member variable for <see cref="ApprovedByHoD"/> property.
        /// </summary>
        private bool m_ApprovedByHoD = false;

        /// <summary>
        /// Member variable for <see cref="ApprovedByManager"/> property.
        /// </summary>
        private bool m_ApprovedByManager = false;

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
        /// </summary>
        public AccountStatus Status
        {
            get { return m_Status; }
            set { m_Status = value; }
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
        public bool ApprovedByHoD
        {
            get { return m_ApprovedByHoD; }
            set { m_ApprovedByHoD = value; }
        }

        /// <summary>
        /// Whether this account has been approved by a group manager.
        /// </summary>
        public bool ApprovedByManager
        {
            get { return m_ApprovedByManager; }
            set { m_ApprovedByManager = value; }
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
