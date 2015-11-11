using Nato.Cms.Models.Domain;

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
        /// <returns>The revision that has been published.</returns>
        CapabilityTeamDocumentRevision Publish();
    }
}
