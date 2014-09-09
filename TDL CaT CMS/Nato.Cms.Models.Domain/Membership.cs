using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a membership within the Domain model
    /// </summary>
    public class Membership : DataStoreEntityBase<int>
    {
        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// The name of the membership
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
                m_Name = value;
            }
        }

        /// <summary>
        /// Hidden private constructor used for loading from EF
        /// </summary>
        private Membership() { }

        /// <summary>
        /// Constructor for Membership
        /// </summary>
        /// <param name="name">Name of Membership</param>
        /// <param name="id">Database ID of Membership</param>
        public Membership(string name, int id = default(int)) : base(id)
        {
            Name = name;
        }
    }
}
