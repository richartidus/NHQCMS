using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="FileCollection"/>.
    /// </summary>
    public static class FileCollectionExtensions
    {
        /// <summary>
        /// Converts a collection of <see cref="FileCollection"/> to a collection of <see cref="File"/>.
        /// </summary>
        /// <param name="fileCollections">Collection to convert from.</param>
        /// <returns>All files contained within the <see cref="FileCollection"/>s.</returns>
        public static IEnumerable<File> GetAsFiles(this IEnumerable<FileCollection> fileCollections)
        {
            var files = new List<File>();

            foreach (var fileCollection in fileCollections)
            {
                files.AddRange(fileCollection);
            }

            return files;
        }
    }
}
