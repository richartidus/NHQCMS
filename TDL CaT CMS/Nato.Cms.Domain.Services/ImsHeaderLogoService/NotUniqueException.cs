using System;

namespace Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService
{
    /// <summary>
    /// Thrown if an object contains a property that is not unique when compared to other objects.
    /// </summary>
    public class NotUniqueException : Exception
    {
        /// <summary>
        /// Thrown if an object contains a property that is not unique when compared to other objects.
        /// </summary>
        /// <param name="propertyName">The name of the property with a non-unique value.</param>
        /// <param name="nonUniqueValue">The non-unique value.</param>
        public NotUniqueException(string propertyName, string nonUniqueValue)
            : base(FormatExceptionMessage(propertyName, nonUniqueValue))
        {
        }

        /// <summary>
        /// Formats the non unique exception message for the base class.
        /// </summary>
        /// <param name="propertyName">The name of the property with a non-unique value.</param>
        /// <param name="nonUniqueValue">The non-unique value.</param>
        /// <returns>Formatted string containing error message.</returns>
        private static string FormatExceptionMessage(string propertyName, string nonUniqueValue)
        {
            return string.Format("Property '{0}' contains the non-unique value '{1}'.", propertyName, nonUniqueValue);
        }
    }
}
