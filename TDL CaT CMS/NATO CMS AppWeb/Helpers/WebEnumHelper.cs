using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web.Mvc;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helpers methods for working with Enums.
    /// </summary>
    public static class WebEnumHelper
    {
        /// <summary>
        /// Gets a SelectList of the passed enum but only includes values which have the passed attribute.
        /// </summary>
        /// <typeparam name="enumeratingEnum">The enum to enumerate for the SelectList.</typeparam>
        /// <param name="attributeType">The type of the attribute to find on enum values (e.g. typeof(ShowOnRequestAccessPageAttribute)).</param>
        /// <returns>SelectList with the passed attribute included.</returns>
        public static SelectList GetSelectListWithOnlyAttributes<enumeratingEnum>(Type attributeType)
        {
            var listItems = new Dictionary<int, string>();

            var enumType = typeof(enumeratingEnum);
            var fieldInfos = enumType.GetFields(BindingFlags.Public | BindingFlags.Static);

            foreach (var fieldInfo in fieldInfos)
            {
                if (EnumHelper.CheckIfAttributeExistsOnField(fieldInfo, attributeType))
                {
                    var constantValue = EnumHelper.GetFieldConstantValue(fieldInfo);
                    var displayName = EnumHelper.GetFieldDisplayName(fieldInfo);

                    listItems.Add(constantValue, displayName);
                }
            }

            var selectList = new SelectList(listItems, "key", "value");
            return selectList;
        }

        /// <summary>
        /// Return a new select list with the role provided.
        /// </summary>
        /// <param name="role">Role to include within the select list.</param>
        /// <returns>Select list containing the role provided.</returns>
        public static SelectList GetSelectListWithRole(Role role)
        {
            var items = new Dictionary<int, string>();
            items.Add((int)role, EnumHelper.GetValueDisplayName<Role>(role));
             return new SelectList(items, "key", "value");
        }
    }
}
