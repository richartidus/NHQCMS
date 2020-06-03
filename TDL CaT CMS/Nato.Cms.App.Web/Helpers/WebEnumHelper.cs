using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models.Enums;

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
        /// <param name="attributeType">The type of the attribute to find on enum values (e.g. typeof(Attribute)).</param>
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
        public static SelectList GetSelectListWithRole(AccountRole role)
        {
            var items = new Dictionary<int, string>();
            items.Add((int)role, EnumHelper.GetValueDisplayName<AccountRole>(role));
            return new SelectList(items, "key", "value");
        }

        /// <summary>
        /// Casts a list of enumerable values to a <see cref="SelectList"/>.
        /// </summary>
        /// <typeparam name="TEnum">Type of enum being iterated over.</typeparam>
        /// <param name="enumList">The list of enum values to convert to a select list.</param>
        /// <param name="defaultSelectedValue">The default option that should be set to selected on the SelectList</param>
        /// <returns>SelectList of passed enum values.</returns>
        /// <remarks>
        /// This method expects the data type of the enum to be an <see cref="int"/>.
        /// Enum based on other types will fail.
        /// </remarks>
        public static SelectList GetSelectListFromEnumList<TEnum>(IEnumerable<TEnum> enumList, Enum defaultSelectedValue = null)
        {
            var enumType = typeof(TEnum);
            if (!enumType.IsEnum)
            {
                throw new ArgumentException($"{nameof(TEnum)} is not an enum type.");
            }

            if (enumType.GetEnumUnderlyingType() != typeof(int))
            {
                throw new ArgumentException($"The underlying type of {nameof(TEnum)} is not int.");
            }

            var selectListItems = new List<SelectListItem>();
            foreach (var enumItem in enumList)
            {
                var enumValue = Enum.Parse(enumType, enumItem.ToString());
                var intValue = Convert.ToInt32(enumValue);

                selectListItems.Add(new SelectListItem
                {
                    Value = intValue.ToString(),
                    Text = EnumHelper.GetValueDisplayName<TEnum>((Enum)enumValue),
                    Selected = enumValue.ToString() == defaultSelectedValue.ToString()
                });
            }

            return new SelectList(selectListItems, "Value", "Text", defaultSelectedValue != null ? Convert.ToInt32(defaultSelectedValue).ToString() : selectListItems.First().Value);
        }
    }
}
