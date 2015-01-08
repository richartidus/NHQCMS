using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a contributing entity within the CMS which are part of NATO.
    /// </summary>
    public class NatoBody:ParticipatingEntity
    {

        /// <summary>
        /// Maximum length an abbreviation can be
        /// </summary>
        public const ushort ABBREVIATION_LENGTH = 3;
         
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the entity</param>
        /// <param name="id">Database Id</param>
        public NatoBody(string name, int id = default(int)) : base(id, name, NatoBody.ABBREVIATION_LENGTH, ParticipatingEntityType.NatoBody) { }

        /// <summary>
        /// Entity framework constructor
        /// </summary>
        protected NatoBody():base(ABBREVIATION_LENGTH) { }
    }
}
