using System;

namespace Nato.Cms.Domain.Models.Attributes
{
    /// <summary>
    /// Attribute indicating that the field should be shown on the Request Access page.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
    public class ShowOnRequestAccessPageAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ShowOnRequestAccessPageAttribute"/> class.
        /// </summary>
        public ShowOnRequestAccessPageAttribute()
        {
        }
    }
}
