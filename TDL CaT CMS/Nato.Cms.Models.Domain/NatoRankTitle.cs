using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a Rank within NATO or a Title for non-military personnel.
    /// </summary>
    public class NatoRankTitle : DataStoreEntityBase
    {
        /// <summary>
        /// Whether the current item is a Rank or a Title.
        /// </summary>
        public enum RankTitle
        {
            Rank = 0,
            Title = 1
        }

        /// <summary>
        /// Max length for the Name property.
        /// </summary>
        public const int NAME_MAX_LENGTH = 12;

        /// <summary>
        /// Allowed regex in the Name property.
        /// </summary>
        public const string NAME_ALLOWED_REGEX = @"^[a-zA-Z0-9\s\-]*$";

        /// <summary>
        /// Member variable for <see cref="Name"/> property.
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// Member variable for <see cref="RankOrTitle"/> property.
        /// </summary>
        private RankTitle m_RankOrTitle;

        /// <summary>
        /// The name of the NATO rank or of a Title
        /// </summary>
        public string Name
        {
            get { return m_Name; }
            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Name cannot be empty.");
                }

                var regex = new Regex(NAME_ALLOWED_REGEX);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Name contains invalid characters.");
                }

                m_Name = value;
            }
        }

        /// <summary>
        /// Whether the current item is a Rank or a Title.
        /// </summary>
        [DisplayName("Rank / Title")]
        public RankTitle RankOrTitle
        {
            get
            {
                return m_RankOrTitle;
            }
            set
            {
                m_RankOrTitle = value;
            }
        }

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        public NatoRankTitle() { }
        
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
        /// Returns the Rank / Title name.
        /// </summary>
        /// <returns>The name of the rank or title.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
