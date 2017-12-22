using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Nato.Cms.Common.Helpers
{
    /// <summary>
    /// Helper methods for working with enums.
    /// </summary>
    public static class EnumHelper
    {
        /// <summary>
        /// Checks to see if the passed attribute exists on the passed value of an enum.
        /// </summary>
        /// <typeparam name="TEnumeratingEnum">The type of the enum the enum value belongs to.</typeparam>
        /// <param name="enumValue">The enum value to check for an attribute on.</param>
        /// <param name="attributeType">The attribute to check the enum value for.</param>
        /// <returns>True if the enum value has the attribute, false otherwise.</returns>
        public static bool CheckIfAttributeExistsOnValue<TEnumeratingEnum>(Enum enumValue, Type attributeType)
        {
            var fieldInfo = typeof(TEnumeratingEnum).GetField(enumValue.ToString());

            return CheckIfAttributeExistsOnField(fieldInfo, attributeType);
        }

        /// <summary>
        /// Gets the display name of the passed value.
        /// </summary>
        /// <typeparam name="TEnumeratingEnum">The type of the enum the enum value belongs to.</typeparam>
        /// <param name="enumValue">The value to get the display name for.</param>
        /// <returns>String with the display name of the enum value.</returns>
        public static string GetValueDisplayName<TEnumeratingEnum>(Enum enumValue)
        {
            var fieldInfo = typeof(TEnumeratingEnum).GetField(enumValue.ToString());
            return GetFieldDisplayName(fieldInfo);
        }

        /// <summary>
        /// Gets a SelectList of the passed enum but only includes values which have the passed attribute.
        /// </summary>
        /// <typeparam name="EnumeratingEnum">The enum to enumerate for the SelectList.</typeparam>
        /// <param name="attributeType">The type of the attribute to find on enum values (e.g. typeof(Attribute)).</param>
        /// <returns>SelectList with the passed attribute included.</returns>
        public static IEnumerable<EnumeratingEnum> GetEnumsWithAttribute<EnumeratingEnum>(Type attributeType)
        {
            var listItems = new List<EnumeratingEnum>();

            var enumType = typeof(EnumeratingEnum);
            var fieldInfos = enumType.GetFields(BindingFlags.Public | BindingFlags.Static);

            foreach (var fieldInfo in fieldInfos)
            {
                if (CheckIfAttributeExistsOnField(fieldInfo, attributeType))
                {
                    var constantValue = GetFieldValue<EnumeratingEnum>(fieldInfo);
                    listItems.Add(constantValue);
                }
            }

            return listItems;
        }

        /// <summary>
        /// Checks to see if the passed attribute exists on the field.
        /// </summary>
        /// <param name="fieldInfo">The field to check for the attribute on.</param>
        /// <param name="attributeType">The type of the attribute to look for on the field.</param>
        /// <returns>True if the attribute exists on the field, false otherwise.</returns>
        public static bool CheckIfAttributeExistsOnField(FieldInfo fieldInfo, Type attributeType)
        {
            var attributesMatchingPassedType = fieldInfo.GetCustomAttributes(attributeType, false);
            return attributesMatchingPassedType.Any();
        }

        /// <summary>
        /// Gets the RawConstantValue from the passed field.
        /// </summary>
        /// <param name="fieldInfo">The field to get the RawConstantValue from.</param>
        /// <returns>RawConstantValue of the field as an integer.</returns>
        public static int GetFieldConstantValue(FieldInfo fieldInfo)
        {
            var constantValue = Convert.ToInt32(fieldInfo.GetRawConstantValue());
            return constantValue;
        }

        /// <summary>
        /// Gets the display name for the field.
        /// </summary>
        /// <param name="fieldInfo">The field to get the display name for.</param>
        /// <returns>The name specified in the Display attribute if it exists, otherwise the field name.</returns>
        public static string GetFieldDisplayName(FieldInfo fieldInfo)
        {
            var displayName = string.Empty;

            if (fieldInfo != null)
            {
                displayName = fieldInfo.GetValue(null).ToString();

                var displayAttribute = GetDisplayAttribute(fieldInfo);
                if (displayAttribute != null)
                {
                    displayName = displayAttribute.Name;
                }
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

        /// <summary>
        /// Gets the RawConstantValue from the passed field, casted to the type provided.
        /// </summary>
        /// <param name="fieldInfo">The field to get the RawConstantValue from.</param>
        /// <typeparam name="T">The type of class to cast the value to.</typeparam>
        /// <returns>RawConstantValue of the field as an integer.</returns>
        private static T GetFieldValue<T>(FieldInfo fieldInfo)
        {
            T constantValue = (T)fieldInfo.GetRawConstantValue();
            return constantValue;
        }
    }
}
