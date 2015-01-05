using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents and edition of a configuration item
    /// </summary>
    public class ConfigurationItemEdition:DataStoreEntityBase<ConfigurationItemEdition,int>
    {
        /// <summary>
        /// Member variable for property <see cref="Name"/>
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// Name of the edition
        /// </summary>
        public string Name 
        {
            get
            { 
                return m_Name; 
            }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Name");

                value = value.Trim();

                if (value == string.Empty)
                    throw new ArgumentException("Name");
                m_Name = value;
            }
        }

        /// <summary>
        /// Database id for the configuration item
        /// </summary>
        public int ConfigurationItemId { get; set; }

        /// <summary>
        /// Configuration item this is an edition for
        /// </summary>
        public virtual ConfigurationItem ConfigurationItem
        {
            get;
            private set;
        }

        public bool Active { get; set; }
        public bool CurrentBaseline { get; set; }
        public int StatusOrder { get; set; }

        /// <summary>
        /// Sets the configuration item of the parent
        /// </summary>
        /// <param name="item">Item to change</param>
        public void SetConfigurationItem(ConfigurationItem item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            this.ConfigurationItem = item;

            item.AddEdition(this);

        }

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected ConfigurationItemEdition() { }
        
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the edition</param>
        public ConfigurationItemEdition(string name):this(default(int),name)
        { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="id">Database id of the ci edition</param>
        /// <param name="name">Name of the edition</param>
        public ConfigurationItemEdition(int id,string name)
            : base(id)
        {
            this.Name = name;
        }
    }
}
