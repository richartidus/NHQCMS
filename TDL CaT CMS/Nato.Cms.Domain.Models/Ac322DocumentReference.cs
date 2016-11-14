using System;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a reference between an <see cref="Ac322Document"/> and a <see cref="Document"/>.
    /// </summary>
    public class Ac322DocumentReference : DataStoreEntityBase, IPositionalEntity
    {
        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentReference"/> class.
        /// </summary>
        /// <param name="ac322Document"><see cref="Ac322Document"/> containing the reference.</param>
        /// <param name="referencedDocument"><see cref="Document"/> that is being referenced.</param>
        /// <param name="position">Position of the reference within the <see cref="Ac322Document"/>.</param>
        public Ac322DocumentReference(Ac322Document ac322Document, Document referencedDocument, int position)
        {
            if (ac322Document == null)
            {
                throw new ArgumentNullException(nameof(ac322Document));
            }

            if (referencedDocument == null)
            {
                throw new ArgumentNullException(nameof(referencedDocument));
            }

            Ac322Document = ac322Document;
            ReferencedDocument = referencedDocument;
            Position = position;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentReference"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework binding.</remarks>
        protected Ac322DocumentReference()
        {
        }

        /// <summary>
        /// Gets or sets the position of the reference within the <see cref="Ac322Document"/>.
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
        /// Gets the positional context (<see cref="Ac322Document"/>) that the reference is within.
        /// </summary>
        public IDataStoreEntity PositionContext => Ac322Document;

        /// <summary>
        /// Gets the ID of <see cref="Ac322Document"/>.
        /// </summary>
        /// <remarks>Should not be used, required for EF index annotations.</remarks>
        public int Ac322DocumentId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Ac322Document"/> containing the reference.
        /// </summary>
        public virtual Ac322Document Ac322Document { get; private set; }

        /// <summary>
        /// Gets the ID of <see cref="ReferencedDocument"/>.
        /// </summary>
        /// <remarks>Should not be used, required for EF index annotations.</remarks>
        public int ReferencedDocumentId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Document"/> that is being referenced.
        /// </summary>
        public virtual Document ReferencedDocument { get; private set; }
    }
}
