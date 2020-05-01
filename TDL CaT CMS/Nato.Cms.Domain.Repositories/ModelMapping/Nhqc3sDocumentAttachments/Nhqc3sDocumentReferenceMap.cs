using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Nhqc3sDocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="Nhqc3sDocumentReference"/> domain object and the database.
    /// </summary>
    internal class Nhqc3sDocumentReferenceMap : Nhqc3sDocumentAttachmentMap<Nhqc3sDocumentReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentReferenceMap"/> class.
        /// </summary>
        public Nhqc3sDocumentReferenceMap()
        {
            ToTable(nameof(Nhqc3sDocumentReference));
        }
    }
}
