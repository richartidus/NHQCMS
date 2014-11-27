using System;
using System.Text.RegularExpressions;

namespace Nato.Cms.Models.Domain
{
    public class NatoRankTitle : DataStoreEntityBase<NatoRankTitle, int>
    {
        /// <summary>
        /// Max length for the Name property.
        /// </summary>
        public const int NAME_MAX_LENGTH = 5;

        /// <summary>
        /// Allowed regex in the Name property.
        /// </summary>
        public const string NAME_ALLOWED_REGEX = @"^[a-zA-Z0-9\-]*$";

        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_Name = string.Empty;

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
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        public NatoRankTitle()
        {

        }
        
        /// <summary>
        /// Constructor for NatoRankTitle
        /// </summary>
        /// <param name="name">Name of rank or title</param>
        public NatoRankTitle(string name, int id = default(int))
            : base(id)
        {
            Name = name;
        }
    }
}
