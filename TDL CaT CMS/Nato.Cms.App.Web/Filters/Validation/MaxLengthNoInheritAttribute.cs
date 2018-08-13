using System;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Filters.Validation
{
    /// <summary>
    /// Same as <see cref="MaxLengthAttribute"/>, but disables inheritance to properties in child classes.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
    public class MaxLengthNoInheritAttribute : MaxLengthAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MaxLengthNoInheritAttribute"/> class.
        /// </summary>
        /// <param name="length">
        /// The maximum allowable length of array/string data.
        /// Value must be greater than zero.
        /// </param>
        public MaxLengthNoInheritAttribute(int length)
            : base(length)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MaxLengthNoInheritAttribute"/> class.
        /// The maximum allowable length supported by the database will be used.
        /// </summary>
        public MaxLengthNoInheritAttribute()
        {
        }
    }
}