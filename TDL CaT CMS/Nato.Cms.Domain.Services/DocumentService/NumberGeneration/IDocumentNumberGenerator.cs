namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    public interface IDocumentNumberGenerator
    {
        // TODO: Add overload taking in document details
        string GetNumber();

        string GetDocumentNumberForRevision();
    }
}
