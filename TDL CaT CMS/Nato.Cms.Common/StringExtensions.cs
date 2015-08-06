using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Common
{
    /// <summary>
    /// Extensions for string
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Returns a value indicating whether a specified substring occurs within this string.
        /// </summary>
        /// <param name="source">String to locate substring in</param>
        /// <param name="toCheck">The string to seek.</param>
        /// <param name="comp">Comparison option</param>
        /// <returns>true if the value parameter occurs within this string, or if value is the empty string (""); otherwise, false.</returns>
        public static bool Contains(this string source, string toCheck, StringComparison comp)
        {
            return source.IndexOf(toCheck, comp) >= 0;
        }

        /// <summary>
        /// Same as IsNullOrWhiteSpace, but ignores null.
        /// </summary>
        /// <param name="source">The string to check for empty/whitespace.</param>
        /// <returns>True if string contains whitespace or is empty, false if null or contains no whitespace.</returns>
        public static bool IsWhiteSpace(this string source)
        {
            return source != null && string.IsNullOrWhiteSpace(source);
        }

        /// <summary>
        /// Trims a string if it is not null.
        /// </summary>
        /// <param name="source">String to trim whitespace from.</param>
        /// <returns>Source string without whitespace.</returns>
        public static string TrimIfNotNull(this string source)
        {
            if (source != null)
            {
                source = source.Trim();
            }

            return source;
        }
    }
}
