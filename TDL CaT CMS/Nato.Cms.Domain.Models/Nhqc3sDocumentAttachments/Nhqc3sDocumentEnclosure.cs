namespace Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments
{
    /// <summary>
    /// Represents an enclosure <see cref="Nhqc3sDocumentAttachment"/>.
    /// </summary>
    public class Nhqc3sDocumentEnclosure : Nhqc3sDocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentEnclosure"/> class.
        /// </summary>
        /// <param name="nhqc3sDocument"><see cref="Nhqc3sDocument"/> containing the enclosure.</param>
        /// <param name="attachedRevision"><see cref="Revision"/> that is being attached.</param>
        /// <param name="position">Position of the enclosure within the <see cref="Nhqc3sDocument"/>.</param>
        public Nhqc3sDocumentEnclosure(Nhqc3sDocument nhqc3sDocument, Revision attachedRevision, int position)
            : base(nhqc3sDocument, attachedRevision, position)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentEnclosure"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected Nhqc3sDocumentEnclosure()
        {
        }
    }
}
