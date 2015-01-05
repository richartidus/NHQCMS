using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Model for Classifications
    /// </summary>
    public class Classification : DataStoreEntityBase<Classification,int>
    {
        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_name = string.Empty;

        /// <summary>
        /// Member variable for <see cref="InternetTransmissible"/> property
        /// </summary>
        private bool m_internetTransmissible = default(bool);

        /// <summary>
        /// The name of the Classification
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
        /// Whether items with this Classification can be transmitted over the internet
        /// </summary>
        public bool InternetTransmissible
        {
            get
            {
                return m_internetTransmissible;
            }
            set
            {
                m_internetTransmissible = value;
            }
        }

        /// <summary>
        /// Protected constructor used for loading from EF
        /// </summary>
        protected Classification() { }
        
        /// <summary>
        /// Constructor for Classification
        /// </summary>
        /// <param name="name">Name of Classification</param>
        /// <param name="internetTransmissible">Whether items with this Classification can be transmitted over the internet</param>
        public Classification(string name, bool internetTransmissible, int id = default(int))
            : base(id)
        {
            Name = name;
            InternetTransmissible = internetTransmissible;
        }
    }
}
