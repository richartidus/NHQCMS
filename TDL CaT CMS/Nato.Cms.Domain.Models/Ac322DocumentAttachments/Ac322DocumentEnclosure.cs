namespace Nato.Cms.Domain.Models.Ac322DocumentAttachments
{
    /// <summary>
    /// Represents an enclosure <see cref="Ac322DocumentAttachment"/>.
    /// </summary>
    public class ImsDocumentEnclosure : ImsDocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentEnclosure"/> class.
        /// </summary>
        /// <param name="ac322Document"><see cref="Ac322Document"/> containing the enclosure.</param>
        /// <param name="attachedRevision"><see cref="Revision"/> that is being attached.</param>
        /// <param name="position">Position of the enclosure within the <see cref="Ac322Document"/>.</param>
        public ImsDocumentEnclosure(ImsDocument imsDocument, Revision attachedRevision, int position)
            : base(imsDocument, attachedRevision, position)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentEnclosure"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected ImsDocumentEnclosure()
        {
        }
    }
}
