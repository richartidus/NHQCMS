namespace Nato.Cms.Domain.Models.ImsDocumentAttachments
{
    /// <summary>
    /// Represents an enclosure <see cref="ImsDocumentAttachment"/>.
    /// </summary>
    public class ImsDocumentEnclosure : ImsDocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentEnclosure"/> class.
        /// </summary>
        /// <param name="imsDocument"><see cref="ImsDocument"/> containing the enclosure.</param>
        /// <param name="attachedRevision"><see cref="Revision"/> that is being attached.</param>
        /// <param name="position">Position of the enclosure within the <see cref="ImsDocument"/>.</param>
        public ImsDocumentEnclosure(ImsDocument imsDocument, Revision attachedRevision, int position)
            : base(imsDocument, attachedRevision, position)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentEnclosure"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected ImsDocumentEnclosure()
        {
        }
    }
}
