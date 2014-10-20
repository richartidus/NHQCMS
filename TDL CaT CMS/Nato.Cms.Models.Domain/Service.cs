using System;
using System.Text.RegularExpressions;

namespace Nato.Cms.Models.Domain
{
    public class Service : DataStoreEntityBase<Service, int>
    {
        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// The name of the service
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

                var regex = new Regex(@"^[a-zA-Z\s]*$");
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Name contains invalid characters.");
                }

                m_Name = value;
            }
        }

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        public Service() { }
        
        /// <summary>
        /// Constructor for Service
        /// </summary>
        /// <param name="name">Name of service</param>
        public Service(string name, int id = default(int))
            : base(id)
        {
            Name = name;
        }
    }
}
