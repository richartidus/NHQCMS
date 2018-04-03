using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Nato.Cms.App.Web.Filters.Validation
{
    /// <summary>
    /// Validate a list object as required.
    /// </summary>
    public class EnsureMinimumElementsAttribute : ValidationAttribute
    {
        /// <summary>
        /// Number of elements to expect.
        /// </summary>
        private readonly int _minElements;

        /// <summary>
        /// Initializes a new instance of the <see cref="EnsureMinimumElementsAttribute" /> class.
        /// </summary>
        /// <param name="minElements">The minimum number of elements to expect in the list.</param>
        public EnsureMinimumElementsAttribute(int minElements)
        {
            _minElements = minElements;
        }

        /// <summary>
        /// Method used for validating a list as required.
        /// </summary>
        /// <param name="value">The list to check.</param>
        /// <returns>Whether the list has been populated.</returns>
        public override bool IsValid(object value)
        {
            var returnValue = false;

            var list = value as IEnumerable<object>;
            if (list != null)
            {
                returnValue = list.Count() >= _minElements;
            }

            return returnValue;
        }
    }
}