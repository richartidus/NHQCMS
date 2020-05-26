namespace Nato.Cms.Domain.Models.ImsDocumentAttachments
{
    /// <summary>
    /// Represents an annex <see cref="ImsDocumentAttachment"/>.
    /// </summary>
    public class ImsDocumentAnnex : ImsDocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentAnnex"/> class.
        /// </summary>
        /// <param name="imsDocument"><see cref="ImsDocument"/> containing the annex.</param>
        /// <param name="attachedRevision"><see cref="Revision"/> that is being attached.</param>
        /// <param name="position">Position of the annex within the <see cref="ImsDocument"/>.</param>
        public ImsDocumentAnnex(ImsDocument imsDocument, Revision attachedRevision, int position)
            : base(imsDocument, attachedRevision, position)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentAnnex"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected ImsDocumentAnnex()
        {
        }
    }
}
