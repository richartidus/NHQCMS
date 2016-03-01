using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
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
    }
}