using System;
using System.Text.RegularExpressions;

namespace Nato.Cms.Models.Domain
{
    public class NatoRankTitle : DataStoreEntityBase<NatoRankTitle, int>
    {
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

                var regex = new Regex(@"^[a-zA-Z0-9\-]*$");
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Name contains invalid characters.");
                }

                m_Name = value;
            }
        }
    }
}
