using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a NATO agency within the domain
    /// </summary>
    public class NatoAgency
    {
    }

    
    //{
    //    /// <summary>
    //    /// Maximum length an abbreviation can be
    //    /// </summary>
    //    public const ushort ABBREVIATION_LENGTH = 20;

    //    /// <summary>
    //    /// The type of abbreviation length to use.
    //    /// </summary>
    //    private const AbbreviationLengthType ABBREVIATION_LENGTH_TYPE = AbbreviationLengthType.Max;

    //    /// <summary>
    //    /// Regular expression to use when validating abbreviations.
    //    /// </summary>
    //    public const string VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION = "^[a-zA-Z1-9-&]+$";

    //    /// <summary>
    //    /// Regular expression to validate name
    //    /// </summary>
    //    public const string VALID_NAME_CHARACTERS_REGULAR_EXPRESSION = "^[a-zA-Z1-9-& ]+$";
 
    //    /// <summary>
    //    /// The NATO body the agency is subordinate to
    //    /// </summary>
    //    public NatoBody SeniorNatoBody { get; set; }

    //    /// <summary>
    //    /// Constructor for EF
    //    /// </summary>
    //    protected NatoAgency()
    //        :base(ABBREVIATION_LENGTH,ABBREVIATION_LENGTH_TYPE,VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION,ParticipatingEntityType.NatoAgency,VALID_NAME_CHARACTERS_REGULAR_EXPRESSION)
    //    {
    //    }

    //    /// <summary>
    //    /// Constructor
    //    /// </summary>
    //    public NatoAgency(string name, int id =default(int))
    //        : base(id, name, ABBREVIATION_LENGTH, ABBREVIATION_LENGTH_TYPE, VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION, ParticipatingEntityType.NatoAgency, VALID_NAME_CHARACTERS_REGULAR_EXPRESSION)
    //    {
    //    }
    //}
}
