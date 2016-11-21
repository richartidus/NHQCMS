namespace Nato.Cms.Domain.Models.Ac322DocumentAttachments
{
    /// <summary>
    /// Represents an annex <see cref="Ac322DocumentAttachment"/>.
    /// </summary>
    public class Ac322DocumentAnnex : Ac322DocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentAnnex"/> class.
        /// </summary>
        /// <param name="ac322Document"><see cref="Ac322Document"/> containing the annex.</param>
        /// <param name="attachedRevision"><see cref="Revision"/> that is being attached.</param>
        /// <param name="position">Position of the annex within the <see cref="Ac322Document"/>.</param>
        public Ac322DocumentAnnex(Ac322Document ac322Document, Revision attachedRevision, int position)
            : base(ac322Document, attachedRevision, position)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentAnnex"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected Ac322DocumentAnnex()
        {
        }
    }
}
