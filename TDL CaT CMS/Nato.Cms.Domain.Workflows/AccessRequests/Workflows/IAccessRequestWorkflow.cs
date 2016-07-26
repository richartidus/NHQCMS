using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Workflows
{
    /// <summary>
    /// Interfaces for access request work flows.
    /// </summary>
    public interface IAccessRequestWorkflow
    {
        /// <summary>
        /// Stores a new <see cref="Account"/> for a new user in the database.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        void CreateRequest(IAccessRequestViewModel request);

        /// <summary>
        /// Stores a new <see cref="Account"/> for an existing user in the database.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <param name="user">The <see cref="User"/> to create the <see cref="Account"/> for.</param>
        void CreateRequestForExistingUser(IAccessRequestViewModel request, User user);

        /// <summary>
        /// Marks an <see cref="Account"/> as approved by a <see cref="AccountRole.HeadOfDelegation"/> and sets the <see cref="AccountStatus"/> to <see cref="AccountStatus.AwaitingActivation"/>.
        /// Also notifies the <see cref="AccountRole.GroupManager"/>s of the <see cref="Group"/>.
        /// </summary>
        /// <param name="invoker">The <see cref="User"/> performing the approval.</param>
        /// <param name="actualRole">The actual <see cref="AccountRole"/> of the access request to use.</param>
        void Approve(User invoker, AccountRole actualRole);

        /// <summary>
        /// Marks an <see cref="Account"/> as activated by a <see cref="AccountRole.GroupManager"/> and sets the <see cref="AccountStatus"/> to <see cref="AccountStatus.Activated"/>.
        /// Also notifies the <see cref="AccountRole.GroupManager"/>s of the <see cref="Group"/>.
        /// </summary>
        /// <param name="invoker">The <see cref="User"/> performing the approval.</param>
        /// <param name="actualRole">The actual <see cref="AccountRole"/> of the access request to use (Only required if the <see cref="Account"/> has skipped <see cref="AccountRole.HeadOfDelegation"/> approval).</param>
        void Activate(User invoker, AccountRole? actualRole = null);

        /// <summary>
        /// Ensures that the <see cref="Account"/> the workflow is for is in a state that can be rejected.
        /// </summary>
        void CheckIsRejectable();

        /// <summary>
        /// Rejects an access request <see cref="Account"/>.
        /// </summary>
        /// <param name="rejector">The <see cref="User"/> performing the rejection.</param>
        /// <param name="reason">Description of why the request is being rejected.</param>
        void Reject(User rejector, string reason);
    }
}
