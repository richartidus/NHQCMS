using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a community within the Domain model
    /// </summary>
    public class Community : DataStoreEntityBase<Community,int>
    {
        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// The name of the community
        /// </summary>
        public string Name
        {
            get
            {
                return m_Name;
            }
            set
            {
                value = value.Trim();

                if (value == string.Empty)
                    throw new ArgumentException("Name");

                m_Name = value;
            }
        }

        /// <summary>
        /// Nations that belong to the community
        /// </summary>
        public virtual ICollection<Nation> Nations { get; set; }

        public virtual ICollection<Releasability> Releasabilities { get; set; }

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        protected Community() { }

        /// <summary>
        /// Constructor for Community
        /// </summary>
        /// <param name="name">Name of Community</param>
        /// <param name="id">Database ID of Community</param>
        public Community(string name, int id = default(int)) : base(id)
        {
            Name = name;
        }

        public bool CanVote()
        {
            return Id == 1;
        }
    }
}
