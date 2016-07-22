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
        /// Stores a new <see cref="Account"/> for a new user in the database ready for approval.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        void CreateRequest(IAccessRequestViewModel request);

        /// <summary>
        /// Stores a new <see cref="Account"/> for an existing user in the database ready for approval.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <param name="user">The user to create the <see cref="Account"/> for.</param>
        void CreateRequestForExistingUser(IAccessRequestViewModel request, User user);

        /// <summary>
        /// Notifies relevant users of a new access request submission.
        /// </summary>
        void NotifySubmission();

        /// <summary>
        /// Marks an account as approved by heads of delegation, sets status to awaiting manager activation and notifies managers.
        /// </summary>
        /// <param name="invoker">The user performing the approval.</param>
        /// <param name="actualRole">The actual role of the access request.</param>
        void Approve(User invoker, AccountRole actualRole);

        /// <summary>
        /// Activates a user's account.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role of the access request (if a HoD was unavailable to select one).</param>
        void Activate(User invoker, AccountRole? actualRole = null);

        /// <summary>
        /// Ensures that a <see cref="User"/> can reject an <see cref="Account"/>.
        /// </summary>
        /// <param name="rejector">The <see cref="User"/> performing the rejection.</param>
        void CheckInvokerCanRejectAccount(User rejector);

        /// <summary>
        /// Rejects an access request <see cref="Account"/>.
        /// </summary>
        /// <param name="rejector">The <see cref="User"/> performing the rejection.</param>
        /// <param name="reason">Description of why the request is being rejected.</param>
        void Reject(User rejector, string reason);
    }
}
