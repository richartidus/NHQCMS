using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="ModelStateDictionary"/> class.
    /// </summary>
    public static class ModelStateDictionaryExtensions
    {
        /// <summary>
        /// Add a <see cref="Dictionary{TKey, TValue}"/> of model errors to an existing <see cref="ModelStateDictionary"/>.
        /// </summary>
        /// <param name="modelStateDictionary">Model state dictionary to add model errors to.</param>
        /// <param name="errors">Model state errors to add to the model state dictionary.</param>
        public static void AddModelErrors(this ModelStateDictionary modelStateDictionary, Dictionary<string, string> errors)
        {
            foreach (var modelError in errors)
            {
                modelStateDictionary.AddModelError(modelError.Key, modelError.Value);
            }
        }

        /// <summary>
        /// Gets only errors from the <see cref="ModelStateDictionary"/>.
        /// </summary>
        /// <param name="modelStateDictionary">Dictionary to get errors from.</param>
        /// <returns>Dictionary of errors.</returns>
        /// <remarks>Based on http://stackoverflow.com/a/2846481 answer.</remarks>
        public static IEnumerable<KeyValuePair<string, string[]>> GetErrors(
            this ModelStateDictionary modelStateDictionary)
        {
            return modelStateDictionary.ToDictionary(
                modelStateDictionaryItem => modelStateDictionaryItem.Key,
                modelStateDictionaryItem => modelStateDictionaryItem.Value.Errors
                    .Select(e => e.ErrorMessage).ToArray())
                    .Where(m => m.Value.Any());
        }
    }
}