using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Nhqc3sDocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="Nhqc3sDocumentEnclosure"/> domain object and the database.
    /// </summary>
    internal class Nhqc3sDocumentEnclosureMap : Nhqc3sDocumentAttachmentMap<Nhqc3sDocumentEnclosure>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentEnclosureMap"/> class.
        /// </summary>
        public Nhqc3sDocumentEnclosureMap()
        {
            ToTable(nameof(Nhqc3sDocumentEnclosure));
        }
    }
}
