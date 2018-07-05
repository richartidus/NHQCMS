using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="Classification"/>s.
    /// </summary>
    public static class ClassificationExtensions
    {
        /// <summary>
        /// Creates a <see cref="SelectList"/> from <see cref="Classification"/>s.
        /// </summary>
        /// <param name="classifications">Entities to convert to a <see cref="SelectList"/>.</param>
        /// <returns>Converted list.</returns>
        public static SelectList ToSelectList(this IEnumerable<Classification> classifications)
        {
            return new SelectList(
                classifications.OrderBy(classification => classification.Position),
                nameof(Classification.Id),
                nameof(Classification.Name));
        }
    }
}