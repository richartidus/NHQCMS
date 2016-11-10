using System.Collections;
using System.Collections.Generic;

namespace Nato.Cms.Common.Extensions
{
    /// <summary>
    /// Extensions for the <see cref="ICollection"/> class.
    /// </summary>
    public static class ICollectionExtensions
    {
        /// <summary>
        /// Add a range of enumerable items to an <see cref="ICollection"/>.
        /// </summary>
        /// <typeparam name="T">The type of entity that is being added.</typeparam>
        /// <param name="collection">The collection to add items to.</param>
        /// <param name="enumeration">The items to retrieve items to add form.</param>
        public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> enumeration)
        {
            foreach (var item in enumeration)
            {
                collection.Add(item);
            }
        }
    }
}
