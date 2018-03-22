using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Represents shared properties between all references.
    /// </summary>
    public abstract class BaseReference : BaseAgendaItemElement<BaseReference>, IScopedPositionalEntity
    {
        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseReference"/> class.
        /// </summary>
        /// <param name="id">Database ID for the reference.</param>
        protected BaseReference(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseReference"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected BaseReference()
        {
        }

        /// <summary>
        /// Gets or sets the position of the reference within the agenda item.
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
        /// Gets the positional scope (agenda item) the reference belongs to.
        /// </summary>
        public abstract IDataStoreEntity PositionScope { get; }

        /// <summary>
        /// Gets or sets the <see cref="Revision"/> being referenced.
        /// </summary>
        public virtual Revision Revision { get; set; }
    }
}
