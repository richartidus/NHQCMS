namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Type of abbreviation length.
    /// </summary>
    public enum AbbreviationLengthType
    {
        /// <summary>
        /// Forces length to be equal to the max abbreviation length.
        /// </summary>
        Required = 0,

        /// <summary>
        /// Allows length to be shorted than the max abbreviation length.
        /// </summary>
        Max = 1
    }
}
