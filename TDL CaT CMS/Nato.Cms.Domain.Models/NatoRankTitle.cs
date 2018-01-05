using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a Rank within NATO or a Title for non-military personnel.
    /// </summary>
    public class NatoRankTitle : DataStoreEntityBase
    {
        /// <summary>
        /// Max length for the Name property.
        /// </summary>
        public const int NameMaxLength = 12;

        /// <summary>
        /// Allowed regex in the Name property.
        /// </summary>
        public const string NameAllowedRegex = @"^[a-zA-Z0-9\s\-]*$";

        /// <summary>
        /// Member variable for <see cref="Name"/> property.
        /// </summary>
        private string _name = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoRankTitle"/> class.
        /// </summary>
        /// <remarks>Constructor used for loading from EF. Cannot be private or lazy loading breaks.</remarks>
        public NatoRankTitle()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoRankTitle"/> class.
        /// </summary>
        /// <param name="name">Name of rank or title.</param>
        /// <param name="type">The <see cref="RankTitle"/> type of the entity.</param>
        /// <param name="id">Database ID for the rank or title (default int for new entities).</param>
        public NatoRankTitle(string name, RankTitle type, int id = default(int))
            : base(id)
        {
            Name = name;
            RankOrTitle = type;
        }

        /// <summary>
        /// Gets or sets the name of the NATO rank or of a Title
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
                    throw new ArgumentException("Name cannot be empty.");
                }

                var regex = new Regex(NameAllowedRegex);
                if (!regex.IsMatch(trimValue))
                {
                    throw new ArgumentException("Name contains invalid characters.");
                }

                _name = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets whether the current item is a Rank or a Title.
        /// </summary>
        [DisplayName("Rank / Title")]
        public RankTitle RankOrTitle { get; set; }

        /// <summary>
        /// Returns the Rank / Title name.
        /// </summary>
        /// <returns>The name of the rank or title.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
