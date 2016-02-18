namespace Nato.Cms.Domain.Services.DocumentService.Extensions
{
    /// <summary>
    /// Extensions methods for strings.
    /// </summary>
    internal static class StringExtensions
    {
        /// <summary>
        /// Returns the string or null if it is empty / whitespace.
        /// </summary>
        /// <param name="value">The value to check for whitespace.</param>
        /// <returns>The string if value is not whitespace, otherwise null.</returns>
        public static string GetWhitespaceAsNull(this string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }
    }
}
