using System.ServiceModel.Channels;
using Nato.Cms.Models.Domain;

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
        void CreateRequest(IAccessRequest request);

        /// <summary>
        /// Notifies relevant users that a new access request has been submitted.
        /// </summary>
        void NotifySubmission();

        /// <summary>
        /// Marks an account as approved by a head of delegation and sets is status as awaiting manager activation.
        /// </summary>
        void Approve(Account.Roles actualRole);
    }
}
