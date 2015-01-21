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
        /// The type of abbreviation length to use.
        /// </summary>
        private const AbbreviationLengthType ABBREVIATION_LENGTH_TYPE = AbbreviationLengthType.Required;

        /// <summary>
        /// Regular expression to use when validating abbreviations.
        /// </summary>
        public const string VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION = "^[A-Z]+$";

        /// <summary>
        /// Regular expression to validate name
        /// </summary>
        public const string VALID_NAME_CHARACTERS_REGULAR_EXPRESSION = "^[a-zA-Z ]+$";

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the entity</param>
        /// <param name="id">Database Id</param>
        public NatoBody(string name, int id = default(int)) 
            : base(id, name, ABBREVIATION_LENGTH, ABBREVIATION_LENGTH_TYPE, VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION, ParticipatingEntityType.NatoBody, VALID_NAME_CHARACTERS_REGULAR_EXPRESSION) { }

        /// <summary>
        /// Entity framework constructor
        /// </summary>
        protected NatoBody() : base(ABBREVIATION_LENGTH, ABBREVIATION_LENGTH_TYPE, VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION, ParticipatingEntityType.NatoBody, VALID_NAME_CHARACTERS_REGULAR_EXPRESSION) { }
    }
}
