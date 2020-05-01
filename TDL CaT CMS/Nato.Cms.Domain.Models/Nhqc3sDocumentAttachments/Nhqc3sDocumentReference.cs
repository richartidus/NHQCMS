namespace Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments
{
    /// <summary>
    /// Represents a reference <see cref="Nhqc3sDocumentAttachment"/>.
    /// </summary>
    public class Nhqc3sDocumentReference : Nhqc3sDocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentReference"/> class.
        /// </summary>
        /// <param name="nhqc3sDocument"><see cref="Nhqc3sDocument"/> containing the annex.</param>
        /// <param name="attachedRevision"><see cref="Revision"/> that is being attached.</param>
        /// <param name="position">Position of the annex within the <see cref="Nhqc3sDocument"/>.</param>
        public Nhqc3sDocumentReference(Nhqc3sDocument nhqc3sDocument, Revision attachedRevision, int position)
            : base(nhqc3sDocument, attachedRevision, position)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentReference"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected Nhqc3sDocumentReference()
        {
        }
    }
}
