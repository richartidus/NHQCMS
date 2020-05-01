
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Nhqc3sDocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="Nhqc3sDocumentAnnex"/> domain object and the database.
    /// </summary>
    internal class Nhqc3sDocumentAnnexMap : Nhqc3sDocumentAttachmentMap<Nhqc3sDocumentAnnex>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentAnnexMap"/> class.
        /// </summary>
        public Nhqc3sDocumentAnnexMap()
        {
            ToTable(nameof(Nhqc3sDocumentAnnex));
        }
    }
}
