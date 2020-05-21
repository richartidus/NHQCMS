namespace Nato.Cms.Domain.Models.Ac322DocumentAttachments
{
    /// <summary>
    /// Represents a reference <see cref="Ac322DocumentAttachment"/>.
    /// </summary>
    public class ImsDocumentReference : ImsDocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentReference"/> class.
        /// </summary>
        /// <param name="ac322Document"><see cref="Ac322Document"/> containing the annex.</param>
        /// <param name="attachedRevision"><see cref="Revision"/> that is being attached.</param>
        /// <param name="position">Position of the annex within the <see cref="Ac322Document"/>.</param>
        public ImsDocumentReference(ImsDocument imsDocument, Revision attachedRevision, int position)
            : base(imsDocument, attachedRevision, position)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentReference"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected ImsDocumentReference()
        {
        }
    }
}
