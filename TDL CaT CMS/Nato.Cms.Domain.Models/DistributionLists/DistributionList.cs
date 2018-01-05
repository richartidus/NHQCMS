using System;
using System.Collections.Generic;

namespace Nato.Cms.Domain.Models.DistributionLists
{
    /// <summary>
    /// Represents a list of NATO <see cref="User"/>s that a document is to be distributed to.
    /// </summary>
    public class DistributionList : DataStoreEntityBase
    {
        /// <summary>
        /// The maximum allowed length for <see cref="Name"/>.
        /// </summary>
        public const int NameMaxLength = 50;

        /// <summary>
        /// Member variable for <see cref="Name"/>.
        /// </summary>
        private string _name;

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionList"/> class.
        /// </summary>
        /// <param name="name">Name of the list.</param>
        /// <param name="id">Database ID for the list.</param>
        public DistributionList(string name, int id = 0)
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionList"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor of Entity Framework.</remarks>
        protected DistributionList()
        {
        }

        /// <summary>
        /// Gets or sets the name of the list.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                // Ensure value is not null or white space.
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException($"{nameof(Name)} cannot be null or white space.", nameof(Name));
                }

                // Trim any white space from ends of value.
                var trimValue = value.Trim();

                // Ensure value is not too long.
                if (trimValue.Length > NameMaxLength)
                {
                    throw new ArgumentException(
                        $"{nameof(Name)} cannot exceed {NameMaxLength} characters.", nameof(Name));
                }

                // Set the value.
                _name = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets a collection of NATO <see cref="User"/>s that are included on the list.
        /// </summary>
        public virtual ICollection<User> Users { get; set; }
            = new List<User>();
    }
}
