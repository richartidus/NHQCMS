using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a Releasability within the domain model
    /// </summary>
    public class Releasability : DataStoreEntityBase
    {
        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_name = string.Empty;
        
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
                    throw new ArgumentException("Name");

                m_name = value;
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
        /// Constructor used for loading from EF. Cannot be private else lazy loading breaks!
        /// </summary>
        protected Releasability() { }

        /// <summary>
        /// Constructor for Releasability
        /// </summary>
        /// <param name="name">Name of the Releasability</param>
        /// <param name="id">Database ID of the Releasability</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "Supressed as warning due to Entity framework")]
        public Releasability(string name, int id = default(int))
            : base(id)
        {
            Name = name;

            Communities = new List<Community>();
            Nations = new List<Nation>();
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
