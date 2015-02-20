namespace Nato.Cms.Models.Workflows.AccessRequests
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
    }
}
