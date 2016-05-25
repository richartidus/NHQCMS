namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Regular Expressions that are used throughout the system.
    /// </summary>
    public static class CommonRegex
    {
        /// <summary>
        /// Regular expression to validate for alphabetical and spaces.
        /// </summary>
        public const string ALPHA_SPACE_REGULAR_EXPRESSION = @"^[A-Za-z\s]+$";

        /// <summary>
        /// Regular expression to validate for alphabetical, numerical and spaces.
        /// </summary>
        public const string ALPHA_NUMERIC_SPACE_REGULAR_EXPRESSION = @"^[A-Za-z0-9\s]+$";

        /// <summary>
        /// Regular expression to validate for alphabetical, numerical, hyphens and spaces.
        /// </summary>
        public const string ALPHA_NUMERIC_HYPHEN_SPACE_REGULAR_EXPRESSION = @"^[A-Za-z0-9\s\-]+$";

        /// <summary>
        /// Regular expression to validate for upper case characters, numerical and hyphens
        /// </summary>
        public const string UPPERCASE_ALPHA_NUMERIC_HYPHEN_REGULAR_EXPRESSION = @"^[A-Z0-9\-]+$";

        /// <summary>
        /// Regular expression to validate for alphabetical, spaces and hyphens.
        /// </summary>
        public const string ALPHA_SPACE_HYPHEN_REGULAR_EXPRESSION = @"^[A-Za-z\s\-]+$";

        /// <summary>
        /// Regular expression to validate for alphabetical, spaces, hyphens and periods.
        /// </summary>
        public const string ALPHA_SPACE_HYPHEN_PERIOD_REGULAR_EXPRESSION = @"^[A-Za-z\s\-.]+$";

        /// <summary>
        /// Regular expression to validate for numbers and spaces.
        /// </summary>
        public const string NUMERIC_SPACE_REGULAR_EXPRESSION = @"^[0-9\s]+$";

        /// <summary>
        /// Regular expression to validate for uppercase alphabetical entries.
        /// </summary>
        public const string UppercaseAlphaExpression = @"^[A-Z]+$";

        /// <summary>
        /// Regular expression to validate for upper case characters, numbers, hyphens and ampersands.
        /// </summary>
        public const string UppercaseAlphaNumericHyphenAmpersandExpression = @"^[A-Z0-9\-&]+$";
    }
}
