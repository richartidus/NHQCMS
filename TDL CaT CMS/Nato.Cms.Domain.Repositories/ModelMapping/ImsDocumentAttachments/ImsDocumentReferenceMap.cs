using Nato.Cms.Domain.Models.ImsDocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.ImsDocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="ImsDocumentAnnex"/> domain object and the database.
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
