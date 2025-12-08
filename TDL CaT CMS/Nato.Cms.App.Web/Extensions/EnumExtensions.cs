using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Nato.Cms.App.Web.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="Enum"/>
    /// </summary>
    public static class EnumExtensions
    {
        /// <summary>
        /// Gets a <see cref="DisplayAttribute"/> name.
        /// </summary>
        /// <param name="enumValue">The <see cref="Enum"/> being extended.</param>
        /// <returns>The display name value</returns>
        public static string GetDisplayName(this Enum enumValue)
        {
            var displayName = enumValue.GetType()
              .GetMember(enumValue.ToString())
              .First()
              .GetCustomAttribute<DisplayAttribute>()
              ?.GetName();

            if (displayName != null)
            {
                return displayName;
            }

            return enumValue.ToString();
        }
    }
}