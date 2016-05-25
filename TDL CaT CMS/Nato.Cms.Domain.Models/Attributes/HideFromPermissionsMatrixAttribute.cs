using System;

namespace Nato.Cms.Domain.Models.Attributes
{
    /// <summary>
    /// Attribute indicating that the field should be hidden from the Permissions Matrix pages.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
    public class HideFromPermissionsMatrixAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HideFromPermissionsMatrixAttribute"/> class.
        /// </summary>
        public HideFromPermissionsMatrixAttribute()
        {
        }
    }
}