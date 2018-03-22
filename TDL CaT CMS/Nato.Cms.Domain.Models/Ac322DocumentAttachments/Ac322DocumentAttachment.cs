using System;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Models.Ac322DocumentAttachments
{
    /// <summary>
    /// Represents a attachment between an <see cref="Ac322Document"/> and a <see cref="Revision"/>.
    /// </summary>
    public abstract class Ac322DocumentAttachment : DataStoreEntityBase, IScopedPositionalEntity
    {
        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentAttachment"/> class.
        /// </summary>
        /// <param name="ac322Document"><see cref="Ac322Document"/> containing the attachment.</param>
        /// <param name="attachedRevision"><see cref="Revision"/> that is being attached.</param>
        /// <param name="position">Position of the attachment within the <see cref="Ac322Document"/>.</param>
        protected Ac322DocumentAttachment(Ac322Document ac322Document, Revision attachedRevision, int position)
        {
            if (ac322Document == null)
            {
                throw new ArgumentNullException(nameof(ac322Document));
            }

            if (attachedRevision == null)
            {
                throw new ArgumentNullException(nameof(attachedRevision));
            }

            Ac322Document = ac322Document;
            AttachedRevision = attachedRevision;
            Position = position;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentAttachment"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected Ac322DocumentAttachment()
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
        /// Gets the positional scope (<see cref="Ac322Document"/>) that the attachment is within.
        /// </summary>
        public IDataStoreEntity PositionScope => Ac322Document;

        /// <summary>
        /// Gets the ID of <see cref="Ac322Document"/>.
        /// </summary>
        /// <remarks>Should not be used, required for EF index annotations.</remarks>
        public int Ac322DocumentId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Ac322Document"/> containing the attachment.
        /// </summary>
        public virtual Ac322Document Ac322Document { get; private set; }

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
