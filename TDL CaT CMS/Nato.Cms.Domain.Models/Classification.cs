using System;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Model for Classifications
    /// </summary>
    public class Classification
        : DataStoreEntityBase, IPositionalEntity
    {
        /// <summary>
        /// Gets the name of the Public Classification.
        /// </summary>
        public const string PublicName = "Public";

        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string _name = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="Classification"/> class.
        /// </summary>
        /// <param name="name">Name of Classification</param>
        public Classification(string name, int id = default(int))
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Classification"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks.
        /// </remarks>
        protected Classification()
        {
        }

        /// <summary>
        /// Gets or sets the name of the <see cref="Classification"/>.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                var trimValue = value.Trim();

                if (trimValue == string.Empty)
                {
                    throw new ArgumentException("Name");
                }

                _name = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets the position of the entity within <see cref="PositionContext"/>.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Gets the context (parent object) that the positional entity belongs to.
        /// </summary>
        /// <remarks>Null because Classifications are global; they are not part of a context.</remarks>
        public IDataStoreEntity PositionContext => null;
    }
}
