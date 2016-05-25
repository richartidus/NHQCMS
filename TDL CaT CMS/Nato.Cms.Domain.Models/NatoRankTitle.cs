using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain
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
        /// Member variable for <see cref="RankOrTitle"/> property.
        /// </summary>
        private RankTitle _rankOrTitle;

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        public NatoRankTitle()
        {
        }

        /// <summary>
        /// Constructor for NatoRankTitle
        /// </summary>
        /// <param name="name">Name of rank or title</param>
        public NatoRankTitle(string name, int id = default(int))
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// The name of the NATO rank or of a Title
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Name cannot be empty.");
                }

                var regex = new Regex(NameAllowedRegex);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Name contains invalid characters.");
                }

                _name = value;
            }
        }

        /// <summary>
        /// Whether the current item is a Rank or a Title.
        /// </summary>
        [DisplayName("Rank / Title")]
        public RankTitle RankOrTitle
        {
            get { return _rankOrTitle; }
            set { _rankOrTitle = value; }
        }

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
