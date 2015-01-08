using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Responsible for representing a Nation within the Domain model 
    /// </summary>
    public class Nation:ParticipatingEntity
    {
        /// <summary>
        /// Length of standard abbreviation
        /// </summary>
        public const ushort ABBREVIATION_LENGTH = 3;

        /// <summary>
        /// Length of short abbreviation
        /// </summary>
        public const ushort SHORT_ABBREVIATION_LENGTH = 2;
     
        /// <summary>
        /// Member variable for <see cref="ShortAbbreviation"/> property
        /// </summary>
        private string m_ShortAbbreviation = string.Empty;

        /// <summary>
        /// Member variable for <see cref="CommunityId"/> property
        /// </summary>
        private int m_CommunityId;
        /// </summary>

        /// <summary>
        /// Shortened abbreviation of the the nations name
        /// </summary>
        public string ShortAbbreviation
        {
            get
            {
                return m_ShortAbbreviation;
            }
            set
            {

                value = value.Trim();
                if (!AbbreviationValid(value, SHORT_ABBREVIATION_LENGTH))
                    throw new ArgumentException("ShortAbbreviation");
                m_ShortAbbreviation = value;
            }
        }

        /// <summary>
        /// ID of the community this nation belongs to
        /// </summary>
        public int CommunityId {
            get
            {
                return m_CommunityId;
            }
            set
            {
                m_CommunityId = value;
            }
        }

        /// <summary>
        /// Navigation property to community this nation belongs to
        /// </summary>
        public virtual Community Community { get; set; }

        /// <summary>
        /// Required for EF to solve the many to many between Nation and Releasability
        /// </summary>
        public virtual ICollection<Releasability> Releasabilities { get; set; }

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        protected Nation():base(ABBREVIATION_LENGTH)
        {

        }
        
        /// <summary>
        /// Constructor for Nation
        /// </summary>
        /// <param name="name">Name of Nation</param>
        public Nation(string name,int id =default(int)):base(id,name,ABBREVIATION_LENGTH,ParticipatingEntityType.Nation)
        {
            Name = name;
        }
    }
}
