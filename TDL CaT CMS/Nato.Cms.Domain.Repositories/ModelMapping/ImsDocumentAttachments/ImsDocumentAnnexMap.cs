using Nato.Cms.Domain.Models.ImsDocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.ImsDocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="ImsDocumentAnnex"/> domain object and the database.
    /// </summary>
    internal class ImsDocumentAnnexMap : ImsDocumentAttachmentMap<ImsDocumentAnnex>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentAnnexMap"/> class.
        /// </summary>
        public ImsDocumentAnnexMap()
        {
            ToTable(nameof(ImsDocumentAnnex));
        }
    }
}
