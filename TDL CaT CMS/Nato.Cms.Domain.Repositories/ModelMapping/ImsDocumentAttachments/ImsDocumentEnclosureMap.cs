using Nato.Cms.Domain.Models.ImsDocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.ImsDocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="ImsDocumentEnclosure"/> domain object and the database.
    /// </summary>
    internal class ImsDocumentEnclosureMap : ImsDocumentAttachmentMap<ImsDocumentEnclosure>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentEnclosureMap"/> class.
        /// </summary>
        public ImsDocumentEnclosureMap()
        {
            ToTable(nameof(ImsDocumentEnclosure));
        }
    }
}
