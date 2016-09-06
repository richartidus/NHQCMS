using System;
using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a Releasability within the domain model
    /// </summary>
    public class Releasability : DataStoreEntityBase
    {
        /// <summary>
        /// The name of the None releasability.
        /// Used in checks to see if releasability should be added to a document template.
        /// </summary>
        public const string NONE_RELEASABILITY_NAME = "None";

        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_name = string.Empty;

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private else lazy loading breaks!
        /// </summary>
        protected Releasability()
        {
            OriginatorsChoice = false;
        }

        /// <summary>
        /// Constructor for Releasability
        /// </summary>
        /// <param name="name">Name of the Releasability</param>
        /// <param name="id">Database ID of the Releasability</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage(
            "Microsoft.Usage",
            "CA2214:DoNotCallOverridableMethodsInConstructors",
            Justification = "Supressed as warning due to Entity framework")]
        public Releasability(string name, int id = default(int))
            : base(id)
        {
            OriginatorsChoice = false;
            Name = name;

            Communities = new List<Community>();
            Nations = new List<Nation>();
        }

        /// <summary>
        /// The name of this Releasability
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
                    throw new ArgumentException($"{nameof(Name)} cannot be empty.", nameof(Name));
                }

                m_name = value;
            }
        }

        /// <summary>
        /// Whether or not this releasability is an originators choice.
        /// </summary>
        public bool OriginatorsChoice { get; set; }

        /// <summary>
        /// Gets the display name of the releasability.
        /// </summary>
        public string DisplayName
        {
            get
            {
                var displayName = Name;

                if (OriginatorsChoice)
                {
                    displayName = GetOriginatorsChoiceDisplayName();
                }

                return displayName;
            }
        }

        /// <summary>
        /// Communities that belong to this Releasability
        /// </summary>
        public virtual ICollection<Community> Communities { get; set; }

        /// <summary>
        /// Nations that belong to this Releasability (only nations not included by Communities are included here)
        /// </summary>
        public virtual ICollection<Nation> Nations { get; set; }

        /// <summary>
        /// Gets all nations assigned to the <see cref="Releasability"/>.
        /// </summary>
        /// <remarks>
        /// This includes all nations from the <see cref="Nations"/> property as well as ones included via the
        /// <see cref="Communities"/> property.
        /// </remarks>
        public IEnumerable<Nation> AllNations
        {
            get
            {
                var allNations = new List<Nation>();

                allNations.AddRange(Nations);

                foreach (var community in Communities)
                {
                    allNations.AddRange(community.Nations);
                }

                return allNations;
            }
        }

        /// <summary>
        /// Gets whether the <see cref="Nation"/> is contained by the <see cref="Releasability"/>.
        /// </summary>
        /// <param name="nation">The <see cref="Nation"/> to check.</param>
        /// <returns>Whether the <see cref="Nation"/> is contained by the <see cref="Releasability"/>.</returns>
        public bool ContainsNation(Nation nation)
        {
            return Nations.Contains(nation) || Communities.Any(community => community.Nations.Contains(nation));
        }

        /// <summary>
        /// Gets the display name for use on originator choice releasabilities.
        /// </summary>
        /// <returns>The names of the communities and nations within an originators choice releasability.</returns>
        private string GetOriginatorsChoiceDisplayName()
        {
            var communityNames =
                Communities.Select(community => community.Abbreviation).OrderBy(abbreviation => abbreviation).ToList();
            var nationNames = Nations.Select(nation => nation.Name).OrderBy(name => name).ToList();

            var allNames = new List<string>();
            allNames.AddRange(communityNames);
            allNames.AddRange(nationNames);

            // List string formatting based on http://stackoverflow.com/a/14123442
            var listOfNames = string.Join(", ", allNames.Take(allNames.Count() - 1)) +
                              (allNames.Count() > 1 ? " and " : string.Empty) + allNames.LastOrDefault();
            return string.Format("{0}", listOfNames);
        }

        /// <summary>
        /// Returns the name of the revision.
        /// </summary>
        /// <returns>The name of the revision.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
