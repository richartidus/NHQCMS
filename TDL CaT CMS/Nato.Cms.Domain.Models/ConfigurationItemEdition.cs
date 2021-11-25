using Nato.Cms.Domain.Models.Enums;
using System;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents and edition of a configuration item
    /// </summary>
    public class ConfigurationItemEdition : DataStoreEntityBase
    {
        /// <summary>
        /// Storage for property <see cref="Name"/>.
        /// </summary>
        private string _name;

        /// <summary>
        /// Storage for property <see cref="ConfigurationItem"/>.
        /// </summary>
        private ConfigurationItem _configurationItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemEdition"/> class.
        /// </summary>
        /// <param name="name">Name of the edition</param>
        public ConfigurationItemEdition(string name)
            : this(default(int), name)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemEdition"/> class.
        /// </summary>
        /// <param name="id">Database id of the ci edition</param>
        /// <param name="name">Name of the edition</param>
        public ConfigurationItemEdition(int id, string name)
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemEdition"/> class.
        /// </summary>
        /// <remarks>Used by Entity Framework.</remarks>
        protected ConfigurationItemEdition()
        {
        }

        /// <summary>
        /// Gets or sets name of the edition.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Name");
                }

                var trimValue = value.Trim();

                if (trimValue == string.Empty)
                {
                    throw new ArgumentException("Name");
                }

                _name = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="ConfigurationItem"/> this is an edition for.
        /// </summary>
        public virtual ConfigurationItem ConfigurationItem
        {
            get
            {
                return _configurationItem;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("item");
                }

                _configurationItem = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the edition is active.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the edition is the current baseline.
        /// </summary>
        public bool CurrentBaseline { get; set; }

        /// <summary>
        /// Gets or sets edition ordering.
        /// </summary>
        public int StatusOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating the status of the edition.
        /// </summary>
        public EditionStatuses Status { get; set; }
    }
}
