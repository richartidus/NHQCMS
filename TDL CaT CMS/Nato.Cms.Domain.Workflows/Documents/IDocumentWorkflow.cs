using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Workflows.Documents
{
    /// <summary>
    /// Interface which document work flows must implement.
    /// </summary>
    public interface IDocumentWorkflow
    {
        /// <summary>
        /// Publishes a document.
        /// </summary>
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <returns>The revision that has been published.</returns>
        Revision Publish(User userPerformingAction);
    }
}
