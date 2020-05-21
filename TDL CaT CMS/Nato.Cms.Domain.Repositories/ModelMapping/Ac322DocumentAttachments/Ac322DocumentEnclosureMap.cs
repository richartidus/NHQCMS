using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Ac322DocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="Ac322DocumentEnclosure"/> domain object and the database.
    /// </summary>
    internal class ImsDocumentEnclosureMap : ImsDocumentAttachmentMap<ImsDocumentEnclosure>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentEnclosureMap"/> class.
        /// </summary>
        public ImsDocumentEnclosureMap()
        {
            ToTable(nameof(ImsDocumentEnclosure));
        }
    }
}
