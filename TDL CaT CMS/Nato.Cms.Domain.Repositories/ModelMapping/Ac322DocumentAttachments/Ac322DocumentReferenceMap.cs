using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Ac322DocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="Ac322DocumentAnnex"/> domain object and the database.
    /// </summary>
    internal class ImsDocumentReferenceMap : ImsDocumentAttachmentMap<ImsDocumentReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentReferenceMap"/> class.
        /// </summary>
        public ImsDocumentReferenceMap()
        {
            ToTable(nameof(ImsDocumentReference));
        }
    }
}
