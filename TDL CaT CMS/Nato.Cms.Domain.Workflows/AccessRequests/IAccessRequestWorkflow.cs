using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Interfaces for access request work flows.
    /// </summary>
    public interface IAccessRequestWorkflow
    {
        /// <summary>
        /// Stores a user and account request in the database ready of approval.
        /// </summary>
        /// <param name="request">Request to create a new <see cref="User"/> and <see cref="Account"/> for.</param>
        void CreateRequest(IAccessRequest request);

        /// <summary>
        /// Stores a new <see cref="Account"/> for an existing user in the database ready for approval.
        /// </summary>
        /// <param name="request">Request to create a new <see cref="Account"/> for.</param>
        void CreateRequestForExistingUser(IAccessRequest request, User user);

        /// <summary>
        /// Notifies relevant users that a new access request has been submitted.
        /// </summary>
        void NotifySubmission();

        /// <summary>
        /// Marks an account as approved by heads of delegation, sets status to awaiting manager activation and notifies managers.
        /// </summary>
        void Approve(User invoker, Role actualRole);

        /// <summary>
        /// Activates a users account.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role of the access request (if a HoD was unavailable to select one).</param>
        void Activate(User invoker, Role? actualRole = null);
    }
}
