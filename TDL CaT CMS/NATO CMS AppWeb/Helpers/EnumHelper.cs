using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helpers methods for working with Enums.
    /// </summary>
    public static class EnumHelper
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
                if (CheckIfAttributeExistsOnField(fieldInfo, attributeType))
                {
                    var constantValue = GetFieldConstantValue(fieldInfo);
                    var displayName = GetFieldDisplayName(fieldInfo);

                    listItems.Add(constantValue, displayName);
                }
            }

            var selectList = new SelectList(listItems, "key", "value");
            return selectList;
        }

        /// <summary>
        /// Checks to see if the passed attribute exists on the passed value of an enum.
        /// </summary>
        /// <typeparam name="enumeratingEnum">The type of the enum the enum value belongs to.</typeparam>
        /// <param name="enumValue">The enum value to check for an attribute on.</param>
        /// <param name="attributeType">The attribute to check the enum value for.</param>
        /// <returns>True if the enum value has the attribute, false otherwise.</returns>
        public static bool CheckIfAttributeExistsOnValue<enumeratingEnum>(Enum enumValue, Type attributeType)
        {
            var fieldInfo = typeof(enumeratingEnum).GetField(enumValue.ToString());

            return CheckIfAttributeExistsOnField(fieldInfo, attributeType);
        }

        /// <summary>
        /// Gets the display name of the passed value.
        /// </summary>
        /// <typeparam name="enumeratingEnum">The type of the enum the enum value belongs to.</typeparam>
        /// <param name="enumValue">The value to get the display name for.</param>
        /// <returns>String with the display name of the enum value.</returns>
        public static string GetValueDisplayName<enumeratingEnum>(Enum enumValue)
        {
            var fieldInfo = typeof(enumeratingEnum).GetField(enumValue.ToString());
            return GetFieldDisplayName(fieldInfo);
        }

        /// <summary>
        /// Checks to see if the passed attribute exists on the field.
        /// </summary>
        /// <param name="fieldInfo">The field to check for the attribute on.</param>
        /// <param name="attributeType">The type of the attribute to look for on the field.</param>
        /// <returns>True if the attribute exists on the field, false otherwise.</returns>
        private static bool CheckIfAttributeExistsOnField(FieldInfo fieldInfo, Type attributeType)
        {
            var attributesMatchingPassedType = fieldInfo.GetCustomAttributes(attributeType, false);
            
            var attributeExists = false;
            if (attributesMatchingPassedType.Any())
            {
                attributeExists = true;
            }

            return attributeExists;
        }

        /// <summary>
        /// Gets the RawConstantValue from the passed field.
        /// </summary>
        /// <param name="fieldInfo">The field to get the RawConstantValue from.</param>
        /// <returns>RawConstantValue of the field as an integer.</returns>
        private static int GetFieldConstantValue(FieldInfo fieldInfo)
        {
            var constantValue = Convert.ToInt32(fieldInfo.GetRawConstantValue());
            return constantValue;
        }

        /// <summary>
        /// Gets the display name for the field.
        /// </summary>
        /// <param name="fieldInfo">The field to get the display name for.</param>
        /// <returns>The name specified in the Display attribute if it exists, otherwise the field name.</returns>
        private static string GetFieldDisplayName(FieldInfo fieldInfo)
        {
            var displayName = fieldInfo.GetValue(null).ToString();

            var displayAttribute = GetDisplayAttribute(fieldInfo);
            if (displayAttribute != null)
            {
                displayName = displayAttribute.Name;
            }

            return displayName;
        }

        /// <summary>
        /// Gets the DisplayAttribute for the passed field.
        /// </summary>
        /// <param name="fieldInfo">The field to get the DisplayAttribute from.</param>
        /// <returns>The DisplayAttribute for the field or null if there isn't one.</returns>
        private static DisplayAttribute GetDisplayAttribute(FieldInfo fieldInfo)
        {
            var foundAttributes = fieldInfo.GetCustomAttributes(typeof(DisplayAttribute), false);
            var displayAttribute = (DisplayAttribute)foundAttributes.FirstOrDefault();

            return displayAttribute;
        }
    }
}