using System;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Models.Ac322DocumentAttachments
{
    /// <summary>
    /// Represents a attachment between an <see cref="Ac322Document"/> and a <see cref="Revision"/>.
    /// </summary>
    public abstract class ImsDocumentAttachment : DataStoreEntityBase, IPositionalEntity
    {
        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentAttachment"/> class.
        /// </summary>
        /// <param name="ac322Document"><see cref="Ac322Document"/> containing the attachment.</param>
        /// <param name="attachedRevision"><see cref="Revision"/> that is being attached.</param>
        /// <param name="position">Position of the attachment within the <see cref="Ac322Document"/>.</param>
        protected ImsDocumentAttachment(ImsDocument imsDocument, Revision attachedRevision, int position)
        {
            if (imsDocument == null)
            {
                throw new ArgumentNullException(nameof(imsDocument));
            }

            if (attachedRevision == null)
            {
                throw new ArgumentNullException(nameof(attachedRevision));
            }

            ImsDocument = imsDocument;
            AttachedRevision = attachedRevision;
            Position = position;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentAttachment"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected ImsDocumentAttachment()
        {
        }

        /// <summary>
        /// Gets or sets the position of the attachment within the <see cref="Ac322Document"/>.
        /// </summary>
        public int Position
        {
            get
            {
                return _position;
            }

            set
            {
                if (value <= 0)
                {
                    throw new ModelInvalidException(
                        nameof(Position),
                        $"{nameof(Position)} must be a positive non-zero number.");
                }

                _position = value;
            }
        }

        /// <summary>
        /// Gets the positional context (<see cref="Ac322Document"/>) that the attachment is within.
        /// </summary>
        public IDataStoreEntity PositionContext => ImsDocument;

        /// <summary>
        /// Gets the ID of <see cref="Ac322Document"/>.
        /// </summary>
        /// <remarks>Should not be used, required for EF index annotations.</remarks>
        public int ImsDocumentId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Ac322Document"/> containing the attachment.
        /// </summary>
        public virtual ImsDocument ImsDocument { get; private set; }

        /// <summary>
        /// Gets the ID of <see cref="AttachedRevision"/>.
        /// </summary>
        /// <remarks>Should not be used, required for EF index annotations.</remarks>
        public int AttachedRevisionId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Revision"/> that is being attached.
        /// </summary>
        public virtual Revision AttachedRevision { get; private set; }
    }
}
