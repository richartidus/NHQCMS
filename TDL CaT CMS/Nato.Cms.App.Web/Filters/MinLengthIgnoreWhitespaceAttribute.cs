using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Validation attribute for a minimum length, allowing whitespace to be a character.
    /// </summary>
    public class MinLengthIgnoreWhitespaceAttribute : MinLengthAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MinLengthIgnoreWhitespaceAttribute"/> class.
        /// </summary>
        /// <param name="length">Permitted length of the text values provided.</param>
        public MinLengthIgnoreWhitespaceAttribute(int length)
            : base(length)
        {
        }

        /// <summary>
        /// Return a boolean value as to whether the text provided is of a valid length.
        /// </summary>
        /// <param name="value">Value to validate.</param>
        /// <returns>Boolean value as to whether the text provided is of a valid length.</returns>
        public override bool IsValid(object value)
        {
            bool isValid = false;
            var textValue = value as string;

            if (textValue == null)
            {
                ErrorMessage = "Value is not a valid text value.";
            }
            else
            {
                isValid = textValue.Length == Length;
            }

            return textValue.Length == Length;
        }
    }
}