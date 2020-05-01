using System;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments
{
    /// <summary>
    /// Represents a attachment between an <see cref="Nhqc3sDocument"/> and a <see cref="Revision"/>.
    /// </summary>
    public abstract class Nhqc3sDocumentAttachment : DataStoreEntityBase, IPositionalEntity
    {
        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentAttachment"/> class.
        /// </summary>
        /// <param name="nhqc3sDocument"><see cref="Nhqc3sDocument"/> containing the attachment.</param>
        /// <param name="attachedRevision"><see cref="Revision"/> that is being attached.</param>
        /// <param name="position">Position of the attachment within the <see cref="Nhqc3sDocument"/>.</param>
        protected Nhqc3sDocumentAttachment(Nhqc3sDocument nhqc3sDocument, Revision attachedRevision, int position)
        {
            if (nhqc3sDocument == null)
            {
                throw new ArgumentNullException(nameof(nhqc3sDocument));
            }

            if (attachedRevision == null)
            {
                throw new ArgumentNullException(nameof(attachedRevision));
            }

            Nhqc3sDocument = nhqc3sDocument;
            AttachedRevision = attachedRevision;
            Position = position;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentAttachment"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected Nhqc3sDocumentAttachment()
        {
        }

        /// <summary>
        /// Gets or sets the position of the attachment within the <see cref="Nhqc3sDocument"/>.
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
        /// Gets the positional context (<see cref="Nhqc3sDocument"/>) that the attachment is within.
        /// </summary>
        public IDataStoreEntity PositionContext => Nhqc3sDocument;

        /// <summary>
        /// Gets the ID of <see cref="Nhqc3sDocument"/>.
        /// </summary>
        /// <remarks>Should not be used, required for EF index annotations.</remarks>
        public int Nhqc3sDocumentId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Nhqc3sDocument"/> containing the attachment.
        /// </summary>
        public virtual Nhqc3sDocument Nhqc3sDocument { get; private set; }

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
