using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a community within the Domain model
    /// </summary>
    public class Community : DataStoreEntityBase
    {
        /// <summary>
        /// The maximum length of abbreviations.
        /// </summary>
        public const int ABBREVIATION_MAX_LENGTH = 8;

        /// <summary>
        /// Member variable for the <see cref="Abbreviation"/> property.
        /// </summary>
        private string m_abbreviation = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_name = string.Empty;

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        protected Community()
        {
        }

        /// <summary>
        /// Constructor for Community
        /// </summary>
        /// <param name="name">Name of Community</param>
        /// <param name="abbreviation">Abbreviation of the community.</param>
        /// <param name="id">Database ID of Community</param>
        public Community(string name, string abbreviation, int id = default(int))
            : base(id)
        {
            Name = name;
            Abbreviation = abbreviation;
        }

        /// <summary>
        /// The name of the community
        /// </summary>
        public string Name
        {
            get
            {
                return m_name;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Name");
                }

                m_name = value;
            }
        }

        /// <summary>
        /// The abbreviation of the community.
        /// </summary>
        public string Abbreviation
        {
            get
            {
                return m_abbreviation;
            }

            set
            {
                value = value.Trim();

                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Abbreviation is required.");
                }

                if (value.Length > ABBREVIATION_MAX_LENGTH)
                {
                    throw new ArgumentException(
                        string.Format("Abbreviation cannot exceed {0} characters.", ABBREVIATION_MAX_LENGTH));
                }

                m_abbreviation = value;
            }
        }

        /// <summary>
        /// Whether or not this community is within NATO itself.
        /// </summary>
        public bool IsNatoCommunity { get; set; }

        /// <summary>
        /// Nations that belong to the community
        /// </summary>
        public virtual ICollection<Nation> Nations { get; set; }

        /// <summary>
        /// Releasabilities that this community is a part of.
        /// </summary>
        public virtual ICollection<Releasability> Releasabilities { get; set; }

        public bool CanVote()
        {
            return Id == 1;
        }
    }
}
