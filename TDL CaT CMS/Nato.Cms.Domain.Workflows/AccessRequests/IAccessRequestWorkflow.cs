using System.ServiceModel.Channels;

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
        void StoreRequest();

        /// <summary>
        /// Notifies relevant users that a new access request has been submitted.
        /// </summary>
        void NotifySubmission();
    }
}
