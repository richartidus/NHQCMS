using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a support staff group.
    /// </summary>
    public class SupportStaff : ParticipatingEntity
    {
        /// <summary>
        /// The length of the abbreviation.
        /// </summary>
        public const int ABBREVIATION_LENGTH = 5;

        /// <summary>
        /// The method to use when validating the abbreviation length.
        /// </summary>
        private const AbbreviationLengthType ABBREVIATION_LENGTH_TYPE = AbbreviationLengthType.Max;

        /// <summary>
        /// Regular expression to validate abbreviations.
        /// </summary>
        public const string VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION = "^[A-Z0-9]+$";

        /// <summary>
        /// Regular expression to validate name
        /// </summary>
        public const string VALID_NAME_CHARACTERS_REGULAR_EXPRESSION = "^[-a-zA-Z0-9/& ]+$";

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        protected SupportStaff() : base(ABBREVIATION_LENGTH, ABBREVIATION_LENGTH_TYPE, VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION, ParticipatingEntityType.SupportStaff, VALID_NAME_CHARACTERS_REGULAR_EXPRESSION) { }

        public SupportStaff(string name, int id = default(int))
            : base(id, name, ABBREVIATION_LENGTH, ABBREVIATION_LENGTH_TYPE, VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION, ParticipatingEntityType.SupportStaff, VALID_NAME_CHARACTERS_REGULAR_EXPRESSION)
        {

        }
    }
}
