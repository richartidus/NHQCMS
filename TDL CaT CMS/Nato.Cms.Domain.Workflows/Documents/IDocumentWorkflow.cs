using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.Documents
{
    public interface IDocumentWorkflow
    {
        Revision Publish();
    }
}
