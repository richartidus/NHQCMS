using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Represents shared properties between all Actions.
    /// </summary>
    public abstract class BaseAction : DataStoreEntityBase
    {
        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Gets or sets the position of the Action within the <see cref="AgendaItem"/>.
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
    }
}
