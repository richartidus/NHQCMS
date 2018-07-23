using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a Releasability within the domain model.
    /// </summary>
    public class Releasability : DataStoreEntityBase
    {
        /// <summary>
        /// Constant string for the name of the 'None' releasability.
        /// </summary>
        public const string NoneName = "None";

        /// <summary>
        /// Maximum allowed length for <see cref="Name"/>.
        /// </summary>
        public const int NameMaxLength = 60;

        /// <summary>
        /// The name of the None releasability.
        /// </summary>
        /// <remarks>Used in checks to see if releasability should be added to a document template.</remarks>
        public const string NoneReleasabilityName = "None";

        /// <summary>
        /// Member variable for <see cref="Name"/> property.
        /// </summary>
        private string _name = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="Releasability"/> class.
        /// </summary>
        /// <param name="name">Name of the <see cref="Releasability"/>.</param>
        /// <param name="id">Database ID of the <see cref="Releasability"/>.</param>
        public Releasability(string name, int id = default(int))
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Releasability"/> class.
        /// </summary>
        /// <remarks>Constructor used for loading from EF. Cannot be private else lazy loading breaks.</remarks>
        protected Releasability()
        {
        }

        /// <summary>
        /// Gets or sets the name of this <see cref="Releasability"/>.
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
                    throw new ArgumentException($"{nameof(Name)} cannot be empty.", nameof(Name));
                }

                // Ensure value is not too long.
                if (trimValue.Length > NameMaxLength)
                {
                    throw new ModelInvalidException(nameof(Name), $"Cannot exceed {NameMaxLength} characters.");
                }

                _name = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether or not this releasability is an originators choice.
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
                if (Name == NoneName)
                {
                    displayName = NoneName;
                }
                else if (OriginatorsChoice)
                {
                    displayName = GetOriginatorsChoiceDisplayName();
                }

                return displayName;
            }
        }

        /// <summary>
        /// Gets or sets <see cref="Community"/> entities that belong to this <see cref="Releasability"/>.
        /// </summary>
        public virtual ICollection<Community> Communities { get; set; }
            = new List<Community>();

        /// <summary>
        /// Gets or sets <see cref="Nation"/> entities that belong to this <see cref="Releasability"/>.
        /// </summary>
        /// <remarks>
        /// Only <see cref="Nation"/> entities not included via a <see cref="Community"/> are included here.
        /// </remarks>
        public virtual ICollection<Nation> Nations { get; set; }
            = new List<Nation>();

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
        /// Returns the name of the revision.
        /// </summary>
        /// <returns>The name of the revision.</returns>
        public override string ToString()
        {
            return Name;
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
            return string.Join(
                ", ",
                allNames.Take(allNames.Count - 1)) + (allNames.Count > 1 ? " and " : string.Empty) + allNames.LastOrDefault();
        }
    }
}
